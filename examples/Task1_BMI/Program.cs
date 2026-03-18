 Console.Write("Введите ваш вес (кг): ");
 double weight = Convert.ToDouble(Console.ReadLine());
 Console.Write("Введите ваш рост (м): ");
double heightM = Convert.ToDouble(Console.ReadLine());
double bmi = weight / (heightM * heightM);
Console.WriteLine($"Ваш ИМТ: {bmi:F2}");
string category;
 if (bmi < 18.5)
            {
                category = "Недостаточный вес";
            }
            else if (bmi <= 24.9)
            {
                category = "Нормальный вес";
            }
            else if (bmi <= 29.9)
            {
                category = "Избыточный вес";
            }
            else
            {
                category = "Ожирение";
            }

Console.WriteLine($"Категория: {category}");