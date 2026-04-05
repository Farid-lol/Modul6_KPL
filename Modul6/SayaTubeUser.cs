using System;
using System.Collections.Generic;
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
            uploadedVideos.Add(video);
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
            }
        }

       
    }
}
