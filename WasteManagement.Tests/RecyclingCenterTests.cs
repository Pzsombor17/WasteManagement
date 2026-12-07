using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteManagement.Tests
{
    [TestClass]
    public class RecyclingCenterTests
    {
        private RecyclingCenter _center;

        [TestInitialize]
        public void Init()
        {
            _center = new RecyclingCenter();
        }
        [TestMethod]
        public void DeliveryCount_NewCenter_ReturnsZero()
        {
            Assert.AreEqual(0, _center.DeliveryCount());
        }
        [TestMethod]
        public void AddDelivery_ValidDelivery_ReturnsTrue()
        {
            var result = _center.AddDelivery(new WasteDelivery("H-001", WasteType.Paper, 40));

            Assert.IsTrue(result);
            Assert.AreEqual(1, _center.DeliveryCount());
        }
        [TestMethod]
        public void AddDelivery_InvalidDelivery_ReturnsFalse()
        {
            var result = _center.AddDelivery(new WasteDelivery("H-001", WasteType.Paper, 0));

            Assert.IsFalse(result);
            Assert.AreEqual(0, _center.DeliveryCount());
        }
        [TestMethod]
        public void AddDelivery_TotalReachesYearlyLimit_ReturnsTrue()
        {
            _center.AddDelivery(new WasteDelivery("H-001", WasteType.Paper, 200));

            var result = _center.AddDelivery(new WasteDelivery("H-001", WasteType.Glass, 100));

            Assert.IsTrue(result);
        }
        [TestMethod]
        public void AddDelivery_TotalExceedsYearlyLimit_ReturnsFalse()
        {
            _center.AddDelivery(new WasteDelivery("H-001", WasteType.Paper, 200));

            var result = _center.AddDelivery(new WasteDelivery("H-001", WasteType.Glass, 101));

            Assert.IsFalse(result);
        }
        [TestMethod]
        public void HeaviestDelivery_NoDeliveries_ReturnsNull()
        {
            Assert.IsNull(_center.HeaviestDelivery());
        }
        [TestMethod]
        public void HeaviestDelivery_ThreeDeliveries_ReturnsHeaviest()
        {
            _center.AddDelivery(new WasteDelivery("H-001", WasteType.Paper, 30));
            _center.AddDelivery(new WasteDelivery("H-002", WasteType.Metal, 120));
            _center.AddDelivery(new WasteDelivery("H-003", WasteType.Glass, 80));

            var heaviest = _center.HeaviestDelivery();

            Assert.AreEqual("H-002", heaviest.HouseholdId);
            Assert.AreEqual(120, heaviest.WeightKg);

        }
        [TestMethod]
        public void TotalWeight_TwoHouseholds_SumsOnlyRequestedHousehold()
        {
            _center.AddDelivery(new WasteDelivery("H-001", WasteType.Paper, 40));
            _center.AddDelivery(new WasteDelivery("H-002", WasteType.Glass, 70));
            _center.AddDelivery(new WasteDelivery("H-001", WasteType.Plastic, 60));

            Assert.AreEqual(100, _center.TotalWeight("H-001"));
        }

        [TestMethod]
        public void TotalWeight_HouseholdWithoutDeliveries_ReturnsZero()
        {
            _center.AddDelivery(new WasteDelivery("H-001", WasteType.Paper, 40));

            Assert.AreEqual(0, _center.TotalWeight("H-999"));
        }

        [TestMethod]
        public void TotalWeightByType_MixedTypesAndHouseholds_SumsOnlyRequestedType()
        {
            _center.AddDelivery(new WasteDelivery("H-001", WasteType.Paper, 40));
            _center.AddDelivery(new WasteDelivery("H-002", WasteType.Paper, 70));
            _center.AddDelivery(new WasteDelivery("H-001", WasteType.Glass, 60));

            Assert.AreEqual(110, _center.TotalWeightByType(WasteType.Paper));
        }

        [TestMethod]
        public void TotalWeightByType_NoDeliveryOfType_ReturnsZero()
        {
            _center.AddDelivery(new WasteDelivery("H-001", WasteType.Paper, 40));

            Assert.AreEqual(0, _center.TotalWeightByType(WasteType.Metal));
        }

        [TestMethod]
        public void TotalFee_TwoHouseholds_SumsOnlyRequestedHouseholdFees()
        {
            _center.AddDelivery(new WasteDelivery("H-001", WasteType.Plastic, 60));
            _center.AddDelivery(new WasteDelivery("H-001", WasteType.Paper, 40));
            _center.AddDelivery(new WasteDelivery("H-002", WasteType.Metal, 100));

            Assert.AreEqual(300, _center.TotalFee("H-001"));
        }
    }
}
