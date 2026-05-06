using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Snake_Markov
{
    internal class Program
    {
        public static List<Leaders> Leaders = new List<Leaders>();
        public static List<ViewModelUserSetting> remoteIPAddress = new List<ViewModelUserSetting>();
        public static List<ViewModelGames> viewModelGames = new List<ViewModelGames>();
        private static int localport = 5001;
        public static int MaxSpeed = 15;
        static void Main(string[] args)
        {
        }
    }
}
