using System;

class Calculator
{
    private double currentValue = 0;
    private double memoryValue = 0;
    private string lastOperation = "";
    private double lastOperand = 0;

    public void Run()
    {
        Console.WriteLine("Классический калькулятор");
        Console.WriteLine("Доступные операции: +, -, *, /, %, 1/x, x**2, sqrt, M+, M-, MR, C, AC, exit");

        while (true)
        {
            Console.WriteLine($"\nТекущее значение: {currentValue}");
            Console.WriteLine($"Память: {memoryValue}");
            Console.Write("Введите операцию или число: ");

            string input = Console.ReadLine().Trim().ToLower();

            if (input == "exit") break;
            if (input == "c") { currentValue = 0; continue; }
            if (input == "ac") { currentValue = 0; memoryValue = 0; continue; }

            ProcessInput(input);
        }
    }

    private void ProcessInput(string input)
    {
        try
        {
            switch (input)
            {
                case "+":
                case "-":
                case "*":
                case "/":
                case "%":
                    lastOperation = input;
                    lastOperand = currentValue;
                    Console.Write("Введите число: ");
                    if (double.TryParse(Console.ReadLine(), out double num))
                        PerformOperation(num);
                    break;

                case "1/x": Reciprocal(); break;
                case "x**2": Square(); break;
                case "sqrt": SquareRoot(); break;
                case "m+": MemoryAdd(); break;
                case "m-": MemorySubtract(); break;
                case "mr": MemoryRecall(); break;

                default:
                    if (double.TryParse(input, out double value))
                        currentValue = value;
                    else
                        Console.WriteLine("Неверный ввод!");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    private void PerformOperation(double num)
    {
        switch (lastOperation)
        {
            case "+": currentValue = lastOperand + num; break;
            case "-": currentValue = lastOperand - num; break;
            case "*": currentValue = lastOperand * num; break;
            case "/":
                if (num == 0) throw new DivideByZeroException("Деление на ноль!");
                currentValue = lastOperand / num;
                break;
            case "%": currentValue = lastOperand % num; break;
        }
    }

    private void Reciprocal()
    {
        if (currentValue == 0) throw new DivideByZeroException("Деление на ноль!");
        currentValue = 1 / currentValue;
    }

    private void Square()
    {
        currentValue *= currentValue;
    }

    private void SquareRoot()
    {
        if (currentValue < 0) throw new ArgumentException("Корень из отрицательного числа!");
        currentValue = Math.Sqrt(currentValue);
    }

    private void MemoryAdd()
    {
        memoryValue += currentValue;
    }

    private void MemorySubtract()
    {
        memoryValue -= currentValue;
    }

    private void MemoryRecall()
    {
        currentValue = memoryValue;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Calculator calculator = new Calculator();
        calculator.Run();
    }
}