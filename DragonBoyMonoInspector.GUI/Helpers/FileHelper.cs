using System.IO;

namespace MonoInspector.GUI.Helpers
{
    public class FileHelper
    {
        private static string companyName = "Team";
        private static string productName = "Dragonboy246";
        public static string DOCUMENTS_PATH = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "AppData", "LocalLow",
            companyName, productName
        );

        public static void SaveFile(string fileName, byte[] data)
        {
            try
            {
                string text = DOCUMENTS_PATH + "/" + fileName;
                FileStream fileStream = new FileStream(text, FileMode.Create);
                fileStream.Write(data, 0, data.Length);
                fileStream.Flush();
                fileStream.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving file: {ex.Message}");
            }
        }
    }
}
