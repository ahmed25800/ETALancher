using System.Diagnostics;
using System.Text.RegularExpressions;

public class PortHelper
{
    public static void StopProcessOnPort(int port)
    {
        try
        {
            // Execute netstat to find the PID using the port
            var startInfo = new ProcessStartInfo
            {
                FileName = "netstat",
                Arguments = "-a -n -o",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (var process = Process.Start(startInfo))
            {
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                // Regex to find the line with the port in LISTENING state
                var regex = new Regex(@"\s*TCP\s*\S+\:" + port + @"\s*\S+\s*LISTENING\s*(\d+)", RegexOptions.IgnoreCase);
                var match = regex.Match(output);

                if (match.Success)
                {
                    int pid = int.Parse(match.Groups[1].Value);
                    var proc = Process.GetProcessById(pid);
                    proc.Kill();
                    proc.WaitForExit();
                    Console.WriteLine($"Process {pid} on port {port} stopped successfully.");
                }
                else
                {
                    Console.WriteLine($"No process is listening on port {port}.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to stop process on port {port}: {ex.Message}");
        }
    }
}
