using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Common.Mathematics
{
    public static class Bool4Extensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool all(this bool4 self)
        {
            return (
                self.x &&
                self.y &&
                self.z &&
                self.w
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool any(this bool4 self)
        {
            return (
                self.x ||
                self.y ||
                self.z ||
                self.w
            );
        }
    }
}