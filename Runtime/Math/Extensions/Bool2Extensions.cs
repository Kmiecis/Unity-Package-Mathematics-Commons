using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Common.Mathematics
{
    public static class Bool2Extensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool all(this bool2 self)
        {
            return (
                self.x &&
                self.y
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool any(this bool2 self)
        {
            return (
                self.x ||
                self.y
            );
        }
    }
}