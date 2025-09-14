using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Common.Mathematics
{
    public static partial class mathx
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 mul(int2 a, float b)
        {
            return new float2(a.x * b, a.y * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 mul(int3 a, float b)
        {
            return new float3(a.x * b, a.y * b, a.z * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 mul(int4 a, float b)
        {
            return new float4(a.x * b, a.y * b, a.z * b, a.w * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 mul(float a, int2 b)
        {
            return new float2(a * b.x, a * b.y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 mul(float a, int3 b)
        {
            return new float3(a * b.x, a * b.y, a * b.z);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 mul(float a, int4 b)
        {
            return new float4(a * b.x, a * b.y, a * b.z, a * b.w);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 mul(uint2 a, float b)
        {
            return new float2(a.x * b, a.y * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 mul(uint3 a, float b)
        {
            return new float3(a.x * b, a.y * b, a.z * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 mul(uint4 a, float b)
        {
            return new float4(a.x * b, a.y * b, a.z * b, a.w * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 mul(float a, uint2 b)
        {
            return new float2(a * b.x, a * b.y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 mul(float a, uint3 b)
        {
            return new float3(a * b.x, a * b.y, a * b.z);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 mul(float a, uint4 b)
        {
            return new float4(a * b.x, a * b.y, a * b.z, a * b.w);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 mul(byte2 a, float b)
        {
            return new float2(a.x * b, a.y * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 mul(byte3 a, float b)
        {
            return new float3(a.x * b, a.y * b, a.z * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 mul(byte4 a, float b)
        {
            return new float4(a.x * b, a.y * b, a.z * b, a.w * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 mul(float a, byte2 b)
        {
            return new float2(a * b.x, a * b.y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3 mul(float a, byte3 b)
        {
            return new float3(a * b.x, a * b.y, a * b.z);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4 mul(float a, byte4 b)
        {
            return new float4(a * b.x, a * b.y, a * b.z, a * b.w);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int2 mul(byte2 a, int b)
        {
            return new int2(a.x * b, a.y * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int3 mul(byte3 a, int b)
        {
            return new int3(a.x * b, a.y * b, a.z * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int4 mul(byte4 a, int b)
        {
            return new int4(a.x * b, a.y * b, a.z * b, a.w * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int2 mul(int a, byte2 b)
        {
            return new int2(a * b.x, a * b.y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int3 mul(int a, byte3 b)
        {
            return new int3(a * b.x, a * b.y, a * b.z);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int4 mul(int a, byte4 b)
        {
            return new int4(a * b.x, a * b.y, a * b.z, a * b.w);
        }
    }
}