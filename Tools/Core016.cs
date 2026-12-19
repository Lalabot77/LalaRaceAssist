using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using LaunchPlugin;

internal static partial class Fixture
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static string root, path, repo;
    static int count;
    static void Check(bool ok, string label)
    {
        if (!ok) throw new Exception(label);
        ++count;
    }

    static string Digest(string file)
    {
        using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(file)));
    }

    static object Call(object owner, string method, params object[] args) =>
        owner.GetType().GetMethod(method, Private).Invoke(owner, args);

    static string Sample => File.ReadAllText(Path.Combine(repo, "Sample Simhub Folder jsons", "LalaPlugin", Name));

    static void Fresh(string json = null)
    {
        var folder = Directory.CreateDirectory(Path.Combine(root, Guid.NewGuid().ToString("N"))).FullName;
        typeof(PluginStorage).GetField("_commonBase", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, folder);
        path = PluginStorage.GetPluginFilePath(Name);
        Check(Path.GetDirectoryName(path) == Path.Combine(folder, "LalaPlugin"), "storage isolation");
        if (json != null) File.WriteAllText(path, json);
    }

    [STAThread]
    static void Main(string[] args)
    {
        AppDomain.CurrentDomain.AssemblyResolve += (_, e) => {
            var dll = Path.Combine(args[0], new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(dll) ? Assembly.LoadFrom(dll) : null;
        };
        repo = args[1];
        root = Directory.CreateDirectory(Path.Combine(Path.Combine(repo, "bin"), "Core016-" + Guid.NewGuid().ToString("N"))).FullName;
        try { Run(); Console.WriteLine(Name + " PASS " + count + " checks"); }
        finally { Directory.Delete(root, true); }
    }
}
