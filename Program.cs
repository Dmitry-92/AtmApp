using AtmApp;

var atm = new Atm(10000);
int depositCount = 100;
int withdrawCount = 99;
int depositAmount = 10;
int withdrawAmount = 10;

var threads = new List<Thread>();

for (int i = 0; i < depositCount; i++)
    threads.Add(new Thread(() => atm.Deposit(depositAmount)));

for (int i = 0; i < withdrawCount; i++)
    threads.Add(new Thread(() => atm.Withdraw(withdrawAmount)));

foreach (var t in threads) t.Start();
foreach (var t in threads) t.Join();

int expected = 10000 + depositCount * depositAmount - withdrawCount * withdrawAmount;
Console.WriteLine($"\n=== RESULT ===");
Console.WriteLine($"Final balance: {atm.GetBalance()}");
Console.WriteLine($"Expected:      {expected}");
Console.WriteLine($"Correct: {atm.GetBalance() == expected}");