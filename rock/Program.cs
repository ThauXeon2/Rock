using System.Text;

namespace rock
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<Rock> rocks = FileManager.ReadFile("rock.csv");
            foreach (var rock in rocks)
            {
                Console.WriteLine(rock);
            }
            foreach (var rock in rocks)
            {
                rock.Cut(rock.Weight * 0.1);
            }

            Console.WriteLine($"\nÖsszesen {rocks.Count} kő van.");

            var heaviest = rocks.MaxBy(x => x.Weight);
            Console.WriteLine($"\nLegnehezebb kő: {heaviest}.");

            var lightest = rocks.MinBy(x => x.Weight);
            Console.WriteLine($"\nLegkönnyebb kő: {lightest}.");

            heaviest.Cut(heaviest.Weight * 0.5);
            Console.WriteLine($"\nA legnehezebb kő új súlya: {heaviest.Weight}kg.");

            var colors = rocks.Select(x => x.Color).Distinct();
            Console.WriteLine($"\nSzínek: ");
            foreach (var color in colors)
            {
                Console.WriteLine(color);
            }
        }
    }
}
