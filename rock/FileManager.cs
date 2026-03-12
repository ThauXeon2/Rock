using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rock
{
    public class FileManager
    {
        public static List<Rock> ReadFile(string filePath)
        {
            List<Rock> lines = new List<Rock>();
            foreach (var line in File.ReadLines(filePath, Encoding.UTF8).Skip(1))
            {
                try
                {
                    string[] part = line.Split(';');
                    lines.Add(new Rock(part));

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Hiba a fájl olvasása közben: {ex.Message}");
                }
            }
            return lines;
        }
    }
}
