using System.IO;

string diaryPath = "diary.txt";
string choice;

do {
    Console.WriteLine("1 - Добавить запись");
    Console.WriteLine("2 - Показать все записи");
    Console.WriteLine("3 - Очистить дневник");
    Console.WriteLine("0 - Выход");
    choice = Console.ReadLine()!;

    try {
        if (choice == "1") {
            Console.Write("Текст записи: ");
            string text = Console.ReadLine()!;

            using (StreamWriter writer = new StreamWriter(diaryPath, true)) {
                writer.WriteLine($"[{DateTime.Now:dd.MM.yyyy HH:mm}] {text}");
            }
        } else if (choice == "2") {
            if (File.Exists(diaryPath)) {
                int number = 1;

                foreach (string line in File.ReadAllLines(diaryPath)) {
                    Console.WriteLine($"{number}. {line}");
                    number++;
                }
            } else {
                Console.WriteLine("Дневник пуст");
            }
        } else if (choice == "3") {
            if (File.Exists(diaryPath)) {
                File.Delete(diaryPath);
            }
            Console.WriteLine("Дневник очищен");
        }
    } catch (IOException ex) {
        Console.WriteLine($"Ошибка файла: {ex.Message}");
    }
} while (choice != "0");