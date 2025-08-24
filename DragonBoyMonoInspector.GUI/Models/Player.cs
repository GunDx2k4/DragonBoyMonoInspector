using MonoInspector.GUI.Attributes;

namespace MonoInspector.GUI.Models
{
    public class Player
    {
        [MetadataToken(0x04000B34)]
        public string Name
        {
            get => name;
            set => name = value;
        }

        public long Power
        {
            get => power;
            set => power = value;
        }

        public int X
        {
            get => x;
            set => x = value;
        }

        public int Y
        {
            get => y;
            set => y = value;
        }

        private string name;

        private int x;
        private int y;

        private long power;
        public Player()
        {
            name = string.Empty;
            x = 24;
            y = 24;
            power = 0;
        }
        public Player(string name, int x, int y, long power)
        {
            this.name = name;
            this.x = x;
            this.y = y;
            this.power = power;
        }

        public override string ToString()
        {
            return $"{Name} ({Power.ToString("N0", System.Globalization.CultureInfo.CurrentCulture)})";
        }
    }
}
