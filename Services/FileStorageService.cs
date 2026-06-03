using CollectionApp.Models;
using System.Text;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace CollectionApp.Services
{
    public static class FileStorageService
    {
        public static string BasePath => FileSystem.AppDataDirectory;

        public static string SafeFileName(string name)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');

            return name;
        }

        public static string GetPath(string name)
            => Path.Combine(BasePath, SafeFileName(name) + ".txt");

        // ZAPIS
        public static void SaveCollection(Collection c)
        {
            var sb = new StringBuilder();

            foreach (var i in c.Items)
            {
                sb.AppendLine($"{i.Name}|{i.Price}|{i.Status}|{i.Rating}|{i.Comment}|{i.ImagePath}");
            }

            File.WriteAllText(GetPath(c.Name), sb.ToString());
        }

        // ODCZYT
        public static Collection LoadCollection(string name)
        {
            var c = new Collection { Name = name };
            var path = GetPath(name);

            if (!File.Exists(path))
                return c;

            foreach (var line in File.ReadAllLines(path))
            {
                var p = line.Split('|');
                if (p.Length < 6) continue;

                c.Items.Add(new Item
                {
                    Name = p[0],
                    Price = double.TryParse(p[1], out var price) ? price : 0,
                    Status = p[2],
                    Rating = int.TryParse(p[3], out var rating) ? rating : 0,
                    Comment = p[4],
                    ImagePath = File.Exists(p[5]) ? p[5] : ""
                });
            }

            c.Items = c.Items.OrderBy(i => i.IsSold).ToList();
            return c;
        }

        // LISTA KOLEKCJI (STRINGI!)
        public static List<string> LoadAllCollections()
        {
            if (!Directory.Exists(BasePath))
                return new List<string>();

            return Directory.GetFiles(BasePath, "*.txt")
                .Select(Path.GetFileNameWithoutExtension)
                .ToList();
        }
    }
}