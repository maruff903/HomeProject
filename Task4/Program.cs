using Task4;
BankAccount account = new BankAccount(1001, "Иван Иванов", 500);

Console.WriteLine($"Счет создан: {account.OwnerName}, ID: {account.AccountId}, Баланс: {account.Balance:C}");



account.Deposit(1000.00m);
account.Withdraw(200.00m);

account.FreezeAccount();
account.Deposit(500.00m); 

account.UnfreezeAccount();
account.Deposit(500.00m); 

Console.ReadKey();