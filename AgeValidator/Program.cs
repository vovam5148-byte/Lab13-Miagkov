try {
    Console.Write("Введите возраст: ");
    int age = int.Parse(Console.ReadLine()!);
    CheckAge(age);
    Console.WriteLine("Возраст корректный");
} catch (FormatException) {
    Console.WriteLine("Ошибка: это не число");
} catch (ArgumentException ex) {
    Console.WriteLine($"Ошибка: {ex.Message}");
}

void CheckAge(int age) {
    if (age < 0 || age > 120) {
        throw new ArgumentException("Возраст должен быть от 0 до 120");
    }
}