// The poses of the Beachcomber's pincer through each of its attacks: plain arithmetic and nothing else, so that the
// game (CrabPincerFx.cs draws from it) and the offline preview (Design\crab-preview\tool, which paints a film strip of
// every attack) use the very same numbers.
using System;

namespace OpenSeas
{
    public static class PincerPose
    {
        public const int KHurlWind = 0, KHurlStrike = 1, KSnapWind = 2, KSnapFire = 3, KSweep = 4;

        // ------------------------------------------------------------------ the claw's picture
        public const float DrawSize = 1.9f;                         // as the weapon's own drawSize
        public const float HaftEnd = 0.608f;                        // from the picture's middle back to the grip (x its size)
        public const float HingeX = -0.0314f, HingeZ = 0.0924f;     // the finger's hinge, from the picture's middle (x its size)
        public const float FingerSize = 1.125f;                     // the finger's canvas against the claw's (576 : 512)
        public const float MuzzleAlong = 0.45f;                     // between the jaws, from the picture's middle along the claw
        public const float CarryAng = 20f, CarryGrip = 0.22f, CarryOpen = 16f;

        static float Clamp01(float u) { return u < 0f ? 0f : u > 1f ? 1f : u; }
        static float Lerp(float a, float b, float u) { return a + (b - a) * Clamp01(u); }
        static float Sin(float x) { return (float)Math.Sin(x); }
        public static float Ease(float u) { u = Clamp01(u); return u * u * (3f - 2f * u); }
        public static float EaseOut(float u) { u = Clamp01(u); return 1f - (1f - u) * (1f - u) * (1f - u); }

        // ------------------------------------------------------------------ the poses
        // At t ticks into an animation aimed at `aim`: which way the claw points (degrees clockwise from north), how far
        // the grip is from the holder's middle, how high it is lifted toward the camera, how big it looks, and how far
        // the finger is open (degrees; a little under 0 is hard shut). False once the animation is over.
        public static bool Of(int kind, float aim, float t, out float ang, out float grip, out float lift, out float size, out float open)
        {
            ang = aim + CarryAng; grip = CarryGrip; lift = 0f; size = 1f; open = CarryOpen;
            if (t < 0f) t = 0f;
            switch (kind)
            {
                case KHurlWind:
                {
                    // Reared back over the shoulder, the jaws opening wide, and held there trembling.
                    float u = Ease(t / 16f);
                    ang = aim + CarryAng * (1f - u);
                    grip = Lerp(CarryGrip, -0.18f, u);
                    lift = 0.32f * u;
                    size = 1f + 0.08f * u;
                    open = Lerp(CarryOpen, 78f, u) + (t > 12f ? Sin(t * 2.4f) * 2f : 0f);
                    return t < 90f;
                }
                case KHurlStrike:
                {
                    if (t < 4f)
                    {
                        // the lunge; the jaws shut at its end
                        float u = EaseOut(t / 4f);
                        ang = aim; grip = Lerp(-0.18f, 0.6f, u); lift = Lerp(0.32f, 0.04f, u); size = Lerp(1.08f, 1f, u);
                        open = t < 2.5f ? 78f : Lerp(78f, -4f, (t - 2.5f) / 1.5f);
                    }
                    else if (t < 9f)
                    {
                        // hauled back and to one side, shut on what it holds
                        float u = Ease((t - 4f) / 5f);
                        ang = aim - 22f * u; grip = Lerp(0.6f, 0.12f, u); lift = -0.05f * u; open = -4f;
                    }
                    else if (t < 13f)
                    {
                        // the whip forward and up; the jaws let go just before the top
                        float u = (t - 9f) / 4f; u *= u;
                        ang = aim - 22f + 30f * u; grip = Lerp(0.12f, 0.65f, u); lift = Lerp(-0.05f, 0.5f, u); size = 1f + 0.1f * u;
                        open = u > 0.7f ? Lerp(-4f, 65f, (u - 0.7f) / 0.3f) : -4f;
                    }
                    else
                    {
                        float u = Ease((t - 13f) / 13f);
                        ang = aim + 8f + 12f * u; grip = Lerp(0.65f, CarryGrip, u); lift = 0.5f * (1f - u); size = 1.1f - 0.1f * u;
                        open = Lerp(65f, CarryOpen, u);
                    }
                    return t < 26f;
                }
                case KSnapWind:
                {
                    // Levelled at the target, drawn back a little, the finger cocked open as far as it goes.
                    float u = Ease(t / 13f);
                    ang = aim + CarryAng * (1f - u);
                    grip = Lerp(CarryGrip, 0.02f, u);
                    lift = 0.08f * u;
                    size = 1f + 0.04f * u;
                    open = Lerp(CarryOpen, 84f, u) + (t > 8f ? Sin(t * 3f) * 1.5f * u : 0f);
                    return t < 90f;
                }
                case KSnapFire:
                {
                    open = t < 1.2f ? Lerp(84f, -5f, t / 1.2f) : t < 12f ? -5f : Lerp(-5f, CarryOpen, (t - 12f) / 8f);
                    if (t < 3f)
                    {
                        float u = 1f - (1f - t / 3f) * (1f - t / 3f);
                        ang = aim - 7f * u; grip = Lerp(0.02f, -0.26f, u); lift = 0.08f; size = 1.04f;
                    }
                    else
                    {
                        float u = Ease((t - 3f) / 17f);
                        ang = aim - 7f + (7f + CarryAng) * u; grip = Lerp(-0.26f, CarryGrip, u); lift = 0.08f * (1f - u); size = 1.04f - 0.04f * u;
                    }
                    return t < 20f;
                }
                default:
                {
                    // The sweep: back round behind, once right round and a little more, the jaws shut, and home.
                    if (t < 5f)
                    {
                        float u = Ease(t / 5f);
                        ang = aim + CarryAng - (CarryAng + 120f) * u; grip = Lerp(CarryGrip, 0.45f, u); open = Lerp(CarryOpen, 72f, u); lift = 0.05f * u; size = 1f + 0.06f * u;
                    }
                    else if (t < 19f)
                    {
                        float u = (t - 5f) / 14f;
                        float e = 0.5f * u + 0.5f * Ease(u);
                        ang = aim - 120f + 420f * e; grip = 0.45f; open = 72f; lift = 0.08f; size = 1.08f;
                    }
                    else if (t < 22f)
                    {
                        float u = Clamp01((t - 19f) / 2f);
                        ang = aim + 300f; grip = Lerp(0.45f, 0.36f, u); open = Lerp(72f, -5f, u); lift = 0.08f; size = 1.08f;
                    }
                    else
                    {
                        float u = Ease((t - 22f) / 10f);
                        ang = aim + 300f + (60f + CarryAng) * u; grip = Lerp(0.36f, CarryGrip, u); open = Lerp(-5f, CarryOpen, u); lift = 0.08f * (1f - u); size = 1.08f - 0.08f * u;
                    }
                    return t < 32f;
                }
            }
        }
    }
}
