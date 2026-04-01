using System;
namespace LR_6_PR
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==================== ЗАДАЧА 1: КЛАСС 'КНИГА' ====================\n");
            TestBook();
            Console.WriteLine("\n\n==================== ЗАДАЧА 2: КЛАСС 'СЧЕТ В БАНКЕ' ====================\n");
            TestBankAccount();
            Console.WriteLine("\n\n==================== ЗАДАЧА 3: СТРУКТУРА 'ТОЧКА' ====================\n");
            TestPoint();
            Console.WriteLine("\n\nПрограмма завершена. Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        // ============= ТЕСТИРОВАНИЕ ЗАДАЧИ 1: КНИГА ====================
        static void TestBook()
        {
            Book myBook = new Book();
            myBook.title = "Мастер и Маргарита";
            myBook.author = "Михаил Булгаков";
            myBook.year = 1967;
            Console.WriteLine("Информация о книге (через метод DisplayInfo):");
            myBook.DisplayInfo();
            Console.WriteLine("\nЗначения полей по отдельности:");
            Console.WriteLine($"Название: {myBook.title}");
            Console.WriteLine($"Автор: {myBook.author}");
            Console.WriteLine($"Год издания: {myBook.year}");
        }
        // ============= ТЕСТИРОВАНИЕ ЗАДАЧИ 2: СЧЕТ В БАНКЕ ====================
        static void TestBankAccount()
        {
            BankAccount account = new BankAccount();
            account.accountNumber = "1234567890";
            Console.WriteLine($"Номер счета: {account.accountNumber}");
            Console.WriteLine($"Начальный баланс: {account.balance}\n");
            Console.WriteLine("Операция: Deposit(500)");
            account.Deposit(500);
            Console.WriteLine("\nОперация: Withdraw(200)");
            account.Withdraw(200);
            Console.WriteLine("\nОперация: Withdraw(400)");
            account.Withdraw(400);
            Console.WriteLine($"\nИтоговый баланс: {account.balance}");
        }
        // ============= ТЕСТИРОВАНИЕ ЗАДАЧИ 3: СТРУКТУРА "ТОЧКА" ====================
        static void TestPoint()
        {
            Point p1 = new Point();
            p1.X = 10;
            p1.Y = 20;
            Console.WriteLine("Способ 1: Point p1 = new Point();");
            Console.Write("Координаты p1: ");
            p1.PrintCoordinates();
            Point p2;
            p2.X = 5;
            p2.Y = 7;
            Console.WriteLine("\nСпособ 2: Point p2; (без new)");
            Console.Write("Координаты p2: ");
            p2.PrintCoordinates();
            Console.WriteLine("\n--- Перемещение точки p1 ---");
            Console.WriteLine("Вызов метода Move(5, -3)");
            p1.Move(5, -3);
            Console.Write("Новые координаты p1: ");
            p1.PrintCoordinates();
            Console.WriteLine("\n--- Демонстрация значимого типа ---");
            Point p3 = p1; 
            Console.Write("p3 (копия p1): ");
            p3.PrintCoordinates();
            p3.Move(10, 10);
            Console.WriteLine("После Move(10, 10) для p3:");
            Console.Write("p1: ");
            p1.PrintCoordinates();
            Console.Write("p3: ");
            p3.PrintCoordinates();
            Console.WriteLine("(p1 не изменилась, т.к. структура - значимый тип)");
        }
    }
}