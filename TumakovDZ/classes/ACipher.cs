using System.Text;
using TumakovDZ.interfaces;

namespace TumakovDZ.classes
{
    internal class ACipher : ICipher
    {
        private string RussianAlphabetUpper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ"; //задала строками,чтобы не обрабатывать Ё
        private string RussianAlphabetLower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        private string ShiftText(string text, int shift)
        {
            StringBuilder result = new StringBuilder();
            foreach (char c in text)
            {
                if (RussianAlphabetUpper.Contains(c))
                {
                    int CharIndex = (RussianAlphabetUpper.IndexOf(c) + shift + RussianAlphabetUpper.Length) % RussianAlphabetUpper.Length;
                    result.Append(RussianAlphabetUpper[CharIndex]);
                }
                else if (RussianAlphabetLower.Contains(c))
                {
                    int CharIndex = (RussianAlphabetLower.IndexOf(c) + shift + RussianAlphabetLower.Length) % RussianAlphabetLower.Length;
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
            return ShiftText(text, 1);
        }
        public string Decode(string text)
        {
            return ShiftText(text, -1);
        }
    }
}
