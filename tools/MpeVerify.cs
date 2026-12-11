using System;
using MpeCore;

// Reads an .mpe1 with MpeCore and reports the installable file count, the
// declared version and the dependency list. Used as a build gate.
//   csc /platform:x86 /r:MpeCore.dll /out:MpeVerify.exe MpeVerify.cs
class MpeVerify
{
    static int Main(string[] args)
    {
        if (args.Length < 1) { Console.WriteLine("usage: MpeVerify <package.mpe1>"); return 2; }
        var package = new PackageClass();
        if (!package.Load(args[0]))
        {
            Console.WriteLine("Load failed: " + args[0]);
            return 1;
        }
        Console.WriteLine("name=" + package.GeneralInfo.Name);
        Console.WriteLine("id=" + package.GeneralInfo.Id);
        Console.WriteLine("version=" + package.GeneralInfo.Version);
        Console.WriteLine("installable=" + package.GetInstallableFileCount());
        foreach (var dependency in package.Dependencies.Items)
            Console.WriteLine("dependency=" + dependency.Type + " " + dependency.MinVersion + " - " + dependency.MaxVersion + " warnOnly=" + dependency.WarnOnly);
        return 0;
    }
}
