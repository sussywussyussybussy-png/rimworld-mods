using UnityEngine;
using Verse;

namespace OpenSeas
{
    // Keeps the great swimmers (the Devil Whale, the Feeder) in the water: they bend their course along the coast,
    // and where the way is shut altogether they come about.
    public static class WaterWay
    {
        static readonly float[] Offs = { 20f, -20f, 40f, -40f, 65f, -65f, 90f, -90f, 120f, -120f, 150f, -150f };

        // Off the sea's level / off the map counts as open: they come and go there.
        public static bool Open(Map map, float x, float z)
        {
            IntVec3 c = new IntVec3(Mathf.FloorToInt(x), 0, Mathf.FloorToInt(z));
            if (!Bands.SeaRect(map).Contains(c)) return true;
            return Powers.IsWater(c, map);
        }

        // Water all the way along heading `a` out to `probe`, for a body `half` tiles wide to each side.
        public static bool Clear(Map map, Vector3 head, float a, float probe, float half)
        {
            float cx = Mathf.Cos(a), sz = Mathf.Sin(a);
            for (float t = 1f; t <= probe; t += 1.5f)
            {
                float x = head.x + cx * t, z = head.z + sz * t;
                if (!Open(map, x, z)) return false;
                if (half > 0f && t >= 3f)
                {
                    if (!Open(map, x - sz * half, z + cx * half)) return false;
                    if (!Open(map, x + sz * half, z - cx * half)) return false;
                }
            }
            return true;
        }

        // Called once a tick before the head moves. Turns `heading` off the land if land lies ahead; returns false
        // when it must hold still this tick (it pivots where it floats until the way is open).
        public static bool Guard(Map map, Vector3 head, ref float heading, float speed, float half, float turnDeg)
        {
            // Already aground (carried there by a charge or a bite): make for the nearest water.
            if (!Open(map, head.x, head.z))
            {
                float bestA = heading, bestT = float.MaxValue;
                for (int k = 0; k < 16; k++)
                {
                    float a = heading + k * Mathf.PI / 8f;
                    float cx = Mathf.Cos(a), sz = Mathf.Sin(a);
                    for (float t = 1f; t < 40f; t += 1f)
                        if (Open(map, head.x + cx * t, head.z + sz * t)) { if (t < bestT) { bestT = t; bestA = a; } break; }
                }
                Turn(ref heading, bestA, turnDeg * 2f);
                return true;
            }
            float look = Mathf.Max(9f, speed * 80f);
            if (Clear(map, head, heading, look, half)) return true;
            bool found = false;
            float want = heading + Mathf.PI;     // nothing open: come about
            for (int pass = 0; pass < 2 && !found; pass++)
            {
                float h = pass == 0 ? half : 0f;
                for (int i = 0; i < Offs.Length; i++)
                {
                    float a = heading + Offs[i] * Mathf.Deg2Rad;
                    if (Clear(map, head, a, look + 3f, h)) { want = a; found = true; break; }
                }
            }
            Turn(ref heading, want, turnDeg);
            return Clear(map, head, heading, 3.5f, 0f);
        }

        static void Turn(ref float heading, float want, float maxDeg)
        {
            float d = Mathf.DeltaAngle(heading * Mathf.Rad2Deg, want * Mathf.Rad2Deg);
            heading += Mathf.Clamp(d, -maxDeg, maxDeg) * Mathf.Deg2Rad;
        }
    }
}
