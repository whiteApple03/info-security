namespace Crypto_lab2
{
    internal class Program
    {
        private static readonly Random random = new Random();

        static void Main(string[] args)
        {
            TestBabyStepGiantStep();
        }

        static void TestBabyStepGiantStep()
        {
            Console.WriteLine("\n=== Тестирование алгоритма 'Шаг младенца, шаг великана' ===");

            Console.WriteLine("Выберите режим:");
            Console.WriteLine("0 - Рандомные параметры");
            Console.WriteLine("1 - Ввод параметров с клавиатуры");
            Console.WriteLine("2 - Тестовый пример");

            char choice = Console.ReadKey().KeyChar;
            Console.WriteLine();

            long a, y, p;
            long xSecret = -1;

            if (choice == '0')
            {
                p = BaseCrypto.GetSimpleDigit(1000, 10000);
                a = (random.Next() % (p - 2)) + 2;
                xSecret = random.Next() % (p - 1);
                y = BaseCrypto.PowByModule(a, xSecret, p);

                Console.WriteLine("Сгенерированные параметры:");
                Console.WriteLine($"p = {p} (простое)");
                Console.WriteLine($"a = {a}");
                Console.WriteLine($"y = a^x mod p = {y}");
                Console.WriteLine($"Секретный x (который будем искать) = {xSecret}");
            }
            else if (choice == '1')
            {
                Console.Write("Введите основание a: ");
                a = long.Parse(Console.ReadLine());
                Console.Write("Введите результат y: ");
                y = long.Parse(Console.ReadLine());
                Console.Write("Введите модуль p (простое число): ");
                p = long.Parse(Console.ReadLine());
            }
            else if (choice == '2')
            {
                a = 2;
                y = 3;
                p = 11;
                xSecret = 8;

                Console.WriteLine("Тестовый пример: найти x такое, что 2^x ≡ 3 mod 11");
                Console.WriteLine("Ожидаемый ответ: x = 8 (2^8 = 256 ≡ 3 mod 11)");
            }
            else
            {
                Console.WriteLine("Неверный выбор");
                return;
            }

            Console.WriteLine("\nЗапуск алгоритма поиска x");
            long xFound = BaseCrypto.BabyStepGiantStep(a, y, p);

            if (xFound != -1)
            {
                Console.WriteLine($"Найденное решение: x = {xFound}");

                long verification = BaseCrypto.PowByModule(a, xFound, p);
                Console.WriteLine($"Проверка: {a}^{xFound} mod {p} = {verification}");

                if (verification == y)
                {
                    Console.WriteLine("Решение верное");
                }
                else
                {
                    Console.WriteLine("Решение неверное");
                }
            }
            else
            {
                Console.WriteLine("Решение не найдено");
            }
        }
    }
}
