using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modul6
{

    internal class SayaTubeVideo
    {
        private int id;
        private string title;
        private int playCount;

        public SayaTubeVideo(string title)
        {
            this.title = title;
            Debug.Assert(this.title.Length <= 200, "max panjang title 100 character");
            Debug.Assert(this.title != null, "title tidak boleh null");
            this.playCount = 0;
            this.id = new Random().Next(10000, 99999);
        }

        public void IncreasePlayCount(int newView)
        {
            //try
            //{
            //    checked
            //    {
            //        if (newView > 250000000)
            //        {
            //            throw new ArgumentOutOfRangeException("newView", "Jumlah penambahan view tidak boleh lebih dari 10 juta");
            //        }
            //        else if (newView < 0)
            //        {
            //            throw new ArgumentOutOfRangeException("newView", "Jumlah penambahan view tidak boleh negatif");
            //        }
            //        else if (newView == 0)
            //        {
            //            throw new ArgumentOutOfRangeException("newView", "why even bother");
            //        }
                    this.playCount += newView;
            //    }

            //}
            //catch (OverflowException e)
            //{
            //    Console.WriteLine("Error: Input play count melebihi batas maksimal integer!");

            //}
        }

        public void PrintVideoDetails()
        {
            Console.WriteLine("ID: " + this.id);
            Console.WriteLine("Title: " + this.title);
            Console.WriteLine("Play Count: " + this.playCount);
        }

    

            public int GetPlayCount()
            {
                return this.playCount;
            }

        }
    
}
