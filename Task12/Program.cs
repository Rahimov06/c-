using System;
using System.Collections.Generic;

namespace PaymentSystem
{
  interface IPayment
  {
    void ProcessPayment(decimal amount);
  }

  class CashPayment : IPayment
  {
    public decimal CashGiven { get; set; }

    public CashPayment(decimal cashGiven)
    {
      CashGiven = cashGiven;
    }

    public void ProcessPayment(decimal amount)
    {
      Console.WriteLine("--- Пардохти нақдӣ ---");
      if (CashGiven >= amount)
      {
        decimal change = CashGiven - amount;
        Console.WriteLine($"Маблағи пардохт: {amount:F2} сомонӣ.");
        Console.WriteLine($"Қабул шуд: {CashGiven:F2} сомонӣ. Бақия: {change:F2} сомонӣ.");
        Console.WriteLine("Ҳолат: Пардохт бо муваффақият анҷом ёфт.\n");
      }
      else
      {
        Console.WriteLine($"Хатогӣ: Маблағи нақдӣ ({CashGiven:F2} сомонӣ) барои пардохти {amount:F2} сомонӣ кифоя нест.\n");
      }
    }
  }

  class CardPayment : IPayment
  {
    public string CardNumber { get; set; }
    public string CardHolder { get; set; }

    public CardPayment(string cardNumber, string cardHolder)
    {
      CardNumber = cardNumber;
      CardHolder = cardHolder;
    }

    public void ProcessPayment(decimal amount)
    {
      Console.WriteLine("--- Пардохт бо корти бонкӣ ---");
      // Нишон додани танҳо 4 рақами охири корт барои амният
      string maskedCard = "**** **** **** " + CardNumber.Substring(CardNumber.Length - 4);

      Console.WriteLine($"Соҳиби корт: {CardHolder}");
      Console.WriteLine($"Рақами корт: {maskedCard}");
      Console.WriteLine($"Пайвастшавӣ бо бонк... Ситонидани {amount:F2} сомонӣ.");
      Console.WriteLine("Ҳолат: Пардохт тасдиқ шуд.\n");
    }
  }

  class OnlinePayment : IPayment
  {
    public string Email { get; set; }
    public string WalletProvider { get; set; }

    public OnlinePayment(string email, string walletProvider)
    {
      Email = email;
      WalletProvider = walletProvider;
    }

    public void ProcessPayment(decimal amount)
    {
      Console.WriteLine("--- Пардохти онлайнӣ ---");
      Console.WriteLine($"Хизматрасон: {WalletProvider}");
      Console.WriteLine($"Корбар: {Email}");
      Console.WriteLine($"Ирсоли дархост ба API... Пардохти {amount:F2} сомонӣ анҷом шуд.");
      Console.WriteLine("Ҳолат: Расиди электронӣ ба почта фиристода шуд.\n");
    }
  }

  class Program
  {
    static void Main(string[] args)
    {
      Console.OutputEncoding = System.Text.Encoding.UTF8;

      decimal orderAmount = 250.00m; // Маблағи харид

      List<IPayment> payments = new List<IPayment>
            {
                new CashPayment(300.00m),
                new CardPayment("5058270012345678", "Алишер Валиев"),
                new OnlinePayment("alisher@example.tj", "Alif Mobi")
            };

      foreach (var payment in payments)
      {
        payment.ProcessPayment(orderAmount);
      }
    }
  }
}

