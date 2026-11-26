using DZ9;
using System;
namespace DZ
{
    class Program
    {
        public static void Main()
        {
            Console.WriteLine("Упражнение 10.1");
            Console.Write("Введите строку для шифрования (только латиница): ");
            string originalText = Console.ReadLine();

            if (originalText == null)
            {
                originalText = "";
            }

            ICipher shiftCipher = new ACipher();
            ICipher mirrorCipher = new BCipher();

            string shiftEncoded = shiftCipher.Encode(originalText);
            Console.WriteLine("ACipher encode: " + shiftEncoded);
            Console.WriteLine("ACipher decode: " + shiftCipher.Decode(shiftEncoded));

            string mirrorEncoded = mirrorCipher.Encode(originalText);
            Console.WriteLine("BCipher encode: " + mirrorEncoded);
            Console.WriteLine("BCipher decode: " + mirrorCipher.Decode(mirrorEncoded));

            //Домашнее задание 10.1
            Figure[] figures = new Figure[3];
            figures[0] = new Point(1, 2, "red", true);
            figures[1] = new Circle(0, 0, 5, "green", true);
            figures[2] = new Rectangle(3, 4, 10, 5, "blue", true);

            for (int i = 0; i < figures.Length; i++)
            {
                figures[i].Show();
                Console.WriteLine(new string('-', 40));
            }

            Console.WriteLine();
            Console.WriteLine("Демонстрация операций");
            Circle c = new Circle(0, 0, 2, "green", true);
            c.MoveHorizontal(3);
            c.MoveVertical(-1);
            c.SetColor("yellow");
            c.SetVisible(false);
            c.Show();

            Rectangle r = new Rectangle(0, 0, 4, 6, "black", true);
            r.Move(10, 10);
            r.Show();

            //Проект
            BigRace show = new BigRace();

            show.AddTeam(new Team("Россия", 15));
            show.AddTeam(new Team("Франция", 15));
            show.AddTeam(new Team("Китай", 15));
            show.AddTeam(new Team("Казахстан", 15));

            show.AddGame(new Beach());
            show.AddGame(new Mousetrap());
            show.AddGame(new Sea());
            show.AddGame(new Fishing());
            show.AddGame(new Postmen());
            show.AddGame(new Slide());

            show.AddGame(new Labyrinth());

            show.Start();
        }
    }
}
