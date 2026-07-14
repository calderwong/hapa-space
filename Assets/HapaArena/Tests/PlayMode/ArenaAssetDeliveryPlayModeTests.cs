using System.Collections;
using Hapa.Arena.Client;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Hapa.Arena.Tests.PlayMode
{
    public sealed class ArenaAssetDeliveryPlayModeTests
    {
        [UnityTest] public IEnumerator ActiveAndRevokedAssetsLoadAsynchronouslyWithOwnedLeases()
        {
            var go=new GameObject("AssetDeliveryTest");var service=go.AddComponent<ArenaAssetDeliveryService>();var catalog=Resources.Load<TextAsset>("RedArenaPilotAssetCatalog");Assert.That(catalog,Is.Not.Null);service.Configure(catalog,67108864);
            ArenaAssetLease<GameObject> active=null;ArenaAssetLoadError? error=null;service.LoadAsync<GameObject>("asset-package:red-arena-pilot:1:avatar_prefab",lease=>active=lease,value=>error=value);for(var frame=0;frame<20&&active==null&&!error.HasValue;frame++)yield return null;Assert.That(error.HasValue,Is.False);Assert.That(active,Is.Not.Null);Assert.That(active.IsFallback,Is.False);Assert.That(active.Asset.name,Does.Contain("Red_ArenaPilot"));active.Dispose();active.Dispose();
            var revokedJson="{\"schemaVersion\":\"hapa.arena-unity-asset-catalog.v1\",\"catalogHash\":\"sha256:revoked\",\"previousCatalogHash\":\"sha256:unity-red-arena-pilot-catalog-v1\",\"assets\":[{\"stableAssetId\":\"asset-package:red-arena-pilot:1:avatar_prefab\",\"sourceCardId\":\"red-reaper\",\"packageHash\":\"sha256:a0f27c865d3f9f0f0252ad93eaec7929efe991fccffa433ac8e1ed31707bdb09\",\"resourcesKey\":\"AssetPackages/Red_ArenaPilot\",\"fallbackResourcesKey\":\"AssetFallbacks/Red_ArenaPilot_Fallback\",\"status\":\"revoked\",\"estimatedBytes\":33554432}]}";service.CommitCatalog(new TextAsset(revokedJson));ArenaAssetLease<GameObject> fallback=null;service.LoadAsync<GameObject>("asset-package:red-arena-pilot:1:avatar_prefab",lease=>fallback=lease,value=>error=value);for(var frame=0;frame<20&&fallback==null;frame++)yield return null;Assert.That(fallback,Is.Not.Null);Assert.That(fallback.IsFallback,Is.True);Assert.That(fallback.FallbackReason,Is.EqualTo("ASSET_REVOKED_OR_UNAVAILABLE"));fallback.Dispose();Object.Destroy(go);yield return null;
        }
    }
}
