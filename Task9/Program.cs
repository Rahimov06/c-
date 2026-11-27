
using System;

public class BankAccount
{
  public string Owner { get; }

  public decimal Balance { get; private set; }
  public BankAccount(string owner, decimal initialBalance = 0)
  {
    Owner = owner;
    if (initialBalance < 0)
    {
      throw new ArgumentException("Баланси аввалия манфӣ шуда наметавонад.");
    }
    Balance = initialBalance;
  }

  public void Deposit(decimal amount)
  {
    if (amount <= 0)
    {
      Console.WriteLine("Хатогӣ: Маблағи гузошташаванда бояд аз сифр калон бошад.");
      return;
    }

    Balance += amount;
    Console.WriteLine($"{amount} сомонӣ ба ҳисоб гузаронида шуд.");
  }

  public bool Withdraw(decimal amount)
  {
    if (amount <= 0)
    {
      Console.WriteLine("Хатогӣ: Маблағи гирифташаванда бояд аз сифр калон бошад.");
      return false;
    }

    if (!HasSufficientFunds(amount))
    {
      Console.WriteLine($"Хатогӣ: Маблағи кофӣ нест. Баланси ҷорӣ: {Balance} сомонӣ.");
      return false;
    }

    Balance -= amount;
    Console.WriteLine($"{amount} сомонӣ аз ҳисоб гирифта шуд.");
    return true;
  }

  public bool HasSufficientFunds(decimal amount)
  {
    return Balance >= amount;
  }

  public void ShowBalance()
  {
    Console.WriteLine($"Соҳиби ҳисоб: {Owner} | Баланси ҷорӣ: {Balance} сомонӣ.");
  }
}

class Program
{
  static void Main()
  {
    BankAccount account = new BankAccount("Алишер", 500);
    account.ShowBalance();

    account.Deposit(250);
    account.ShowBalance();

    account.Withdraw(300);
    account.ShowBalance();

    account.Withdraw(1000);
  }
}
