using System.IO;

File.WriteAllText("source.txt", "Первая строка\nВторая строка\nТретья строка");
CopyFileManually("source.txt", "copy.txt");

Console.WriteLine("Исходный файл:");
Console.WriteLine(File.ReadAllText("source.txt"));
Console.WriteLine("Копия:");
Console.WriteLine(File.ReadAllText("copy.txt"));

void CopyFileManually(string sourcePath, string destinationPath) {
    using (StreamReader reader = new StreamReader(sourcePath))
    using (StreamWriter writer = new StreamWriter(destinationPath)) {
        string? line;

        while ((line = reader.ReadLine()) != null) {
            writer.WriteLine(line);
        }
    }
}