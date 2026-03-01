using System;
using System.IO;
using System.IO.Compression;
using System.Net;

namespace BepInExInstaller
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {

                string targetDirectory = Directory.GetCurrentDirectory();

                //Check if there is a Unity game in the current directory by finding a UnityPlayer.dll file.
                if (!File.Exists("UnityPlayer.dll"))
                {
                    //Try the parent folder as users generally take the default of "extract zip to a sub folder".
                    //  Which also happens to be why users have such a hard time installing BepInEx.
                    if (!File.Exists("../UnityPlayer.dll"))
                    {
                        Console.WriteLine("UnityPlayer.dll not found. Please make sure you are running this in the game directory.");
                        Console.ReadKey();
                        return;
                    }

                    targetDirectory = Directory.GetParent(targetDirectory).FullName;
                }

                //Check if BepInEx is already installed.
                if (Directory.Exists("BepInEx"))
                {
                    //  If so, ask the user if they want to update it.
                    Console.WriteLine("BepInEx detected. Do you want to update it? (y/n)");
                    var key = Console.ReadKey();
                    Console.WriteLine();
                    if (key.Key != ConsoleKey.Y)
                    {
                        return;
                    }
                }

                //Get the 5.x release from BepInEx's GitHub page.  
                //  Since 5.x is in LTS, this should be fine.  At the time of writing, 6.x is still in beta.
                string url = "https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.5/BepInEx_win_x64_5.4.23.5.zip";
                string zipPath = "BepInEx_win_x64_5.4.23.5.zip";

                Console.WriteLine($"Downloading BepInEx from {url} ...");
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                using (WebClient client = new WebClient())
                {
                    client.DownloadFile(url, zipPath);
                }

                //Extract the files directly into the current folder, overwriting any existing files.
                Console.WriteLine("Extracting files...");
                ExtractZip(targetDirectory, zipPath);
                File.Delete(zipPath);

                //Inform the user that the installation is complete and that they can start the game to use BepInEx.
                Console.WriteLine(
                    $"""

                    ** BepInEx core files are installed **

                    To complete the BepInEx installation, run the game once and then exit. This allows 
                    BepInEx to set up its folders and configuration files.  Once completed, the 
                    "<game folder>/BepInEx/plugin" directory will be created.  The folder _will not_ exist 
                    until the game is run once and exited.

                    To install mods, copy them to the BepInEx/plugin directory.
                    """);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        private static void ExtractZip(string targetDirectory, string zipPath)
        {
            //.NET Framework doesn't have Core's "overwrite" option for ZipFile, so we have to use the old ZipArchive method.
            using (ZipArchive archive = ZipFile.OpenRead(zipPath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    string zipFileTargetPath = Path.Combine(targetDirectory, entry.FullName);
                    string fileDirectory = Path.GetDirectoryName(zipFileTargetPath);

                    if (!Directory.Exists(fileDirectory)) Directory.CreateDirectory(fileDirectory);

                    if (!string.IsNullOrEmpty(entry.Name))
                    {
                        entry.ExtractToFile(zipFileTargetPath, true);
                    }
                }
            }
        }
    }
}
