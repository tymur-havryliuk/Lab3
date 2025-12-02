using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;

namespace Lab3.Services
{
    public static class FileService
    {
        public static async Task SaveAsync(string path, List<Dictionary<string, string>> items)
        {
            var options = new JsonSerializerOptions 
            { 
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic) 
            };

            using (FileStream createStream = File.Create(path))
            {
                await JsonSerializer.SerializeAsync(createStream, items, options);
            }
        }

        public static async Task<List<Dictionary<string, string>>> LoadAsync(string path)
        {
            if (!File.Exists(path)) return new List<Dictionary<string, string>>();

            try
            {
                using (FileStream openStream = File.OpenRead(path))
                {
                    // Читаємо як список об'єктів (словників object)
                    var rawList = await JsonSerializer.DeserializeAsync<List<Dictionary<string, object>>>(openStream);
                    
                    if (rawList == null) return new List<Dictionary<string, string>>();

                    // Конвертуємо значення в string, щоб не мати проблем з JsonElement
                    var result = new List<Dictionary<string, string>>();
                    foreach (var item in rawList)
                    {
                        var dict = item.ToDictionary(
                            k => k.Key, 
                            v => v.Value?.ToString() ?? ""
                        );
                        result.Add(dict);
                    }
                    return result;
                }
            }
            catch (Exception)
            {
                return new List<Dictionary<string, string>>();
            }
        }
    }
}