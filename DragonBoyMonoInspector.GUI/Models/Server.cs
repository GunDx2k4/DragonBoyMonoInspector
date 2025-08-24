using MonoInspector.GUI.Helpers;
using System.Collections.Generic;

namespace MonoInspector.GUI.Models
{
    public class Server
    {
        public int Id
        {
            get => id;
        }

        public short Port
        {
            get => port;
        }

        public string Name
        {
            get => name;
        }

        public string Address
        {
            get => address;
        }

        public sbyte Language
        {
            get => language;
        }

        private int id;

        private short port;

        private string name;

        private string address;

        private sbyte language;

        private static string serversString =
            "Vũ trụ 1:dragon1.teamobi.com:14445:0:0:0," +
            "Vũ trụ 2:dragon2.teamobi.com:14445:0:0:0," +
            "Vũ trụ 3:dragon3.teamobi.com:14445:0:0:0," +
            "Vũ trụ 4:dragon4.teamobi.com:14445:0:0:0," +
            "Vũ trụ 5:dragon5.teamobi.com:14445:0:0:0," +
            "Vũ trụ 6:dragon6.teamobi.com:14445:0:0:0," +
            "Vũ trụ 7:dragon7.teamobi.com:14445:0:0:0," +
            "Vũ trụ 8:dragon10.teamobi.com:14446:0:0:0," +
            "Vũ trụ 9:dragon10.teamobi.com:14447:0:0:0," +
            "Vũ trụ 10:dragon10.teamobi.com:14445:0:0:0," +
            "Vũ trụ 11:dragon11.teamobi.com:14445:0:0:0," +
            "Vũ trụ 12:dragon12.teamobi.com:14445:0:0:0," +
            "Võ đài liên vũ trụ:dragonwar.teamobi.com:20000:0:0:0," +
            "Universe 1:dragon.indonaga.com:14445:1:0:0," +
            "Naga:dragon.indonaga.com:14446:2:0:0," +
            "Super 1:dragon11.teamobi.com:14446:0:1:0," +
            "Super 2:dragonsuper.teamobi.com:17001:0:1:1," +
            "Vũ trụ 13:dragon13.teamobi.com:14446:0:0:0," +
            "VIP 2:dragon11.teamobi.com:18001:0:0:1," +
            "Vũ trụ 14:dragon14.teamobi.com:18001:0:0:1," +
            "0,0";

        public Server(int id, short port, string name, string address, sbyte language)
        {
            this.id = id;
            this.port = port;
            this.name = name;
            this.address = address;
            this.language = language;
        }

        public override string ToString()
        {
            return name;
        }

        public static List<Server> LoadServers()
        {
            var serverList = new List<Server>();
            List<Server> servers = new List<Server>();
            string[] array = StringHelper.Split(serversString.Trim(), ",", 0);
            for (int i = 0; i < array.Length - 2; i++)
            {
                string[] array2 = StringHelper.Split(array[i].Trim(), ":", 0);
                Server server = new Server(i, short.Parse(array2[2]), array2[0], array2[1], sbyte.Parse(array2[3].Trim()));
                serverList.Add(server);
            }
            return serverList;
        }

        public static void SaveServerSelected(int index)
        {
            FileHelper.SaveFile("svselect", new byte[]
            {
                (byte)index
            });
        }
    }
}
