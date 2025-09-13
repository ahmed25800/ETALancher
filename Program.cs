using System;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;

class Program
{
    static void Main(string[] args)
    {
        int portToCheck = 5000; // البورت اللي عايز تتأكد منه
        string exePath = @"C:\ETAPublish";
        string url = "http://localhost:5000";

        if (IsPortInUse(portToCheck))
        {
            PortHelper.StopProcessOnPort(portToCheck);
        }
        // شغّل الـ EXE الرئيسي
        Process.Start(new ProcessStartInfo
            {
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden,

                FileName = $@"{exePath}\ETA.Integrator.Server.exe",
                UseShellExecute = true,
                WorkingDirectory = exePath
            });
        
       

            // افتح الـ URL في default browser
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
    }

    // دالة للتحقق لو البورت مستخدم
    static bool IsPortInUse(int port)
    {
        var ipProps = IPGlobalProperties.GetIPGlobalProperties();
        var listeners = ipProps.GetActiveTcpListeners();
        return listeners.Any(l => l.Port == port);
    }
}
