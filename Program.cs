using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FileCreatorApp
{
    // --- 1. Інтерфейс Продукту ---
    // Оголошує операції, які мають виконувати всі конкретні файли.
    public interface IFile
    {
        string FileName { get; }
        void Create();
    }

    // --- 2. Конкретні Продукти ---
    // Реалізують інтерфейс IFile для кожного типу файлу.

    public class TxtFile : IFile
    {
        public string FileName { get; }
        public TxtFile(string fileName) { FileName = fileName; }

        public void Create()
        {
            // File.Create() створює файл і залишає потік відкритим.
            // .Close() закриває потік, що фактично зберігає порожній файл.
            File.Create(FileName).Close();
            Console.WriteLine($"✅ Створено TXT файл: {FileName}");
        }
    }

    public class RtfFile : IFile
    {
        public string FileName { get; }
        public RtfFile(string fileName) { FileName = fileName; }

        public void Create()
        {
            File.Create(FileName).Close();
            Console.WriteLine($"✅ Створено RTF файл: {FileName}");
        }
    }

    public class DocFile : IFile
    {
        public string FileName { get; }
        public DocFile(string fileName) { FileName = fileName; }

        public void Create()
        {
            File.Create(FileName).Close();
            Console.WriteLine($"✅ Створено DOC файл: {FileName}");
        }
    }

    public class JpegFile : IFile
    {
        public string FileName { get; }
        public JpegFile(string fileName) { FileName = fileName; }

        public void Create()
        {
            File.Create(FileName).Close();
            Console.WriteLine($"✅ Створено JPEG файл: {FileName}");
        }
    }

    // --- 3. Інтерфейс Творця (Фабрики) ---
    // Оголошує фабричний метод, який повертає об'єкт IFile.
    public interface IFileCreator
    {
        IFile CreateFile(string fileName);
    }

    // --- 4. Конкретні Творці (Фабрики) ---
    // Реалізують фабричний метод для створення конкретних продуктів.

    public class TxtFileCreator : IFileCreator
    {
        public IFile CreateFile(string fileName)
        {
            return new TxtFile(fileName);
        }
    }

    public class RtfFileCreator : IFileCreator
    {
        public IFile CreateFile(string fileName)
        {
            return new RtfFile(fileName);
        }
    }

    public class DocFileCreator : IFileCreator
    {
        public IFile CreateFile(string fileName)
        {
            return new DocFile(fileName);
        }
    }

    public class JpegFileCreator : IFileCreator
    {
        public IFile CreateFile(string fileName)
        {
            return new JpegFile(fileName);
        }
    }

    // --- 5. Клієнтський код (Головна програма) ---
    // Використовує фабрики для створення файлів.
    class Program
    {
        // Словник для зручного доступу до потрібної фабрики за розширенням
        private static readonly Dictionary<string, IFileCreator> _creators = new Dictionary<string, IFileCreator>(StringComparer.OrdinalIgnoreCase)
        {
            { ".txt", new TxtFileCreator() },
            { ".rtf", new RtfFileCreator() },
            { ".doc", new DocFileCreator() },
            { ".jpeg", new JpegFileCreator() }
        };

        static void Main(string[] args)
        {
            // Для коректного відображення українських літер у консолі
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("--- 🏭 Система створення файлів (Factory Method) ---");
            Console.WriteLine("Вводьте імена файлів з розширенням (.txt, .rtf, .doc, .jpeg).");
            Console.WriteLine("Введіть 'exit' для виходу.");

            while (true)
            {
                Console.Write("\nВведіть ім'я файлу (або 'exit'): ");
                string fileName = Console.ReadLine();

                if (string.Equals(fileName, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                if (string.IsNullOrWhiteSpace(fileName))
                {
                    Console.WriteLine("❌ Ім'я файлу не може бути порожнім.");
                    continue;
                }

                try
                {
                    // Визначаємо розширення файлу
                    string extension = Path.GetExtension(fileName);

                    if (string.IsNullOrEmpty(extension))
                    {
                         Console.WriteLine("❌ Помилка: Файл повинен мати розширення.");
                         continue;
                    }

                    // Знаходимо потрібну фабрику у словнику
                    if (_creators.TryGetValue(extension, out IFileCreator creator))
                    {
                        // Використовуємо фабричний метод для створення продукту
                        IFile file = creator.CreateFile(fileName);
                        
                        // Використовуємо продукт
                        file.Create();
                    }
                    else
                    {
                        Console.WriteLine($"❌ Помилка: Розширення '{extension}' не підтримується.");
                    }
                }
                catch (Exception ex)
                {
                    // Обробка можливих помилок (напр., некоректні символи в імені)
                    Console.WriteLine($"❌ Сталася системна помилка: {ex.Message}");
                }
            }
        }
    }
}