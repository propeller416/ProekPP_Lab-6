using System;
namespace LR_6_PR
{
    // ==================== ЗАДАЧА 1: КЛАСС "КНИГА" ====================
    public class Book
    {
        public string title = "Неизвестно";
        public string author;
        public int year;
        public void DisplayInfo()
        {
            Console.WriteLine($"Название: {title}, Автор: {author}, Год: {year}");
        }
    }
}