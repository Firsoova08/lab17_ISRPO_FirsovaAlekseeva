//Console.WriteLine ("Калькулятор чаевых");
//Console.Write("Введите сумму счёта (руб): ");
//double bill = Convert.ToDouble (Console.ReadLine());
//Console.Write("Введите процент чаевых (например, 10): ");
//double tipPercent = Convert.ToDouble(Console.ReadLine());
//double tipAmount=bill * (tipPercent / 100);
//double totalAmount = bill + tipAmount;
//Console.WriteLine("\nРезультат:");
//Console.WriteLine($"Сумма счёта: {bill} py6");
//Console.WriteLine($"Чаевые ({tipPercent}%): {tipAmount} py6");
//Console.WriteLine($"Итого к оплате: {totalAmount} руб");
//Console.WriteLine("Спасибо за использование калькулятора!");


 Console.Write("Сумма счета: ");
        double bill = Convert.ToDouble(Console.ReadLine());
        Console.Write("Процент чаевых: ");
        double percent = Convert.ToDouble(Console.ReadLine());
        double tip = bill * percent / 100;
        double total = bill + tip;
        Console.WriteLine($"\nЧаевые: {tip} руб.");
        Console.WriteLine($"Всего: {total} руб.");
