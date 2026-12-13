string choice;

do {
    Console.Write("1 - вычислить, 0 - выход: ");
    choice = Console.ReadLine()!;

    if (choice == "1") {
        try {
            Console.Write("Первое число: ");
            int a = int.Parse(Console.ReadLine()!);
            Console.Write("Второе число: ");
            int b = int.Parse(Console.ReadLine()!);
            Console.Write("Операция (+ - * /): ");
            string operation = Console.ReadLine()!;
            int result;

            switch (operation) {
                case "+": result = a + b; break;
                case "-": result = a - b; break;
                case "*": result = a * b; break;
                case "/": result = a / b; break;
                default: throw new UnknownOperationException($"Неизвестная операция: {operation}");
            }

            Console.WriteLine($"Результат: {result}");
        } catch (FormatException) {
            Console.WriteLine("Ошибка: это не число");
        } catch (DivideByZeroException) {
            Console.WriteLine("Ошибка: нельзя делить на ноль");
        } catch (UnknownOperationException ex) {
            Console.WriteLine(ex.Message);
        } finally {
            Console.WriteLine("------------------------");
        }
    }
} while (choice != "0");

class UnknownOperationException : Exception {
    public UnknownOperationException(string message) : base(message) { }
}