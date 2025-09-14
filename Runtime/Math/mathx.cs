using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Common.Mathematics
{
    /// <summary> Extended math library </summary>
    public static class mathx
    {
        public const float EPS = 1e-6f;

        public const float ROOT_2 = 1.41421356237f;
        public const float ROOT_3 = 1.73205080757f;
        public const float ROOT_5 = 2.23606797750f;


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool approx(float a, float b)
        {
            return math.abs(b - a) < math.max(1E-06f * math.max(math.abs(a), math.abs(b)), float.Epsilon * 8f);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool approx(float2 a, float2 b)
        {
            return (
                approx(a.x, b.x) &&
                approx(a.y, b.y)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool approx(float3 a, float3 b)
        {
            return (
                approx(a.x, b.x) &&
                approx(a.y, b.y) &&
                approx(a.z, b.z)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool approx(float4 a, float4 b)
        {
            return (
                approx(a.x, b.x) &&
                approx(a.y, b.y) &&
                approx(a.z, b.z) &&
                approx(a.w, b.w)
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int ceil_to_int(float v)
        {
            return (int)math.ceil(v);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int2 ceil_to_int(float2 v)
        {
            return (int2)math.ceil(v);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int3 ceil_to_int(float3 v)
        {
            return (int3)math.ceil(v);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int4 ceil_to_int(float4 v)
        {
            return (int4)math.ceil(v);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int floor_to_int(float v)
        {
            return (int)math.floor(v);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int2 floor_to_int(float2 v)
        {
            return (int2)math.floor(v);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int3 floor_to_int(float3 v)
        {
            return (int3)math.floor(v);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int4 floor_to_int(float4 v)
        {
            return (int4)math.floor(v);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int round_to_int(float v)
        {
            return (int)math.round(v);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int2 round_to_int(float2 v)
        {
            return (int2)math.round(v);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int3 round_to_int(float3 v)
        {
            return (int3)math.round(v);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int4 round_to_int(float4 v)
        {
            return (int4)math.round(v);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float mod(float f, float m)
        {
            return f - m * math.floor(f / m);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 mod(float2 v, float2 m)
        {
            return new float2(
                mod(v.x, m.x),
                mod(v.y, m.y)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 mod(float3 v, float3 m)
        {
            return new float3(
                mod(v.x, m.x),
                mod(v.y, m.y),
                mod(v.z, m.z)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 mod(float4 v, float4 m)
        {
            return new float4(
                mod(v.x, m.x),
                mod(v.y, m.y),
                mod(v.z, m.z),
                mod(v.w, m.w)
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool iseven(int v)
        {
            return v % 2 == 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool isodd(int v)
        {
            return v % 2 != 0;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 perpendicular(float2 v)
        {
            return new float2(v.y, -v.x);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int nextindex(int i, int count)
        {
            return (i + 1) % count;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int previndex(int i, int count)
        {
            return (i - 1 + count) % count;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int incrindex(int i, int count, int offset)
        {
            return (i + offset) % count;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int decrindex(int i, int count, int offset)
        {
            return (i - offset + count) % count;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double lerp(double v0, double v1, double v2, float3 w)
        {
            return v0 * w.x + v1 * w.y + v2 * w.z;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double2 lerp(double2 v0, double2 v1, double2 v2, float3 w)
        {
            return v0 * w.x + v1 * w.y + v2 * w.z;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3 lerp(double3 v0, double3 v1, double3 v2, float3 w)
        {
            return v0 * w.x + v1 * w.y + v2 * w.z;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4 lerp(double4 v0, double4 v1, double4 v2, float3 w)
        {
            return v0 * w.x + v1 * w.y + v2 * w.z;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float lerp(float v0, float v1, float v2, float3 w)
        {
            return v0 * w.x + v1 * w.y + v2 * w.z;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 lerp(float2 v0, float2 v1, float2 v2, float3 w)
        {
            return v0 * w.x + v1 * w.y + v2 * w.z;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 lerp(float3 v0, float3 v1, float3 v2, float3 w)
        {
            return v0 * w.x + v1 * w.y + v2 * w.z;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 lerp(float4 v0, float4 v1, float4 v2, float3 w)
        {
            return v0 * w.x + v1 * w.y + v2 * w.z;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 mul(float a, int2 b)
        {
            return new float2(
                a * b.x,
                a * b.y
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 mul(float a, int3 b)
        {
            return new float3(
                a * b.x,
                a * b.y,
                a * b.z
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 mul(float a, int4 b)
        {
            return new float4(
                a * b.x,
                a * b.y,
                a * b.z,
                a * b.w
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 mul(int2 a, float b)
        {
            return new float2(
                a.x * b,
                a.y * b
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 mul(int3 a, float b)
        {
            return new float3(
                a.x * b,
                a.y * b,
                a.z * b
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 mul(int4 a, float b)
        {
            return new float4(
                a.x * b,
                a.y * b,
                a.z * b,
                a.w * b
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 mul(float a, uint2 b)
        {
            return new float2(
                a * b.x,
                a * b.y
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 mul(float a, uint3 b)
        {
            return new float3(
                a * b.x,
                a * b.y,
                a * b.z
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 mul(float a, uint4 b)
        {
            return new float4(
                a * b.x,
                a * b.y,
                a * b.z,
                a * b.w
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 mul(uint2 a, float b)
        {
            return new float2(
                a.x * b,
                a.y * b
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 mul(uint3 a, float b)
        {
            return new float3(
                a.x * b,
                a.y * b,
                a.z * b
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 mul(uint4 a, float b)
        {
            return new float4(
                a.x * b,
                a.y * b,
                a.z * b,
                a.w * b
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 mul(float a, byte2 b)
        {
            return new float2(
                a * b.x,
                a * b.y
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 mul(float a, byte3 b)
        {
            return new float3(
                a * b.x,
                a * b.y,
                a * b.z
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 mul(float a, byte4 b)
        {
            return new float4(
                a * b.x,
                a * b.y,
                a * b.z,
                a * b.w
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 mul(byte2 a, float b)
        {
            return new float2(
                a.x * b,
                a.y * b
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 mul(byte3 a, float b)
        {
            return new float3(
                a.x * b,
                a.y * b,
                a.z * b
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 mul(byte4 a, float b)
        {
            return new float4(
                a.x * b,
                a.y * b,
                a.z * b,
                a.w * b
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float lerp(int x, int y, float s)
        {
            return x + (s * (y - x));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 lerp(int2 x, int2 y, float s)
        {
            return x + mul(s, (y - x));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 lerp(int3 x, int3 y, float s)
        {
            return x + mul(s, (y - x));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 lerp(int4 x, int4 y, float s)
        {
            return x + mul(s, (y - x));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float lerp(uint x, uint y, float s)
        {
            return x + (s * (y - x));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 lerp(uint2 x, uint2 y, float s)
        {
            return x + mul(s, (y - x));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 lerp(uint3 x, uint3 y, float s)
        {
            return x + mul(s, (y - x));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 lerp(uint4 x, uint4 y, float s)
        {
            return x + mul(s, (y - x));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float lerp(byte x, byte y, float s)
        {
            return x + (s * (y - x));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 lerp(byte2 x, byte2 y, float s)
        {
            return x + mul(s, (y - x));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 lerp(byte3 x, byte3 y, float s)
        {
            return x + mul(s, (y - x));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 lerp(byte4 x, byte4 y, float s)
        {
            return x + mul(s, (y - x));
        }


        /// <summary> Normalizes value x to a range [a, b] </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float unlerp(float a, float b, float v)
        {
            return (v - a) / (b - a);
        }

        /// <summary> Normalizes componentwise value x to a range [a, b] </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 unlerp(float2 a, float2 b, float2 v)
        {
            return new float2(
                unlerp(a.x, b.x, v.x),
                unlerp(a.y, b.y, v.y)
            );
        }

        /// <summary> Normalizes componentwise value x to a range [a, b] </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 unlerp(float3 a, float3 b, float3 v)
        {
            return new float3(
                unlerp(a.x, b.x, v.x),
                unlerp(a.y, b.y, v.y),
                unlerp(a.z, b.z, v.z)
            );
        }

        /// <summary> Normalizes componentwise value x to a range [a, b] </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 unlerp(float4 a, float4 b, float4 v)
        {
            return new float4(
                unlerp(a.x, b.x, v.x),
                unlerp(a.y, b.y, v.y),
                unlerp(a.z, b.z, v.z),
                unlerp(a.w, b.w, v.w)
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool iszero(float f)
        {
            return math.abs(f) < EPS;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool iszero(float2 v)
        {
            return (
                iszero(v.x) &&
                iszero(v.y)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool iszero(float3 v)
        {
            return (
                iszero(v.x) &&
                iszero(v.y) &&
                iszero(v.z)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool iszero(float4 v)
        {
            return (
                iszero(v.x) &&
                iszero(v.y) &&
                iszero(v.z) &&
                iszero(v.w)
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool isequal(float a, float b)
        {
            return iszero(b - a);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool isequal(float2 a, float2 b)
        {
            return iszero(b - a);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool isequal(float3 a, float3 b)
        {
            return iszero(b - a);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool isequal(float4 a, float4 b)
        {
            return iszero(b - a);
        }
    }
}
