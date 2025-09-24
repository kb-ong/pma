using System;
using System.IO;

namespace Micro.Service.Core.Utilities
{
    public static class CommonHelper
    {
        public static string GetResourceContent(Type assembly, string path)
        {
            if (assembly == null)
            {
                throw new ArgumentNullException("assembly");
            }
            string result;

            using (Stream stream = assembly.Assembly.GetManifestResourceStream(path))
            {
                if (stream == null)
                {
                    throw new FileNotFoundException(
                        String.Format("Resource '{0}' was not found in assembly '{1}'", path, assembly.Assembly.GetName().Name));
                }

                using (var sr = new StreamReader(stream))
                {
                    result = sr.ReadToEnd();
                }
            }
            return result;
        }
    }
}
