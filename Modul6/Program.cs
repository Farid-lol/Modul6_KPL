using Modul6;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPModul6
{
    internal class Program
    {
        static void Main(string[] args)
        {

            SayaTubeVideo video1 = new SayaTubeVideo("Review film Inerstellar oleh farid");
            video1.IncreasePlayCount(10000000);
            video1.PrintVideoDetails();
            Console.WriteLine();
            SayaTubeVideo video2 = new SayaTubeVideo("Review film JOJO oleh farid");
            video2.IncreasePlayCount(20000000);
            video2.PrintVideoDetails();
            Console.WriteLine();
            SayaTubeVideo video3 = new SayaTubeVideo("Review film One Piece oleh farid");
            video3.IncreasePlayCount(30000000);
            video3.PrintVideoDetails();
            Console.WriteLine();
            SayaTubeVideo video4 = new SayaTubeVideo("Review film i want to scream but i have no mouth oleh farid");
            video4.IncreasePlayCount(40000000);
            video4.PrintVideoDetails();
            Console.WriteLine();
            SayaTubeVideo video5 = new SayaTubeVideo("Review film iron lung oleh farid");
            video5.IncreasePlayCount(50000000);
            video5.PrintVideoDetails();
            Console.WriteLine();
            SayaTubeVideo video6 = new SayaTubeVideo("Review film miku taht can't sing oleh farid");
            video6.IncreasePlayCount(60000000);
            video6.PrintVideoDetails();
            Console.WriteLine();
            SayaTubeVideo video7 = new SayaTubeVideo("Review film TADC oleh farid");
            video7.IncreasePlayCount(70000000);
            video7.PrintVideoDetails();
            Console.WriteLine();
            SayaTubeVideo video8 = new SayaTubeVideo("Review film kimi no nawa oleh farid");
            video8.IncreasePlayCount(8000000);
            video8.PrintVideoDetails();
            Console.WriteLine();
            SayaTubeVideo video9 = new SayaTubeVideo("Review film idk man oleh farid");
            video9.IncreasePlayCount(9000000);
            video9.PrintVideoDetails();
            Console.WriteLine();
            SayaTubeVideo video10 = new SayaTubeVideo("Review film Plastic memories oleh farid");
            video10.IncreasePlayCount(1000000000);
            video10.PrintVideoDetails();
            Console.WriteLine();

            SayaTubeUser user1 = new SayaTubeUser("farrid542");
            user1.AddVideo(video1);
            user1.AddVideo(video2);
            user1.AddVideo(video3);
            user1.AddVideo(video4);
            user1.AddVideo(video5);
            user1.AddVideo(video6);
            user1.AddVideo(video7);
            user1.AddVideo(video8);
            user1.AddVideo(video9);
            user1.AddVideo(video10);

            user1.PrintAllVideoPlayCount();
            Console.WriteLine();
            user1.GetTotalVideoPlayCount();
            
            

        }
    }
}