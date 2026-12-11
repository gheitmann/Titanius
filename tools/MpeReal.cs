using System;
using System.Collections;
using System.IO;
using MpeCore;
using MpeCore.Classes.ZipProvider;

// Real-installation probe: 1.8 install -> verify -> uninstall.
// Run elevated (writes %Fonts% and %Plugins%), usage:
//   MpeReal.exe <TITANIUS-1.8.0.0-MP139.mpe1> <real MP data folder> <real MP program folder> <Windows\Fonts>
class MpeReal
{
    static string skin, plugin;

    static void Main(string[] args)
    {
        string root = args[1], baseDir = args[2], fonts = args[3];
        skin = Path.Combine(root, "skin", "TITANIUS");
        plugin = Path.Combine(baseDir, "plugins", "process", "SkinTranslations.dll");

        MpeInstaller.Init();
        var providers = (IDictionary)MpeInstaller.PathProviders;
        var provider = providers["MediaPortalPaths"];
        var paths = (IDictionary)provider.GetType().GetProperty("Paths").GetValue(provider, null);
        paths["%Base%"] = baseDir;
        paths["%Skin%"] = Path.Combine(root, "skin");
        paths["%Config%"] = root;
        paths["%Thumbs%"] = Path.Combine(root, "thumbs");
        paths["%Cache%"] = Path.Combine(root, "cache");
        paths["%Plugins%"] = Path.Combine(baseDir, "plugins");
        paths["%Log%"] = Path.Combine(root, "log");
        paths["%Language%"] = Path.Combine(root, "language");
        paths["%Database%"] = Path.Combine(root, "database");
        paths["%Fonts%"] = fonts;

        Console.WriteLine("isElevated=" + (new System.Security.Principal.WindowsPrincipal(
            System.Security.Principal.WindowsIdentity.GetCurrent()))
            .IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator));

        var package = new ZipProviderClass().Load(args[0]);
        foreach (var group in package.Groups.Items) group.Checked = true;
        package.Install(null);

        int files = Directory.GetFiles(skin, "*", SearchOption.AllDirectories).Length;
        Console.WriteLine("install: files=" + files +
            " ratingDialog=" + File.Exists(Path.Combine(skin, "DialogUserRating.xml")) +
            " fonts=" + Directory.GetFiles(fonts, "Avalon*.ttf").Length +
            " plugin=" + File.Exists(plugin) +
            " registered=" + package.UnInstallInfo.Items.Count);

        try
        {
            package.UnInstall();
            int left = Directory.Exists(skin) ? Directory.GetFiles(skin, "*", SearchOption.AllDirectories).Length : 0;
            Console.WriteLine("uninstall: files=" + left +
                " fonts=" + Directory.GetFiles(fonts, "Avalon*.ttf").Length +
                " plugin=" + File.Exists(plugin));
        }
        catch (Exception e)
        {
            Console.WriteLine("uninstall failed: " + e.GetType().Name + ": " + e.Message);
        }
    }
}
