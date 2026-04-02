namespace CopilotManagedLeaksApp
{
    public static class Program
    {
        public static void Main()
        {
            Console.WriteLine("GitHub Copilot Managed Leaks Demo");
            Console.WriteLine("=== Leaky run: reproduce issue ===");


            Console.WriteLine("\nPress any key to start...");
            Console.ReadKey();


            // Demo: Event subscription leak via EventSubscriber

            // Define the total number of subscribers to create for testing the leak
            var subscriberCount = 2_000;

            Console.WriteLine($"Creating {subscriberCount} event subscribers...");

            // Local list to hold references to subscribers
            var subscribers = new List<EventSubscriber>();

            // Loop to create all subscribers
            for (int i = 0; i < subscriberCount; i++) {

                // Create new subscriber and add to list (subscribes to NotificationHub)
                subscribers.Add(new EventSubscriber($"S{i}"));

                // Every 10% of total subscribers (200), perform cleanup
                if ((i + 1) % (subscriberCount / 10) == 0) {

                    // Trigger event to test current subscribers
                    NotificationHub.Push($"msg-{i}");  // Expecting 200 records to be in cache after this push

                    Console.WriteLine($"Cache size: {StaticCache.Count}");

                    // Clear local references to subscribers (but event subscription keeps them alive!)
                    subscribers.Clear();

                    // Clear the static cache to observe memory behavior
                    StaticCache.Clear();

                    Console.WriteLine($"Cleared subscriber list and static cache after {i + 1} subscribers created");
                }
            }

            Console.WriteLine("\nSubscribers have been created");

            // Wait 3 seconds to allow observation
            Task.Delay(3000).Wait();

            subscribers.Clear();
            StaticCache.Clear();

            // Checking memory
            PrintMemory("\nAfter creating subscribers (before GC)");
            // Force garbage collection to attempt cleanup
            ForceFullGC();
            PrintMemory("After GC (subscribers should still be in memory due to event leak)");

            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        private static void PrintMemory(string label)
        {
            long bytes = GC.GetTotalMemory(false);
            Console.WriteLine($"{label}: {bytes / (1024.0 * 1024.0):F2} MB");
        }

        private static void ForceFullGC() {
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, true, true);
            GC.WaitForPendingFinalizers();
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, true, true);
        }
    }
}
