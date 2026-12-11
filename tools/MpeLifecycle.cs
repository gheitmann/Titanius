using System;
using System.IO;
using MpeCore;

// Install -> update -> uninstall lifecycle against a throw-away client copy.
//   csc /platform:x86 /r:MpeCore.dll /out:MpeLifecycle.exe MpeLifecycle.cs
//   MpeLifecycle.exe <1.7 xml> <1.8 xml> <target MP folder>
class MpeLifecycle
{
    static int Count(string skin)
    {
        return Directory.Exists(skin) ? Directory.GetFiles(skin, "*", SearchOption.AllDirectories).Length : -1;
    }

    static void Main(string[] args)
    {
        var skin = Path.Combine(args[2], "data", "skin", "TITANIUS");
        Console.WriteLine("start files=" + Count(skin));

        var old = new PackageClass();
        if (!old.Load(args[0])) { Console.WriteLine("load 1.7 failed"); Environment.Exit(1); }
        old.Install(args[2]);
        Console.WriteLine("after 1.7: files=" + Count(skin) +
                          " ratingDialog=" + File.Exists(Path.Combine(skin, "DialogUserRating.xml")));

        var current = new PackageClass();
        if (!current.Load(args[1])) { Console.WriteLine("load 1.8 failed"); Environment.Exit(1); }
        current.Install(args[2]);
        Console.WriteLine("after 1.8: files=" + Count(skin) +
                          " ratingDialog=" + File.Exists(Path.Combine(skin, "DialogUserRating.xml")) +
                          " skinSettings=" + File.Exists(Path.Combine(skin, "SkinSettings.xml")));

        current.UnInstall();
        Console.WriteLine("after uninstall: files=" + Count(skin));
    }
}
