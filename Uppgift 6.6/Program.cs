using System;

namespace Uppgift_6._6
{
    class Program
    {
        static void Main()
        {
            SkrivVartannatStort("Detta är ett testmeddelande");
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
        }
    }
}

