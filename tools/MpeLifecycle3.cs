using System;
using System.Collections;
using System.IO;
using MpeCore;
using MpeCore.Classes.ZipProvider;

// Headless lifecycle through the real package loader:
//   ZipProvider.Load(.mpe1) -> PackageClass.Install() -> UnInstall().
//   csc /platform:x86 /r:MpeCore.dll /out:MpeLifecycle3.exe MpeLifecycle3.cs
//   MpeLifecycle3.exe <1.7.mpe1> <1.8.mpe1> <target MP data folder> <target MP program folder> <fonts folder>
class MpeLifecycle3
{
    static string root, baseDir, fontsDir, skin;

    static void SetPaths()
    {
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
        Directory.CreateDirectory(fontsDir);
        paths["%Fonts%"] = fontsDir;
        Console.WriteLine("paths: skin=" + paths["%Skin%"] + " fonts=" + paths["%Fonts%"]);
    }

    static int Count()
    {
        return Directory.Exists(skin) ? Directory.GetFiles(skin, "*", SearchOption.AllDirectories).Length : -1;
    }

    static PackageClass Open(string package)
    {
        var zip = new ZipProviderClass();
        var loaded = zip.Load(package);
        foreach (var group in loaded.Groups.Items)
            group.Checked = true;
        return loaded;
    }

    static void Main(string[] args)
    {
        root = args[2];
        baseDir = args[3];
        fontsDir = args[4];
        skin = Path.Combine(root, "skin", "TITANIUS");
        SetPaths();
        Console.WriteLine("start files=" + Count());

        var old = Open(args[0]);
        old.Install(null);
        Console.WriteLine("after 1.7: files=" + Count() +
                          " ratingDialog=" + File.Exists(Path.Combine(skin, "DialogUserRating.xml")));

        var settings = Path.Combine(skin, "SkinSettings.xml");
        if (File.Exists(settings))
        {
            File.WriteAllText(settings, File.ReadAllText(settings).Replace("\"name\">Skin default<", "\"name\">USERMARKER<"));
        }

        var current = Open(args[1]);
        current.Install(null);
        bool marker = File.Exists(settings) && File.ReadAllText(settings).Contains("USERMARKER");
        Console.WriteLine("after 1.8: files=" + Count() +
                          " ratingDialog=" + File.Exists(Path.Combine(skin, "DialogUserRating.xml")) +
                          " settingsPreserved=" + marker +
                          " fonts=" + Directory.GetFiles(fontsDir).Length +
                          " plugin=" + File.Exists(Path.Combine(baseDir, "plugins", "process", "SkinTranslations.dll")));

        try
        {
            current.UnInstall();
            Console.WriteLine("after uninstall: files=" + Count());
        }
        catch (Exception e)
        {
            Console.WriteLine("uninstall failed: " + e.GetType().Name + ": " + e.Message);
        }
    }
}
