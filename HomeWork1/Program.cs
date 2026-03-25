namespace HomeWork1
{
    internal class Program
    {
        // Точка входа в программу
        static void Main(string[] args)
        {
            // Вызов функции для проверки
            bool result = CanConstruct("aa", "aab");
            Console.WriteLine($"Результат: {result}");
        }
        // Метод вынесен на уровень класса
        public static bool CanConstruct(string ransomNote,
            string magazine)
        {
            char[] rArr = ransomNote.ToCharArray();
            char[] mArr = magazine.ToCharArray();
            Array.Sort(rArr);
            Array.Sort(mArr);
            int p1 = 0;
            int p2 = 0;
            while (p1 < rArr.Length && p2 < mArr.Length)
            {
                if (rArr[p1] == mArr[p2])
                {
                    p1++;
                    p2++;
                }
                else if (rArr[p1] > mArr[p2])
                {
                    p2++;
                }
                else
                {
                    return false;
                }
            }
            return p1 == rArr.Length;
        }
    }   
}   
