using System;
using MpeCore;

// Installs an .mpe1 into a throw-away MediaPortal copy for lifecycle tests.
// Never point this at a real installation.
//   csc /platform:x86 /r:MpeCore.dll /out:MpeInstall.exe MpeInstall.cs
class MpeInstall
{
    static int Main(string[] args)
    {
        if (args.Length < 2) { Console.WriteLine("usage: MpeInstall <package.mpe1> <target MediaPortal folder>"); return 2; }
        var package = new PackageClass();
        if (!package.Load(args[0])) { Console.WriteLine("Load failed"); return 1; }
        Console.WriteLine("package=" + package.GeneralInfo.Name + " " + package.GeneralInfo.Version);
        package.Install(args[1]);
        Console.WriteLine("install finished");
        return 0;
    }
}
