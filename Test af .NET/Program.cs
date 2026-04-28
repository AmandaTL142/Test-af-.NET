using System;
using System.Runtime.InteropServices;

class Program
{
    static void Main()
    {
        // Identificer operativsystemet
        string osName = "Ukendt";
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            osName = "Windows";
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            osName = "Linux";
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            osName = "MacOS";
        }

        // Find hjemmemappen
        string homeDir = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        // Udskriv resultatet iht. opgavebeskrivelsen 
        Console.WriteLine($"Din OS: {osName}.");
        Console.WriteLine($"Din home directory er: {homeDir}");
    }
}