using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Lab_1_6;

/// <summary>
/// Генерує масиви даних для експериментів.
/// </summary>
public static class DataSetFactory
{
    /// <summary>
    /// Створює випадковий масив.
    /// </summary>
    /// <param name="size">Кількість елементів.</param>
    /// <param name="seed">Початкове зерно генератора.</param>
    /// <returns>Масив випадкових цілих чисел.</returns>
    public static int[] CreateRandom(int size, int seed)
    {
        ValidateSize(size);

        Random random = new(seed);
        int[] values = new int[size];
        for (int index = 0; index < values.Length; index++)
        {
            values[index] = random.Next(0, size * 20);
        }

        return values;
    }

    /// <summary>
    /// Створює масив у зростаючій послідовності.
    /// </summary>
    /// <param name="size">Кількість елементів.</param>
    /// <returns>Відсортований за зростанням масив.</returns>
    public static int[] CreateAscending(int size)
    {
        ValidateSize(size);

        int[] values = new int[size];
        for (int index = 0; index < values.Length; index++)
        {
            values[index] = index;
        }

        return values;
    }

    /// <summary>
    /// Створює масив у спадній послідовності.
    /// </summary>
    /// <param name="size">Кількість елементів.</param>
    /// <returns>Відсортований за спаданням масив.</returns>
    public static int[] CreateDescending(int size)
    {
        ValidateSize(size);

        int[] values = new int[size];
        for (int index = 0; index < values.Length; index++)
        {
            values[index] = size - index;
        }

        return values;
    }

    private static void ValidateSize(int size)
    {
        if (size <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "Розмір набору має бути додатним.");
        }
    }
}

/// <summary>
/// Відповідає за виведення графіків у консоль.
/// </summary>
public static class ConsoleChartPrinter
{
    private const int BAR_WIDTH = 48;

    /// <summary>
    /// Друкує стовпчиковий графік за набором точок.
    /// </summary>
    /// <param name="title">Заголовок графіка.</param>
    /// <param name="points">Точки графіка.</param>
    public static void PrintBarChart(string title, IReadOnlyCollection<BenchmarkPoint> points)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(points);

        Console.WriteLine($"╔════════════════════════ {title} ════════════════════════╗");

        if (points.Count == 0)
        {
            Console.WriteLine("║ Дані відсутні.                                                        ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════════════╝\n");
            return;
        }

        double max = points.Max(point => point.Milliseconds);
        foreach (BenchmarkPoint point in points)
        {
            int barLength = max <= 0
                ? 0
                : (int)Math.Round(point.Milliseconds / max * BAR_WIDTH, MidpointRounding.AwayFromZero);

            string bar = new string('█', Math.Clamp(barLength, 0, BAR_WIDTH));
            Console.WriteLine($"║ {point.Label.PadRight(16)} │ {bar.PadRight(BAR_WIDTH)} │ {point.Milliseconds,9:F4} мс ║");
        }

        Console.WriteLine("╚═══════════════════════════════════════════════════════════════════════╝\n");
    }
}

/// <summary>
/// Зберігає результати експериментів у табличні файли з розділенням комами.
/// </summary>
public static class CsvReportWriter
{
    /// <summary>
    /// Зберігає колекцію точок у табличний файл з розділенням комами.
    /// </summary>
    /// <param name="filePath">Шлях до файлу звіту.</param>
    /// <param name="points">Точки вимірювань.</param>
    public static void Save(string filePath, IReadOnlyCollection<BenchmarkPoint> points)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(points);

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using StreamWriter writer = new(filePath, false);
        writer.WriteLine("Алгоритм,Позначка,КількістьЕлементів,Мілісекунди");

        foreach (BenchmarkPoint point in points)
        {
            writer.WriteLine(string.Join(",",
                EscapeCsv(point.Algorithm),
                EscapeCsv(point.Label),
                point.ElementCount.ToString(CultureInfo.InvariantCulture),
                point.Milliseconds.ToString("F6", CultureInfo.InvariantCulture)));
        }
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }
}