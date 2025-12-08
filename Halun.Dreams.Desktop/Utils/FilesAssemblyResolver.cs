using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

public static class FilesAssemblyResolver
{
    private static string? _dllPath;

    public static void Initialize()
    {
        // base folder of app
        string baseDir = AppContext.BaseDirectory;

        // DLL folder
        _dllPath = Path.Combine(baseDir, "files");

        if (!Directory.Exists(_dllPath))
            return;

        AssemblyLoadContext.Default.Resolving += ResolveAssembly;
    }

    private static Assembly? ResolveAssembly(AssemblyLoadContext ctx, AssemblyName name)
    {
        if (_dllPath == null) return null;

        string dllFile = Path.Combine(_dllPath, name.Name + ".dll");

        if (File.Exists(dllFile))
            return ctx.LoadFromAssemblyPath(dllFile);

        return null;
    }
}
