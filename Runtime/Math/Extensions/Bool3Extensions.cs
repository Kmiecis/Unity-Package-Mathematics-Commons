using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Common.Mathematics
{
    public static class Bool3Extensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool all(this bool3 self)
        {
            return (
                self.x &&
                self.y &&
                self.z
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool any(this bool3 self)
        {
            return (
                self.x ||
                self.y ||
                self.z
            );
        }
    }
}