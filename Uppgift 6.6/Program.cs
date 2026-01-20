using System;

namespace Uppgift6_6
{
    class Program
    {
        static void Main()
        {
            SkrivVartannatStort("Detta är ett exempel. Texten ändras när den skrivs ut.");
        }

        static void SkrivVartannatStort(string text)
        {
            string[] ord = text.Split(' ');
            bool stort = true;
            foreach (string o in ord)
            {
                Console.Write(stort ? o.ToUpper() : o.ToLower());
                Console.Write(" ");
                stort = !stort;
            }
            Console.WriteLine();
        }
    }
}


