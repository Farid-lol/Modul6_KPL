using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modul6
{
   
    
    internal class SayaTubeUser
    {

        int id;
        List<SayaTubeVideo> uploadedVideos = new List<SayaTubeVideo>();
        string username;
        public SayaTubeUser(string username)
        {
            this.username = username;
            Debug.Assert(this.username.Length <= 100, "max panjang title 100 character");
            Debug.Assert(this.username != null, "title tidak boleh null");
            this.id = new Random().Next(10000, 99999);
        }

        public int GetTotalVideoPlayCount()
        {
            int totalPlayCount = 0;
            foreach (var video in uploadedVideos)
            {
                totalPlayCount += video.GetPlayCount();
            }
            return totalPlayCount;
        }

        public void AddVideo(SayaTubeVideo video)
        {
            try {
                uploadedVideos.Add(video);
                Debug.Assert(video != null, "video tidak boleh null");
            }
            catch (OverflowException e)
            {
                Console.WriteLine("Error: Input play count melebihi batas maksimal integer!");

            }
            
        }


        public void PrintAllVideoPlayCount()
        {
            Console.WriteLine("User: " + this.username);
            Console.WriteLine("Videos:");
            int i = 1;
            foreach (var video in uploadedVideos)
            {

                Console.Write(i);
                video.PrintVideoDetails();
                i++;
                if (i > 8)
                {
                    break;
                }
            }
        }

       
    }
}
