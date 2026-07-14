using System;
using Hapa.Arena.Client;
using NUnit.Framework;

namespace Hapa.Arena.Tests.EditMode
{
    public sealed class ArenaAssetDeliveryEditModeTests
    {
        private static ArenaUnityAssetCatalog Catalog(string hash,string parent="")=>new ArenaUnityAssetCatalog{schemaVersion="hapa.arena-unity-asset-catalog.v1",catalogHash=hash,previousCatalogHash=parent,assets=Array.Empty<ArenaUnityAssetRecord>()};
        [Test] public void CatalogCommitAndRollbackAreAtomicAndParentPinned(){var pointer=new ArenaAssetCatalogPointer();pointer.Commit(Catalog("sha256:a"));pointer.Commit(Catalog("sha256:b","sha256:a"));Assert.That(pointer.Active.catalogHash,Is.EqualTo("sha256:b"));pointer.Rollback("sha256:b");Assert.That(pointer.Active.catalogHash,Is.EqualTo("sha256:a"));Assert.Throws<InvalidOperationException>(()=>pointer.Commit(Catalog("sha256:c","sha256:wrong")));}
        [Test] public void LeaseReleaseIsIdempotent(){var released=0;var lease=new ArenaAssetLease<UnityEngine.TextAsset>(new UnityEngine.TextAsset("x"),"asset:x",false,null,()=>released++);lease.Dispose();lease.Dispose();Assert.That(released,Is.EqualTo(1));}
        [Test] public void ProductionLoaderExposesAsyncTicketAndNoSynchronousWaitApi(){Assert.That(typeof(ArenaAssetDeliveryService).GetMethod("LoadAsync"),Is.Not.Null);Assert.That(typeof(ArenaAssetDeliveryService).GetMethod("WaitForCompletion"),Is.Null);Assert.That(typeof(ArenaAssetLoadTicket).GetMethod("Cancel"),Is.Not.Null);}
    }
}
