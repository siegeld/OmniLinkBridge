using HAI_Shared;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OmniLinkBridge.MQTT;
using OmniLinkBridgeTest.Mock;

namespace OmniLinkBridgeTest
{
    [TestClass]
    public class AreaReadinessTest
    {
        [TestMethod]
        public void IsReadyFollowsZones()
        {
            MockOmniLinkII omniLink = new MockOmniLinkII();
            clsHAC controller = omniLink.Controller;
            clsArea area = controller.Areas[2];

            controller.Zones[10].Area = 2;
            controller.Zones[11].Area = 2;
            controller.Zones[12].Area = 1;

            // All secure
            Assert.IsTrue(AreaReadiness.IsReady(controller, area));

            // A not ready zone in another area does not matter
            controller.Zones[12].Status = 0x01;
            Assert.IsTrue(AreaReadiness.IsReady(controller, area));

            // A not ready zone in the area blocks arming
            controller.Zones[11].Status = 0x01;
            Assert.IsFalse(AreaReadiness.IsReady(controller, area));

            // A bypassed not ready zone does not
            controller.Zones[11].Status = 0x21;
            Assert.IsTrue(AreaReadiness.IsReady(controller, area));

            // Secure again
            controller.Zones[11].Status = 0x00;
            Assert.IsTrue(AreaReadiness.IsReady(controller, area));
        }

        [TestMethod]
        public void ChangedOnlyWhenReadyFlips()
        {
            AreaReadiness readiness = new AreaReadiness();

            // Nothing published yet
            Assert.IsTrue(readiness.Changed(2, true));

            readiness.Published(2, false);
            Assert.IsFalse(readiness.Changed(2, false));
            Assert.IsTrue(readiness.Changed(2, true));

            // Areas are tracked independently
            Assert.IsTrue(readiness.Changed(1, false));

            readiness.Published(2, true);
            Assert.IsFalse(readiness.Changed(2, true));
            Assert.IsTrue(readiness.Changed(2, false));
        }
    }
}
