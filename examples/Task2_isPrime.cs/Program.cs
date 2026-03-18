 Console.Write("Введите число: ");
            int number = Convert.ToInt32(Console.ReadLine());
            
            if (IsPrime(number))
            {
                Console.WriteLine("Число простое");
            }
            else
            {
                Console.WriteLine("Число не простое");
            }
        
        
        static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            
            for (int i = 2; i < n; i++)
            {
                if (n % i == 0)
                {
                    return false;
                }
            }
            
            return true;
        }
    