using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

class Operation
{
    public string Operator { get; set; } = string.Empty;
    public double Value1 { get; set; }
    public double? Value2 { get; set; }
}

class Result
{
    public string Name { get; set; } = string.Empty;
    public double Value { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.json";
            string outputPath = "output.txt";

            if (!File.Exists(inputPath))
            {
                Console.WriteLine("Brak pliku input.json");
                return;
            }

            string json = File.ReadAllText(inputPath);

            var operations = JsonSerializer.Deserialize<Dictionary<string, Operation>>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (operations == null)
            {
                Console.WriteLine("Nie udało się wczytać operacji z JSON");
                return;
            }

            var results = new List<Result>();

            foreach (var item in operations)
            {
                string name = item.Key;
                var op = item.Value;

                double result = Calculate(op);

                results.Add(new Result
                {
                    Name = name,
                    Value = result
                });
            }

            var sorted = results.OrderBy(r => r.Value).ToList();

            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                foreach (var r in sorted)
                {
                    writer.WriteLine($"{r.Name}: {r.Value}");
                }
            }

            Console.WriteLine("Zakończono. Wyniki zapisane do output.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Błąd: {ex.Message}");
        }
    }

    static double Calculate(Operation op)
    {
        switch (op.Operator?.ToLower())
        {
            case "add":
                return op.Value1 + (op.Value2 ?? 0);

            case "sub":
                return op.Value1 - (op.Value2 ?? 0);

            case "mul":
                return op.Value1 * (op.Value2 ?? 0);

            case "sqrt":
                if (op.Value1 < 0)
                    throw new Exception("Nie można pierwiastkować liczby ujemnej");
                return Math.Sqrt(op.Value1);

            default:
                throw new Exception($"Nieznany operator: {op.Operator}");
        }
    }
}