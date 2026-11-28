using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using System.Reflection;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;
using Exception = System.Exception;

namespace CadBridger.TestTool
{
    public class TestTool
    {
        private static readonly string PluginDirectory = Path.GetDirectoryName(typeof(TestTool).Assembly.Location) ?? string.Empty;
        private static readonly Dictionary<string, Assembly> ResolvedAssemblies = new(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, IExtensionApplication> LoadedApplications = new(StringComparer.OrdinalIgnoreCase);
        private static IExtensionApplication _toolApplication;
        private static bool _initialized;

        [CommandMethod("LOAD_DLL")]
        public static void LoadDll()
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            try
            {
                if (!_initialized)
                {
                    AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;
                    ResolvedAssemblies["CadBridger.Core"] = Assembly.Load(ReadAssemblyBytes("CadBridger.Core"));
                    _initialized = true;
                }
                DetachPreviousApplication();
                ResolvedAssemblies["CadBridger.Tool"] = Assembly.Load(ReadAssemblyBytes("CadBridger.Tool"));
                _toolApplication = (IExtensionApplication)ResolvedAssemblies["CadBridger.Tool"].CreateInstance("CadBridger.Tool.Main");
                _toolApplication.Initialize();
                LoadedApplications[$"{LoadedApplications.Count}"] = _toolApplication;
            }
            catch (Exception exception)
            {
                document?.Editor.WriteMessage((exception.InnerException ?? exception).Message + "\n");
            }
        }

        private static byte[] ReadAssemblyBytes(string assemblyName)
        {
            return File.ReadAllBytes(Path.Combine(PluginDirectory, assemblyName + ".dll"));
        }

        private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
        {
            string name = new AssemblyName(args.Name).Name;
            if (name == "CadBridger.Tool" || name == "CadBridger.TestTool") return null;
            if (ResolvedAssemblies.TryGetValue(name, out Assembly cachedAssembly)) return cachedAssembly;
            string path = Path.Combine(PluginDirectory, name + ".dll");
            if (!File.Exists(path)) return null;
            Assembly assembly = Assembly.Load(File.ReadAllBytes(path));
            ResolvedAssemblies[name] = assembly;
            return assembly;
        }

        private static void DetachPreviousApplication()
        {
            foreach (KeyValuePair<string, IExtensionApplication> loadedApplication in LoadedApplications)
            {
                loadedApplication.Value?.Terminate();
            }
            LoadedApplications.Clear();
        }
    }
}