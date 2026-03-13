Console.WriteLine ("Выбор одежды по погоде");
Console.Write("Введите текущую температуру (°C): ");
int temperature=Convert.ToInt32(Console.ReadLine());
if (temperature >= 20)
{
Console.WriteLine ("Наденьте лёгкую одежду");
}
else
{
Console.WriteLine ("Наденьте тёплую одежду");
}
Console.WriteLine("Хорошего дня!");




Console.WriteLine("Температура ниже 0?");
a = Console.ReadLine();
if (a = "Да")
{
   Console.WriteLine ("Наденьте шубу");
}
else
{
    Console.WriteLine("Наденьте куртку"); 
}
Console.WriteLine("Конец");