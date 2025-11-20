using System.Text;
using TumakovDZ.interfaces;

namespace TumakovDZ.classes
{
    internal class BCipher : ICipher
    {
        private string RussianAlphabetUpper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
        private string RussianAlphabetLower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        private string ReverseText(string text)
        {
            StringBuilder result = new StringBuilder();
            foreach (char c in text)
            {
                if (RussianAlphabetUpper.Contains(c))
                {
                    int CharIndex = RussianAlphabetUpper.Length - 1 - RussianAlphabetUpper.IndexOf(c);
                    result.Append(RussianAlphabetUpper[CharIndex]);
                }
                else if (RussianAlphabetLower.Contains(c))
                {
                    int CharIndex = RussianAlphabetLower.Length - 1 - RussianAlphabetLower.IndexOf(c);
                    result.Append(RussianAlphabetLower[CharIndex]);
                }
                else
                {
                    result.Append(c);
                }
            }
            return result.ToString();
        }
        public string Encode(string text)
        {
            return ReverseText(text);
        }
        public string Decode(string text)
        {
            return ReverseText(text);
        }
    }
}
