using System.Diagnostics;
using System.Runtime.InteropServices;

namespace MemoryLeakDemo {
    class Program {

        static List<byte[]> leakyList = new List<byte[]>();

        // Event handler leak simulation
        class LeakyEventSource {
            public event EventHandler? LeakyEvent;
            public void Raise() => LeakyEvent?.Invoke(this, EventArgs.Empty);
        }

        class LeakySubscriber {
            public void Handle(object? sender, EventArgs e) { /* do nothing */ }
        }

        // Unmanaged resource leak simulation
        static List<FileStream> leakyStreams = new List<FileStream>();

        static void Main(string[] args) {
            Console.WriteLine("Memory Leak Demo started. Press Ctrl+C to exit.");

            Console.WriteLine("\n\n========== Executing first cycle. ==========");
            DoWork();

            Console.WriteLine("\n\n========== Executing second cycle. ==========");
            DoWork();

            Console.WriteLine("\nSimulation complete. Press Ctrl+C to exit.");
            while (true) {
                Thread.Sleep(1000);
            }
        }

        private static void DoWork() {
            // 1. Static collection leak: 100 x 256KB. Goes to LOH as the size is >85K
            for (int i = 0; i < 200; i++) {
                leakyList.Add(new byte[256 * 1024]);
            }
            Console.WriteLine($"\nLeaky static list: {leakyList.Count} x 256KB = {leakyList.Count * 256 / 1024.0:F2} MB");
            Task.Delay(2000).Wait(); // Simulate some delay

            // 2. Event handler leak: 10 subscribers
            var eventSource = new LeakyEventSource();
            for (int i = 0; i < 20; i++) {
                var subscriber = new LeakySubscriber();
                eventSource.LeakyEvent += subscriber.Handle;
            }
            Console.WriteLine("\nLeaky event handlers: 10 subscribers attached and never unsubscribed.");
            Task.Delay(2000).Wait(); // Simulate some delay

            // 3. Unmanaged resource leak: 5 FileStreams not disposed
            for (int i = 0; i < 10; i++) {
                // Open file in memory (use temp file)
                var fs = new FileStream(Path.GetRandomFileName(), FileMode.OpenOrCreate);
                leakyStreams.Add(fs);
            }
            Console.WriteLine("\nLeaky FileStreams: 5 streams opened and never disposed.");
            Task.Delay(2000).Wait(); // Simulate some delay

            // Generate memory dump
            string dumpPath = $"memdump_{DateTime.Now:yyyyMMdd_HHmmss}.dmp";
            Console.WriteLine($"\nGenerating memory dump to: {dumpPath}");
            CreateMemoryDump(dumpPath);
        }


        /****
         * Memory dump generation using DbgHelp.dll
         ****/

        const int MiniDumpWithFullMemory = 0x00000002;

        // Static list to hold references and cause a memory leak (reduced size)
        [DllImport("Dbghelp.dll", SetLastError = true)]
        static extern bool MiniDumpWriteDump(
            IntPtr hProcess,
            uint ProcessId,
            IntPtr hFile,
            int DumpType,
            IntPtr ExceptionParam,
            IntPtr UserStreamParam,
            IntPtr CallbackParam);

        static void CreateMemoryDump(string filename) {
            using var fs = new FileStream(filename, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
            var process = Process.GetCurrentProcess();

            bool success = MiniDumpWriteDump(
                process.Handle,
                (uint)process.Id,
                fs.SafeFileHandle.DangerousGetHandle(),
                MiniDumpWithFullMemory,
                IntPtr.Zero,
                IntPtr.Zero,
                IntPtr.Zero);

            if (success) {
                Console.WriteLine($"Memory dump created: {Path.GetFullPath(filename)}");
            } else {
                Console.WriteLine($"Failed to create dump. Error: {Marshal.GetLastWin32Error()}");
            }
        }


    }
}
