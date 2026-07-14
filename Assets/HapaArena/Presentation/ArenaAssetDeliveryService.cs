using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Hapa.Arena.Client
{
    [Serializable] public sealed class ArenaUnityAssetCatalog
    {
        public string schemaVersion; public string catalogHash; public string previousCatalogHash; public ArenaUnityAssetRecord[] assets;
    }
    [Serializable] public sealed class ArenaUnityAssetRecord
    {
        public string stableAssetId; public string sourceCardId; public string packageHash; public string resourcesKey; public string fallbackResourcesKey; public string status; public long estimatedBytes;
    }
    public sealed class ArenaAssetCatalogPointer
    {
        private readonly Stack<ArenaUnityAssetCatalog> history=new Stack<ArenaUnityAssetCatalog>();public ArenaUnityAssetCatalog Active{get;private set;}
        public void Commit(ArenaUnityAssetCatalog candidate)
        {
            if(candidate==null||candidate.schemaVersion!="hapa.arena-unity-asset-catalog.v1"||string.IsNullOrWhiteSpace(candidate.catalogHash))throw new ArgumentException("UNITY_ASSET_CATALOG_INVALID");
            var expected=Active?.catalogHash??string.Empty;if((candidate.previousCatalogHash??string.Empty)!=expected)throw new InvalidOperationException("UNITY_ASSET_CATALOG_PARENT_MISMATCH");if(Active!=null)history.Push(Active);Active=candidate;
        }
        public void Rollback(string expectedActiveHash){if(Active==null||Active.catalogHash!=expectedActiveHash)throw new InvalidOperationException("UNITY_ASSET_CATALOG_ROLLBACK_CONFLICT");if(history.Count==0)throw new InvalidOperationException("UNITY_ASSET_CATALOG_ROLLBACK_EMPTY");Active=history.Pop();}
    }
    public sealed class ArenaAssetLoadTicket{internal bool Cancelled;public void Cancel()=>Cancelled=true;}
    public sealed class ArenaAssetLease<T>:IDisposable where T:UnityEngine.Object
    {
        private Action release;public T Asset{get;}public string StableAssetId{get;}public bool IsFallback{get;}public string FallbackReason{get;}
        public ArenaAssetLease(T asset,string stableAssetId,bool fallback,string reason,Action releaseAction){Asset=asset;StableAssetId=stableAssetId;IsFallback=fallback;FallbackReason=reason;release=releaseAction;}
        public void Dispose(){var action=release;release=null;action?.Invoke();}
    }
    public readonly struct ArenaAssetLoadError{public readonly string Code;public readonly string StableAssetId;public ArenaAssetLoadError(string code,string id){Code=code;StableAssetId=id;}}

    [DisallowMultipleComponent]
    public sealed class ArenaAssetDeliveryService:MonoBehaviour
    {
        [SerializeField] private TextAsset initialCatalogJson;[SerializeField] private long maximumResidentBytes=134217728;
        private sealed class Entry{public UnityEngine.Object Asset;public long Bytes;public int References;public long Access;}
        private readonly Dictionary<string,Entry> cache=new Dictionary<string,Entry>();private readonly ArenaAssetCatalogPointer catalogs=new ArenaAssetCatalogPointer();private long clock;
        public long ResidentBytes{get{long total=0;foreach(var entry in cache.Values)total+=entry.Bytes;return total;}}public int CacheCount=>cache.Count;public string ActiveCatalogHash=>catalogs.Active?.catalogHash??string.Empty;
        private void Awake(){if(initialCatalogJson!=null)catalogs.Commit(JsonUtility.FromJson<ArenaUnityAssetCatalog>(initialCatalogJson.text));}
        public void Configure(TextAsset catalog,long budget){if(catalogs.Active!=null)throw new InvalidOperationException("ASSET_DELIVERY_ALREADY_INITIALIZED");initialCatalogJson=catalog;maximumResidentBytes=budget;Awake();}
        public void CommitCatalog(TextAsset catalog){var candidate=JsonUtility.FromJson<ArenaUnityAssetCatalog>(catalog.text);catalogs.Commit(candidate);EvictUnused();}
        public void RollbackCatalog(string expectedHash){catalogs.Rollback(expectedHash);EvictUnused();}
        public ArenaAssetLoadTicket LoadAsync<T>(string stableAssetId,Action<ArenaAssetLease<T>> completed,Action<ArenaAssetLoadError> failed) where T:UnityEngine.Object
        {
            var ticket=new ArenaAssetLoadTicket();if(catalogs.Active==null){failed?.Invoke(new ArenaAssetLoadError("ASSET_CATALOG_UNAVAILABLE",stableAssetId));return ticket;}var record=Array.Find(catalogs.Active.assets,item=>item.stableAssetId==stableAssetId);if(record==null){failed?.Invoke(new ArenaAssetLoadError("ASSET_ID_UNKNOWN",stableAssetId));return ticket;}
            var fallback=record.status!="active";var key=fallback?record.fallbackResourcesKey:record.resourcesKey;var reason=fallback?"ASSET_REVOKED_OR_UNAVAILABLE":null;if(string.IsNullOrWhiteSpace(key)){failed?.Invoke(new ArenaAssetLoadError("ASSET_FALLBACK_MISSING",stableAssetId));return ticket;}var cacheKey=$"{catalogs.Active.catalogHash}|{stableAssetId}";StartCoroutine(LoadRoutine(key,record,stableAssetId,cacheKey,fallback,reason,ticket,completed,failed));return ticket;
        }
        private IEnumerator LoadRoutine<T>(string key,ArenaUnityAssetRecord record,string stableAssetId,string cacheKey,bool fallback,string reason,ArenaAssetLoadTicket ticket,Action<ArenaAssetLease<T>> completed,Action<ArenaAssetLoadError> failed) where T:UnityEngine.Object
        {
            if(cache.TryGetValue(cacheKey,out var cached)&&cached.Asset is T cachedAsset){yield return null;if(ticket.Cancelled)yield break;cached.References++;cached.Access=++clock;completed?.Invoke(Lease(cachedAsset,stableAssetId,cacheKey,fallback,reason));yield break;}
            var request=Resources.LoadAsync<T>(key);yield return request;if(ticket.Cancelled){if(request.asset!=null)Unload(request.asset);yield break;}if(request.asset is not T asset){failed?.Invoke(new ArenaAssetLoadError("ASSET_LOAD_FAILED",stableAssetId));yield break;}var entry=new Entry{Asset=asset,Bytes=Math.Max(1,record.estimatedBytes),References=1,Access=++clock};cache[cacheKey]=entry;EvictUnused();completed?.Invoke(Lease(asset,stableAssetId,cacheKey,fallback,reason));
        }
        private ArenaAssetLease<T> Lease<T>(T asset,string id,string cacheKey,bool fallback,string reason)where T:UnityEngine.Object=>new ArenaAssetLease<T>(asset,id,fallback,reason,()=>Release(cacheKey));
        private void Release(string id){if(!cache.TryGetValue(id,out var entry))return;entry.References=Math.Max(0,entry.References-1);entry.Access=++clock;EvictUnused();}
        private void EvictUnused(){while(ResidentBytes>maximumResidentBytes){string candidate=null;Entry oldest=null;foreach(var pair in cache)if(pair.Value.References==0&&(oldest==null||pair.Value.Access<oldest.Access)){candidate=pair.Key;oldest=pair.Value;}if(candidate==null)break;cache.Remove(candidate);if(oldest.Asset!=null)Unload(oldest.Asset);}}
        private static void Unload(UnityEngine.Object asset){if(asset is GameObject)Resources.UnloadUnusedAssets();else Resources.UnloadAsset(asset);}
        private void OnDestroy(){StopAllCoroutines();foreach(var entry in cache.Values)if(entry.Asset!=null)Unload(entry.Asset);cache.Clear();}
    }
}
