
using System;

namespace CopilotManagedLeaksApp
{
    public static class Workload
    {
        public static void DoSmallAllocations()
        {
            for (int i = 0; i < 200; i++)
            {
                var s = new string('x', 256);
                if (i % 50 == 0)
                {
                    StaticCache.Add(Guid.NewGuid().ToString(), s);
                }
            }
        }
    }
}
