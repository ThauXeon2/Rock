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

        }
    }
}
