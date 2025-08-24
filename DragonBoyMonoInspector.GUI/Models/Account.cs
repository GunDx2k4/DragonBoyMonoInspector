namespace MonoInspector.GUI.Models
{
    public class Account
    {
        public string Username
        {
            get => username;
            set => username = value;
        }

        public string Password
        {
            get => password;
            set => password = value;
        }

        public Player MyChar
        {
            get => player;
            set => player = value;
        }

        private string username;

        private string password;

        private Player player;

        public Account()
        {
            username = string.Empty;
            password = string.Empty;
            player = new Player();
        }

        public Account(string username, string password)
        {
            this.username = username;
            this.password = password;
            player = new Player();
        }

        public override string ToString()
        {
            return $"{Username}";
        }
    }
}
