using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Server.WorldObjects;

using Route = ACE.Server.WorldObjects.Player.OneTermsMergeRoute;

namespace ACE.Server.Tests
{
    /// <summary>
    /// Merges of one-terms stacks (item bounties, Bags of Vengeance). The client asks to merge whenever the pack it drops into
    /// already holds the same wcid, so a plain move between the player's own packs arrives as a merge too; one that can't
    /// merge now goes into that pack as a stack of its own instead of being refused (2026-12-18).
    /// </summary>
    [TestClass]
    public class OneTermsMergeRouteTests
    {
        [TestMethod]
        public void SameTermsWithRoom_Merges_WhereverTheyAre()
        {
            Assert.AreEqual(Route.Merge, Player.RouteOneTermsMerge(true, true, true, true));
            Assert.AreEqual(Route.Merge, Player.RouteOneTermsMerge(false, true, true, true), "a pickup onto a stack that can take it");
            Assert.AreEqual(Route.Merge, Player.RouteOneTermsMerge(true, false, true, true), "into a chest's stack");
        }

        [TestMethod]
        public void OwnPacks_DifferentTerms_GoIntoTheTargetPack_NotRefused()
        {
            // the reported case: a bag of one species dropped into a pack holding a bag of another
            Assert.AreEqual(Route.IntoTargetPack, Player.RouteOneTermsMerge(true, true, false, true));
            Assert.AreEqual(Route.IntoTargetPack, Player.RouteOneTermsMerge(true, true, false, false));
        }

        [TestMethod]
        public void OwnPacks_SameTermsButFull_GoIntoTheTargetPack()
        {
            Assert.AreEqual(Route.IntoTargetPack, Player.RouteOneTermsMerge(true, true, true, false), "a full stack of 100 bags");
        }

        [TestMethod]
        public void PickupsIntoInventory_KeepTheLootRedirect()
        {
            // a corpse or ground stack the aimed-at stack can't take: a carried stack that can, else a pack (unchanged)
            Assert.AreEqual(Route.LootRedirect, Player.RouteOneTermsMerge(false, true, false, true));
            Assert.AreEqual(Route.LootRedirect, Player.RouteOneTermsMerge(false, true, true, false));
        }

        [TestMethod]
        public void IntoAChest_GoesIntoThatChest()
        {
            Assert.AreEqual(Route.IntoTargetPack, Player.RouteOneTermsMerge(true, false, false, true), "own bag dropped on a chest's bag of another species");
            Assert.AreEqual(Route.IntoTargetPack, Player.RouteOneTermsMerge(false, false, false, true), "chest to chest");
        }
    }
}
