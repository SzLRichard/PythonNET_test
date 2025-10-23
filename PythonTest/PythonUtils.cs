using Python.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PythonTest
{
    public static class PythonUtils
    {
        private static bool _initialized = false;

        private static void EnsureInitialized()
        {
            if (_initialized) return;

            DotNetEnv.Env.Load();
            string? pythonDll = Environment.GetEnvironmentVariable("PYTHONDLL");

            if (string.IsNullOrEmpty(pythonDll))
            {
                throw new InvalidOperationException(
                    "Environment variable PYTHONDLL is not set. Please set it to your Python DLL."
                );
            }

            Runtime.PythonDLL = pythonDll;
            PythonEngine.Initialize();
            _initialized = true;
        }

        public static object? RunModule(string directoryPath, string filename, string functionName = "main", params object[] args)
        {
            EnsureInitialized();

            using (Py.GIL())
            {
                dynamic sys = Py.Import("sys");
                dynamic os = Py.Import("os");

                string pyRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, directoryPath);
                if (!sys.path.__contains__(pyRoot))
                    sys.path.insert(0, pyRoot);


                try
                {
                    using var module = Py.Import(filename);
                    using var func = module.GetAttr(functionName);

                    // convert args manually and call using PyObject.Invoke()
                    using var pyArgs = new PyTuple(args.Select(PyObject.FromManagedObject).ToArray());
                    using var pyResult = func.Invoke(pyArgs);

                    if (pyResult.IsNone())
                        return null;

                    return pyResult.AsManagedObject(typeof(object));
                }
                catch (PythonException ex)
                {
                    Console.WriteLine($"Python error: {ex.Message}");
                    Console.WriteLine(ex.StackTrace);
                    throw;
                }
            }
        }

    }
}
