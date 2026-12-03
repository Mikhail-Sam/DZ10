using MyApp.BankAccount7._1;
using tumakov11.FactoryBankAccounts;

namespace MyApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Упражнение 11.1");

            var bankFactory = new FactoryBankAccount();

            try
            {
                //счет без начального баланса
                bankFactory.CreateAccount("ACC001", "Иван Иванов");
                Console.WriteLine($"Создан счёт ACC001 для Ивана Иванова");

                //баланс нового счета
                decimal balance = bankFactory.GetBalance("ACC001");
                Console.WriteLine($"Баланс счёта ACC001: {balance}");

                //счет с начальным балансом
                bankFactory.CreateAccount("ACC002", "Марина Петрова", 1000m);
                Console.WriteLine($"Создан счёт ACC002 с начальным балансом 1000 рублей");

                //баланс второго счета
                balance = bankFactory.GetBalance("ACC002");
                Console.WriteLine($"Баланс счёта ACC002: {balance}");

                //Закрытие счета
                bool isClosed = bankFactory.CloseAccount("ACC001");
                if (isClosed)
                    Console.WriteLine("Счёт ACC001 успешно закрыт");
                else
                    Console.WriteLine("Ошибка при закрытии счёта ACC001");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Возникла ошибка: {ex.Message}");
            }

/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            Console.WriteLine("Домашнее задание 11.1");
            MyBankAccount firstAccount = Creator.CreateAccount(1000, "Иван Иванов");
            firstAccount.ShowAccountDetails();

            //Пополнение 1 счёта
            firstAccount.Deposit(500);
            firstAccount.ShowAccountDetails();

            //Создаём 2 счёт
            MyBankAccount secondAccount = Creator.CreateAccount(2000, "Елена Петрова");
            secondAccount.ShowAccountDetails();

            //Осуществляем перевод между двумя счетами
            firstAccount.Transfer(secondAccount, 800);
            firstAccount.ShowAccountDetails();
            secondAccount.ShowAccountDetails();

            //Удаляем второй счёт
            bool removed = Creator.RemoveAccount(secondAccount.AccountNumber);
            if (removed)
            {
                Console.WriteLine("Второй счёт удалён");
            }
            else
            {
                Console.WriteLine("Ошибка удаления счёта");
            }
        }
    }
}