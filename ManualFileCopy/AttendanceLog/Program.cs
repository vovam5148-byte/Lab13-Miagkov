using System.IO;

string path = "attendance.csv";
string choice;

do {
    Console.Write("1 - отметить, 2 - статистика, 0 - выход: ");
    choice = Console.ReadLine()!;

    if (choice == "1") {
        Console.Write("ФИО: ");
        string name = Console.ReadLine()!;
        Console.Write("Присутствовал (Да/Нет): ");
        string status = Console.ReadLine()!.ToLower() == "да" ? "Да" : "Нет";
        File.AppendAllText(path, $"{name},{DateTime.Now.ToString("dd.MM.yyyy")},{status}\n");
    } else if (choice == "2") {
        Console.Write("ФИО: ");
        string name = Console.ReadLine()!;

        try {
            int present = 0;
            int absent = 0;

            foreach (string line in File.ReadAllLines(path)) {
                string[] parts = line.Split(',');

                if (parts[0] == name) {
                    if (parts[2] == "Да") {
                        present++;
                    } else {
                        absent++;
                    }
                }
            }

            Console.WriteLine($"Присутствовал: {present}, отсутствовал: {absent}");
        } catch (FileNotFoundException) {
            Console.WriteLine("Записей ещё нет");
        }
    }
} while (choice != "0");