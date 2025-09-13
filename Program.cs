
using System;
using System.Management;
using System.IO;
using System.Threading;


class Program {
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("Getting info~");

            string report = "";

            string SystemData = "select Caption, Version from Win32_OperatingSystem";
            string HardDiskSerialNumber = "select SerialNumber from Win32_PhysicalMedia";
            string RamSize = "select TotalPhysicalMemory from Win32_ComputerSystem";
            string Temp = "select CurrentTemperature  from MSAcpi_ThermalZoneTemperature";

            //Systemdata
            ManagementObjectSearcher DataSearcher = new ManagementObjectSearcher(SystemData);
            ManagementObjectCollection DataCollection = DataSearcher.Get();

            foreach (ManagementObject obj in DataCollection)
            {
                string line = $"OS = {obj["Caption"]}, Version = {obj["Version"]}";
                Console.WriteLine(line);
                report += line + "\n";
            }

            //ramssize
            ManagementObjectSearcher ramSearcher = new ManagementObjectSearcher(RamSize);
            ManagementObjectCollection ramCollection = ramSearcher.Get();

            foreach (ManagementObject obj in ramCollection)
            {
                if (obj["TotalPhysicalMemory"] != null)
                {
                    double bytes = Convert.ToDouble(obj["TotalPhysicalMemory"]);
                    double gb = bytes / (1024 * 1024 * 1024);

                    string line = $"RAM = {gb:0.00} GB";
                    Console.WriteLine(line);

                    report += line + "\n";
                }
            }

            ////serial num
            ManagementObjectSearcher diskSearcher = new ManagementObjectSearcher(HardDiskSerialNumber);
            ManagementObjectCollection diskCollection = diskSearcher.Get();

            foreach (ManagementObject obj in diskCollection)
            {
                if (obj["SerialNumber"] != null)
                {
                    string line = $"Disk Serial = {obj["SerialNumber"]}";
                    Console.WriteLine(line);

                    report += line + "\n";
                }
            }
            
            ///save file
            string path = @"C:\SystemInfo\report.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.AppendAllText(path, $"[{DateTime.Now}]\n{report}\n");

            Console.WriteLine("System info logged.");

            // Wait 1 minute
            Thread.Sleep(60000);
        }
    }
}


