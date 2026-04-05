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
                Debug.Assert(this.title.Length <= 100, "max panjang title 100 character");
                Debug.Assert(this.title != null, "title tidak boleh null");
                this.playCount = 0;
                this.id = new Random().Next(10000, 99999);
            }

            public void IncreasePlayCount(int newView)
            {
              
                        this.playCount += newView;
                   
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
