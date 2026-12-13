double balance = 0;
string choice;

do {
    Console.Write("1 - пополнить, 2 - снять, 0 - выход: ");
    choice = Console.ReadLine()!;

    if (choice == "1" || choice == "2") {
        try {
            Console.Write("Сумма: ");
            double amount = double.Parse(Console.ReadLine()!);

            if (choice == "1") {
                Deposit(ref balance, amount);
            } else {
                Withdraw(ref balance, amount);
            }
        } catch (FormatException) {
            Console.WriteLine("Ошибка: это не число");
        } catch (InvalidAmountException ex) {
            Console.WriteLine(ex.Message);
        } catch (InsufficientFundsException ex) {
            Console.WriteLine(ex.Message);
        } finally {
            Console.WriteLine($"Баланс: {balance}");
        }
    }
} while (choice != "0");

void Deposit(ref double balance, double amount) {
    if (amount <= 0) {
        throw new InvalidAmountException("Сумма должна быть больше нуля");
    }
    balance += amount;
}

void Withdraw(ref double balance, double amount) {
    if (amount <= 0) {
        throw new InvalidAmountException("Сумма должна быть больше нуля");
    }
    if (amount > balance) {
        throw new InsufficientFundsException("Недостаточно средств");
    }
    balance -= amount;
}

class InsufficientFundsException : Exception {
    public InsufficientFundsException(string message) : base(message) { }
}

class InvalidAmountException : Exception {
    public InvalidAmountException(string message) : base(message) { }
}