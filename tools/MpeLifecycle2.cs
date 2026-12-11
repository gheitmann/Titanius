using System;
using System.Collections;
using System.IO;
using System.Reflection;
using MpeCore;

// Isolated MPEI lifecycle: install 1.7, update to 1.8, uninstall - with the
// MPE path provider redirected to a throw-away client copy.
//   csc /platform:x86 /r:MpeCore.dll /out:MpeLifecycle2.exe MpeLifecycle2.cs
class MpeLifecycle2
{
    static string root;
    static string baseDir;
    static string fontsDir;

    static void SetPaths()
    {
        MpeInstaller.Init();
        var providers = (IDictionary)MpeInstaller.PathProviders;
        var provider = providers["MediaPortalPaths"];
        var paths = (IDictionary)provider.GetType().GetProperty("Paths").GetValue(provider, null);
        paths["%Base%"] = baseDir;
        paths["%Skin%"] = Path.Combine(root, "data", "skin");
        paths["%Config%"] = Path.Combine(root, "data");
        paths["%Thumbs%"] = Path.Combine(root, "data", "thumbs");
        paths["%Cache%"] = Path.Combine(root, "data", "cache");
        paths["%Plugins%"] = Path.Combine(baseDir, "plugins");
        paths["%Log%"] = Path.Combine(root, "data", "log");
        Directory.CreateDirectory(fontsDir);
        paths["%Fonts%"] = fontsDir;
        paths["%Language%"] = Path.Combine(root, "data", "language");
        paths["%Database%"] = Path.Combine(root, "data", "database");
        Console.WriteLine("paths redirected to " + root);
    }

    static void SelectAll(PackageClass package)
    {
        foreach (var item in package.Groups.Items)
        {
            item.Checked = true;
            Console.WriteLine("group " + item.Name + " checked");
        }
    }

    static int Count(string skin)
    {
        return Directory.Exists(skin) ? Directory.GetFiles(skin, "*", SearchOption.AllDirectories).Length : -1;
    }

    static void Main(string[] args)
    {
        root = args[2];
        baseDir = args.Length > 5 ? args[5] : root;
        fontsDir = args.Length > 6 ? args[6] : Path.Combine(root, "data", "fonts");
        var skin = Path.Combine(root, "data", "skin", "TITANIUS");
        SetPaths();
        Console.WriteLine("start files=" + Count(skin));

        var old = new PackageClass();
        if (!old.Load(args[0])) { Console.WriteLine("load 1.7 failed"); Environment.Exit(1); }
        old.GeneralInfo.Location = args.Length > 3 ? args[3] : Path.GetDirectoryName(args[0]);
        Console.WriteLine("old location=" + old.GeneralInfo.Location);
        SelectAll(old);
        old.Silent = true;
        old.GetFilePaths();
        Console.WriteLine("old silent=" + old.Silent + " deps=" + old.CheckDependency(true));
        old.Install(args[0]);
        Console.WriteLine("after 1.7: files=" + Count(skin) +
                          " ratingDialog=" + File.Exists(Path.Combine(skin, "DialogUserRating.xml")));

        var settings = Path.Combine(skin, "SkinSettings.xml");
        if (File.Exists(settings))
        {
            var text = File.ReadAllText(settings).Replace("\"name\">Skin default<", "\"name\">USERMARKER<");
            File.WriteAllText(settings, text);
        }

        var current = new PackageClass();
        if (!current.Load(args[1])) { Console.WriteLine("load 1.8 failed"); Environment.Exit(1); }
        current.GeneralInfo.Location = args.Length > 4 ? args[4] : Path.GetDirectoryName(args[1]);
        Console.WriteLine("new location=" + current.GeneralInfo.Location);
        SelectAll(current);
        current.Silent = true;
        current.GetFilePaths();
        Console.WriteLine("new silent=" + current.Silent + " deps=" + current.CheckDependency(true));
        current.Install(args[1]);
        bool marker = File.Exists(settings) && File.ReadAllText(settings).Contains("USERMARKER");
        Console.WriteLine("after 1.8: files=" + Count(skin) +
                          " ratingDialog=" + File.Exists(Path.Combine(skin, "DialogUserRating.xml")) +
                          " settingsPreserved=" + marker +
                          " fonts=" + Directory.GetFiles(Path.Combine(root, "data", "fonts")).Length +
                          " plugin=" + File.Exists(Path.Combine(root, "plugins", "process", "SkinTranslations.dll")));

        try
        {
            current.UnInstall();
            Console.WriteLine("after uninstall: files=" + Count(skin));
        }
        catch (Exception e)
        {
            Console.WriteLine("uninstall failed: " + e.GetType().Name + " " + e.Message);
        }
    }
}
