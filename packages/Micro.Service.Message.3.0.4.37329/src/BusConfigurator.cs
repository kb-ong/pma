using System;
using System.Linq;
using EasyNetQ;
using NLog;
using System.Xml;
using Newtonsoft.Json;
using System.Xml.Serialization;
using System.IO;
using System.Xml.Schema;

namespace Micro.Service.Message
{
	public class BusConfigurator
	{
		private static EasyNetauditlog logger = new EasyNetauditlog();
		private static System.Collections.Generic.Dictionary<string, IBus> bus = new System.Collections.Generic.Dictionary<string, IBus>();

		public static IBus RabbitMQBus(string rabbitMQConnId)
		{

			if (bus.ContainsKey(rabbitMQConnId))
			{
				return bus[rabbitMQConnId];
			}
			else
			{
				var conns = GetConfiguration();
				var conn = conns.RabbitMQConn.FirstOrDefault(x => x.id.Equals(rabbitMQConnId, StringComparison.InvariantCultureIgnoreCase));
				if (conn == null)
				{
					throw new ArgumentNullException(nameof(conn));
				}

				/*
                IBus tempBus = RabbitHutch.CreateBus($"host={conn.host};publisherConfirms=true;username={conn.username};password={conn.password}",
                    x => x.Register<IClusterHostSelectionStrategy<ConnectionFactoryInfo>,
                    RandomClusterHostSelectionStrategy<ConnectionFactoryInfo>>().Register<IEasyNetQLogger>(_ => logger));
                */

				IBus tempBus = RabbitHutch.CreateBus($"{conn.connstring}",
				   x => x.Register<IClusterHostSelectionStrategy<ConnectionFactoryInfo>,
				   RandomClusterHostSelectionStrategy<ConnectionFactoryInfo>>().Register<IEasyNetQLogger>(_ => logger));

				bus[rabbitMQConnId] = tempBus;

				return tempBus;
			}
		}

		private static RabbitMQConns GetConfiguration()
		{
            var obj = new RabbitMQConns();
            Type type = typeof(RabbitMQConns);
            string path = new Uri(type.Assembly.CodeBase).LocalPath;
            string configFilePath = string.Format(@"{0}\{1}.config", Path.GetDirectoryName(path), type.Name);
            XmlSerializer serializer = new XmlSerializer(type);

            string resourcePath = string.Format("{0}.{1}.xsd", type.Namespace, type.Name);
            string xsdFileContent = GetResourceContent(type, resourcePath);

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
                    obj = (RabbitMQConns)Convert.ChangeType(serializer.Deserialize(reader), typeof(RabbitMQConns));
                }
            }

            return obj;
        }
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

	internal class EasyNetauditlog : IEasyNetQLogger
	{
		private static Logger _logger = LogManager.GetCurrentClassLogger();
		public void DebugWrite(string format, params object[] args)
		{
			_logger.Debug("DEBUG: Format: {0} Args: {1}", format, args);
		}

		public void ErrorWrite(Exception exception)
		{
			_logger.Error(exception);
		}

		public void ErrorWrite(string format, params object[] args)
		{
			_logger.Error("Error: Format: {0} Args: {1}", format, args);
		}

		public void InfoWrite(string format, params object[] args)
		{
			_logger.Info("Info: Format: {0} Args: {1}", format, args);
		}
	}
}
