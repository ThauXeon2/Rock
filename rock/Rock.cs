using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rock
{
    public class Rock(string[] data)
    {
        public double Weight { get; set; } = double.Parse(data[0]);
        public double Diameter { get; set; } = double.Parse(data[1]);
        public string Color { get; set; } = data[2];
        public override string ToString()
        {
            return $"\nSúlya: {Weight}kg,\nÁtmérője: {Diameter}cm,\nSzíne: {Color}";
        }
        public void Cut(double weight)
        {
            Weight =Weight - weight;
            Console.WriteLine($"\nAz új súlya a kőnek: {Weight}");
        }
    }
}
