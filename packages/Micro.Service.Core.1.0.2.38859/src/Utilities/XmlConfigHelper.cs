using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Micro.Service.Core.Utilities
{
    public static class XmlConfigHelper
    {
        public static T GetXMLConfigurationObject<T>() where T : new()
        {
            var obj = new T();
            Type type = typeof(T);
            string path = new Uri(type.Assembly.CodeBase).LocalPath;
            string configFilePath = string.Format(@"{0}\{1}.config", Path.GetDirectoryName(path), type.Name);
            XmlSerializer serializer = new XmlSerializer(type);

            string resourcePath = string.Format("{0}.{1}.xsd", type.Namespace, type.Name);
            string xsdFileContent = CommonHelper.GetResourceContent(type, resourcePath);

            XmlReaderSettings readerSettings = null;

            if (!string.IsNullOrEmpty(xsdFileContent))
            {
                var schemas = new XmlSchemaSet();

                using (var stringReader = new StringReader(xsdFileContent))
                {
                    schemas.Add(XmlSchema.Read(stringReader, null));

                    readerSettings = new XmlReaderSettings
                    {
                        Schemas = schemas,
                        ValidationType = ValidationType.Schema,
                        ValidationFlags = XmlSchemaValidationFlags.ProcessIdentityConstraints
                                          | XmlSchemaValidationFlags.ReportValidationWarnings
                    };
                }
            }

            using (StreamReader input = File.OpenText(configFilePath))
            {
                using (var reader = XmlReader.Create(input, readerSettings))
                {
                    obj = (T)Convert.ChangeType(serializer.Deserialize(reader), typeof(T));
                }
            }

            return obj;
        }
    }
}
