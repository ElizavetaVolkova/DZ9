using TumakovDZ.interfaces;
using TumakovDZ.classes;
namespace TumakovDZ
{
    class Program
    {
        public static void Main(string[] args)
        {
            //Упражнение 10.1
            Console.WriteLine("Упражнение 10.1 (Создание интерфейса, реализующегося в двух классах: ACipher и BCipher,\nвыполняющих шифрование и дешифрование строки");
            ICipher aCipher = new ACipher();
            ICipher bCipher = new BCipher();
            var text = "ПрогрАммироВАние";
            // ACipher
            var encodedA = aCipher.Encode(text);
            var decodedA = aCipher.Decode(encodedA);
            Console.WriteLine("ACipher:");
            Console.WriteLine($"Шифровка: {encodedA}");
            Console.WriteLine($"Дешифровка: {decodedA}");
            // BCipher
            var encodedB = bCipher.Encode(text);
            var decodedB = bCipher.Decode(encodedB);
            Console.WriteLine("\nBCipher:");
            Console.WriteLine($"Шифровка: {encodedB}");
            Console.WriteLine($"Дешифровка: {decodedB}");

        }
    }
}
