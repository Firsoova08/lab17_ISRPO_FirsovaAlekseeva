Random random = new Random();
int secretNumber = random.Next(1, 101);
int attempts = 0;
int guess = 0;
 while (guess != secretNumber)
    {
       Console.Write("Введите число: ");
        guess = Convert.ToInt32(Console.ReadLine());
        attempts++;
                
        if (guess == secretNumber)
          {
            Console.WriteLine($"\nПоздравляю! Вы угадали число {secretNumber}!");
            Console.WriteLine($"Попыток: {attempts}");
          }
       else if (guess < secretNumber)
        {
         Console.WriteLine("Больше\n");
        }
      else
        {
        Console.WriteLine("Меньше\n");
        }
    }
Console.WriteLine("\nСпасибо за игру!");
