using Unity.Mathematics;

namespace Common.Mathematics
{
    public static class noisex
    {
        public static float cnoise(float x, float y,
            int octaves = 1, float persistance = 0.5f, float lacunarity = 2.0f,
            float sx = 1.0f, float sy = 1.0f)
        {
            float amplitude = 1.0f;
            float frequency = 1.0f;
            float value = 0.0f;

            for (int _ = 0; _ < octaves; ++_)
            {
                var sample = new float2(
                    (x * sx) * frequency,
                    (y * sy) * frequency
                );

                float pv = noise.cnoise(sample);
                value += pv * amplitude;

                amplitude *= persistance;
                frequency *= lacunarity;
            }

            return value;
        }

        public static float cnoise_smooth(float value, int octaves = 1, float persistance = 0.5f)
        {
            var pmin = 0.0f;
            var pmax = 1.0f;

            for (uint i = 1; i < octaves; ++i)
            {
                var ppow = math.pow(persistance, i);
                pmin += ppow * 0.25f;
                pmax += ppow * 0.75f;
            }

            return math.remap(pmin, pmax, 0.0f, 1.0f, value);
        }
    }
}
