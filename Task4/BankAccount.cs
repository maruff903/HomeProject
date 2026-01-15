namespace Task4;

public class BankAccount
{
    
    public int AccountId { get;set; }           
    public string OwnerName { get; set; }    
    public decimal Balance { get; set; } 
    private bool IsFrozen { get; set; }   

   
    public BankAccount(int accountId, string ownerName, decimal initialBalance = 0)
    {
        AccountId = accountId;
        OwnerName = ownerName;
        Balance = initialBalance;
        IsFrozen = false;
    }

    
    public void Deposit(decimal amount)
    {
        if (IsFrozen)
        {
            Console.WriteLine("Ошибка: счет заморожен. Депозит невозможен.");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Ошибка: сумма депозита должна быть положительной.");
            return;
        }

        Balance += amount;
        Console.WriteLine($"Депозит успешно выполнен. Новый баланс: {Balance:C}");
    }

    
    public void Withdraw(decimal amount)
    {
        if (IsFrozen)
        {
            Console.WriteLine("Ошибка: счет заморожен. Снятие невозможно.");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Ошибка: сумма снятия должна быть положительной.");
            return;
        }

        if (amount > Balance)
        {
            Console.WriteLine("Ошибка: недостаточно средств на счете.");
            return;
        }

        Balance -= amount;
        Console.WriteLine($"Снятие успешно выполнено. Новый баланс: {Balance:C}");
    }
    public void FreezeAccount()
    {
        IsFrozen = true;
        Console.WriteLine("Счет заморожен.");
    }

   
    public void UnfreezeAccount()
    {
        IsFrozen = false;
        Console.WriteLine("Счет разморожен.");
    }
}
