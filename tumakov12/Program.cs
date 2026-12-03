using tumakov12.LibraryBook;
using tumakov12.Number;
using tumakov12.Rational;
using tumakov12.BankAccount;

namespace MyApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Упражнение 12.1 ");
            MyBankAccount account1 = new MyBankAccount(1000m, "Игорь Петров");
            MyBankAccount account2 = new MyBankAccount(1000m, "Игорь Петров");
            MyBankAccount account3 = new MyBankAccount(500m, "Сергей Сидоров");

            Console.WriteLine("account1: " + account1.ToString());
            Console.WriteLine("account2: " + account2.ToString());
            Console.WriteLine("account3: " + account3.ToString());

            //Используем новые возможности сравнения
            Console.WriteLine("Сравниваем объекты:");
            Console.WriteLine("account1 == account2: " + (account1 == account2));
            Console.WriteLine("account1 != account3: " + (account1 != account3));
            Console.WriteLine("account1.Equals(account2): " + account1.Equals(account2));

            Console.WriteLine(string.Empty);
            Console.WriteLine("Упражнение 12.2 ");
            Rational frac1 = new Rational(1, 2);
            Rational frac2 = new Rational(3, 4);
            Rational frac3 = new Rational(-1, 2);

            Console.WriteLine($"frac1: {frac1}");
            Console.WriteLine($"frac2: {frac2}");
            Console.WriteLine($"frac3: {frac3}");

            Console.WriteLine($"Сложение: {frac1} + {frac2} = {(frac1 + frac2)}");
            Console.WriteLine($"Вычитание: {frac1} - {frac2} = {(frac1 - frac2)}");
            Console.WriteLine($"Умножение: {frac1} * {frac2} = {(frac1 * frac2)}");
            Console.WriteLine($"Деление: {frac1} / {frac2} = {(frac1 / frac2)}");
            Console.WriteLine($"Остаток: {frac1} % {frac2} = {(frac1 % frac2)}");

            int integerPart = (int)frac1;
            double realPart = (double)frac1;
            Console.WriteLine($"Преобразование в целые числа:Frac1 ({frac1}) → Целое число: {integerPart}Frac1 ({frac1}) → Вещественное число: {realPart}");

            Console.WriteLine($"Фракция после инкремента: {++frac1}");
            Console.WriteLine($"Фракция после декремента: {--frac1}");

            Console.WriteLine($"Сравнения:frac1 == frac2: {frac1 == frac2}");
            Console.WriteLine($"frac1 != frac2: {frac1 != frac2}");
            Console.WriteLine($"frac1 > frac2: {frac1 > frac2}");
            Console.WriteLine($"frac1 < frac2: {frac1 < frac2}");
            Console.WriteLine($"frac1 >= frac2: {frac1 >= frac2}");
            Console.WriteLine($"frac1 <= frac2: {frac1 <= frac2}");

            Console.WriteLine(string.Empty);
            Console.WriteLine("Домашнее задание 12.1");

            ComplexNumber num1 = new ComplexNumber(3, 4);
            ComplexNumber num2 = new ComplexNumber(-1, 2);

            Console.WriteLine("Сумма:");
            ComplexNumber sum = num1 + num2;
            Console.WriteLine(sum.ToString());

            Console.WriteLine("Разность:");
            ComplexNumber diff = num1 - num2;
            Console.WriteLine(diff.ToString());

            Console.WriteLine("Произведение:");
            ComplexNumber product = num1 * num2;
            Console.WriteLine(product.ToString());

            ComplexNumber equalNum = new ComplexNumber(3, 4);
            Console.WriteLine($"num1 равно equalNum: {num1.Equals(equalNum)}");

            Console.WriteLine(string.Empty);
            Console.WriteLine("Домашнее задание 12.1");

            var library = new Library(new List<Book>
            {
            new Book("Война и мир", "Лев Толстой", "Альфа"),
            new Book("Преступление и наказание", "Федор Достоевский", "Омега"),
            new Book("Отцы и дети", "Иван Тургенев", "Зета")
            });

            Console.WriteLine("Исходный порядок книг:");
            foreach (var book in library.GetAllBooks())
            {
                Console.WriteLine(book);
            }
        }
    }
}