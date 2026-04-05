using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace RexHubApp
{
    public static class YamlAPI
    {
        private static readonly IDeserializer _deserializer = 
            new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .Build();

        /// <summary>
        /// Loads YAML file and parses content into sttrongly-typed ProjectRoot object.  
        /// </summary>
        /// <param name="filePath">Path to YAML file.</param>
        /// <returns>ProjectRoot object containing project data.</returns>

        public static ProjectRoot LoadProject(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"YAML file not found at path: {filePath}");

                string yamlText = File.ReadAllText(filePath);

                return _deserializer.Deserialize<ProjectRoot>(yamlText);
            }
            return null;
        }
    }
}
