using Autodesk.AutoCAD.Runtime;
using System.Reflection;
using Path = System.IO.Path;

namespace TestTool
{
    public class TestTool : IExtensionApplication
    {
        private readonly string _pluginPath = Path.GetDirectoryName(typeof(TestTool).Assembly.Location) ?? string.Empty;

        private readonly Dictionary<string, Assembly> _cache = new(StringComparer.OrdinalIgnoreCase);

        private readonly List<string> _dependAssemblys = new List<string>() { "CadBridger.Core" };

        private readonly List<string> _pluginAssemblys = new List<string>() { "CadBridger.Tool" };

        [CommandMethod("LOAD_PLUDIN")]
        public void LoadPluhin()
        {
            foreach (string assemblyName in _pluginAssemblys)
            {
                _cache[assemblyName] = Assembly.Load(File.ReadAllBytes(Path.Combine(_pluginPath, assemblyName + ".dll")));
            }
        }

        private Assembly? OnAssemblyResolve(object sender, ResolveEventArgs args)
        {
            string name = new AssemblyName(args.Name).Name;
            if (_cache.TryGetValue(name, out Assembly cached))
                return cached;

            string path = Path.Combine(_pluginPath, name + ".dll");
            if (File.Exists(path))
            {
                Assembly assembly = Assembly.Load(File.ReadAllBytes(path));
                _cache[name] = assembly;
                return assembly;
            }
            return null;
        }

        public void Initialize()
        {
            AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;

            foreach (string assemblyName in _dependAssemblys)
            {
                _cache[assemblyName] = Assembly.Load(File.ReadAllBytes(Path.Combine(_pluginPath, assemblyName + ".dll")));
            }

            foreach (string assemblyName in _pluginAssemblys)
            {
                _cache[assemblyName] = Assembly.Load(File.ReadAllBytes(Path.Combine(_pluginPath, assemblyName + ".dll")));
            }
        }

        public void Terminate()
        {
        }
    }
}