using AtmApp;

var atm = new Atm(initialBalance: 1000);
Console.WriteLine($"Initial balance: {atm.GetBalance()}\n");

// Создаём 10 потоков для пополнения и 10 потоков для снятия
var threads = new List<Thread>();

for (int i = 0; i < 10; i++)
{
    int amount = 100; // каждый поток вносит 100
    threads.Add(new Thread(() => atm.Deposit(amount)));
}

for (int i = 0; i < 8; i++)
{
    int amount = 50; // каждый поток снимает 50
    threads.Add(new Thread(() => atm.Withdraw(amount)));
}

// Запускаем все потоки
foreach (var t in threads) t.Start();

// Ждём завершения всех потоков
foreach (var t in threads) t.Join();

Console.WriteLine($"\nFinal balance: {atm.GetBalance()}");
Console.WriteLine($"Expected: 1000 + 10*100 - 8*50 = {1000 + 10*100 - 8*50}");