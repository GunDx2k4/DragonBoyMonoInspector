namespace MonoInspector.GUI.Helpers
{
    public static class StringHelper
    {
        public static string[] Split(string original, string separator, int count)
        {
            int num = original.IndexOf(separator);
            string[] array;
            if (num >= 0)
            {
                array = Split(original.Substring(num + separator.Length), separator, count + 1);
            }
            else
            {
                array = new string[count + 1];
                num = original.Length;
            }
            array[count] = original.Substring(0, num);
            return array;
        }
    }
}
