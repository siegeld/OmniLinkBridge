using HAI_Shared;
using System.Collections.Generic;

namespace OmniLinkBridge.MQTT
{
    // Computes an area's "ready to arm" value and remembers the value last
    // published for each area, so a zone change republishes the area state only
    // when readiness actually flips (motion zones change hundreds of times a day).
    public class AreaReadiness
    {
        private readonly Dictionary<int, bool> published = new Dictionary<int, bool>();
        private readonly object sync = new object();

        // An area is "ready to arm" when every zone assigned to it is secure.
        // A zone blocks arming when it is not_ready (Status bit 0) and not
        // bypassed (Status bit 5) — a bypassed zone is intentionally skipped by
        // the panel and does not prevent arming.
        public static bool IsReady(clsHAC controller, clsArea area)
        {
            for (ushort i = 1; i <= controller.Zones.Count; i++)
            {
                clsZone zone = controller.Zones[i];

                if (zone.Area != area.Number)
                    continue;

                if (zone.Status.IsBitSet(0) && !zone.Status.IsBitSet(5))
                    return false;
            }

            return true;
        }

        // Record that the area state was published with this ready value.
        public void Published(int area, bool ready)
        {
            lock (sync)
                published[area] = ready;
        }

        // True when ready differs from the value last published for the area,
        // or nothing has been published for it yet.
        public bool Changed(int area, bool ready)
        {
            lock (sync)
                return !published.TryGetValue(area, out bool last) || last != ready;
        }
    }
}
