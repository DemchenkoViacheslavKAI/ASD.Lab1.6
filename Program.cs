using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab_1_6;

internal static class Program
{
    private const int BaseN = 100;
    private const int LargeCaseSize = 10000;

    private static readonly int[] Sizes =
    [
        BaseN,
        BaseN * BaseN,
        BaseN * BaseN * BaseN
    ];

    private static readonly string ReportsDirectory = "звіти";

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        PrintHeader("ЛАБОРАТОРНА РОБОТА 1.6: ДОСЛІДЖЕННЯ МЕТОДІВ АНАЛІЗУ АЛГОРИТМІВ");
        Console.WriteLine("Варіант: 8");
        Console.WriteLine("Алгоритм 1: Пірамідальне базове (з чергою пріоритету)");
        Console.WriteLine("Алгоритм 2: Пірамідальне (класичне сортування в масиві)");
        Console.WriteLine("Структура даних: одновимірний масив");
        Console.WriteLine($"Розміри для експериментів: {string.Join(", ", Sizes)}\n");

        DemonstrateLevel1();
        DemonstrateLevel2();
        DemonstrateLevel3();

        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
        Console.WriteLine("К І Н Е Ц Ь");
        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
    }

    /// <summary>
    /// Виконує завдання першого рівня.
    /// </summary>
    private static void DemonstrateLevel1()
    {
        PrintSection("ЗАВДАННЯ ПЕРШОГО РІВНЯ");
        Console.WriteLine("Дії: реалізація пірамідального базового сортування та вимірювання часу для N, N², N³.\n");

        List<BenchmarkPoint> points = BenchmarkRunner.MeasureBySize(
            algorithmName: "Пірамідальне базове (черга пріоритету)",
            sizes: Sizes,
            iterations: 3,
            dataFactory: (size, iteration) => DataSetFactory.CreateRandom(size, seed: 1000 + size * 31 + iteration),
            sortAction: HeapSortingAlgorithms.PriorityQueueHeapSort);

        PrintBenchmarkTable(points, "РЕЗУЛЬТАТИ ВИМІРЮВАНЬ (РІВЕНЬ 1)");
        ConsoleChartPrinter.PrintBarChart("ГРАФІК ЗАЛЕЖНОСТІ ЧАСУ ВІД N", points);

        CsvReportWriter.Save($"{ReportsDirectory}/рівень1.csv", points);
        Console.WriteLine($"Табличний звіт збережено: {ReportsDirectory}/рівень1.csv\n");
    }

    /// <summary>
    /// Виконує завдання другого рівня.
    /// </summary>
    private static void DemonstrateLevel2()
    {
        PrintSection("ЗАВДАННЯ ДРУГОГО РІВНЯ");
        Console.WriteLine("Дії: порівняння двох алгоритмів для тих самих розмірів масивів.\n");

        List<BenchmarkPoint> priorityQueuePoints = BenchmarkRunner.MeasureBySize(
            algorithmName: "Пірамідальне базове (черга пріоритету)",
            sizes: Sizes,
            iterations: 3,
            dataFactory: (size, iteration) => DataSetFactory.CreateRandom(size, seed: 2000 + size * 41 + iteration),
            sortAction: HeapSortingAlgorithms.PriorityQueueHeapSort);

        List<BenchmarkPoint> inPlaceHeapPoints = BenchmarkRunner.MeasureBySize(
            algorithmName: "Пірамідальне (сортування в масиві)",
            sizes: Sizes,
            iterations: 3,
            dataFactory: (size, iteration) => DataSetFactory.CreateRandom(size, seed: 2000 + size * 41 + iteration),
            sortAction: HeapSortingAlgorithms.InPlaceHeapSort);

        List<BenchmarkPoint> allPoints = [..priorityQueuePoints, ..inPlaceHeapPoints];

        PrintBenchmarkTable(allPoints, "ПОРІВНЯННЯ АЛГОРИТМІВ (РІВЕНЬ 2)");
        ConsoleChartPrinter.PrintBarChart("АЛГОРИТМ 1: ЧАС ВІД N", priorityQueuePoints);
        ConsoleChartPrinter.PrintBarChart("АЛГОРИТМ 2: ЧАС ВІД N", inPlaceHeapPoints);

        CsvReportWriter.Save($"{ReportsDirectory}/рівень2.csv", allPoints);
        Console.WriteLine($"Табличний звіт збережено: {ReportsDirectory}/рівень2.csv\n");
    }

    /// <summary>
    /// Виконує завдання третього рівня.
    /// </summary>
    private static void DemonstrateLevel3()
    {
        PrintSection("ЗАВДАННЯ ТРЕТЬОГО РІВНЯ");
        Console.WriteLine("Дії: визначення найкращої, найгіршої та середньої послідовностей для розміру 10000.\n");

        List<(string Label, Func<int, int, int[]> Generator)> sequenceCases =
        [
            ("Найкращий (зростання)", (size, _) => DataSetFactory.CreateAscending(size)),
            ("Найгірший (спадання)", (size, _) => DataSetFactory.CreateDescending(size)),
            ("Середній (випадковий)", (size, iteration) => DataSetFactory.CreateRandom(size, seed: 3000 + iteration))
        ];

        List<BenchmarkPoint> priorityQueuePoints = BenchmarkRunner.MeasureBySequenceCase(
            algorithmName: "Пірамідальне базове (черга пріоритету)",
            sequenceCases: sequenceCases,
            elementCount: LargeCaseSize,
            iterations: 8,
            sortAction: HeapSortingAlgorithms.PriorityQueueHeapSort);

        List<BenchmarkPoint> inPlaceHeapPoints = BenchmarkRunner.MeasureBySequenceCase(
            algorithmName: "Пірамідальне (сортування в масиві)",
            sequenceCases: sequenceCases,
            elementCount: LargeCaseSize,
            iterations: 8,
            sortAction: HeapSortingAlgorithms.InPlaceHeapSort);

        PrintBenchmarkTable(priorityQueuePoints, "РІВЕНЬ 3: АЛГОРИТМ 1");
        PrintBestAndWorst(priorityQueuePoints);
        ConsoleChartPrinter.PrintBarChart("АЛГОРИТМ 1: ЧАС ВІД ПОСЛІДОВНОСТІ", priorityQueuePoints);

        PrintBenchmarkTable(inPlaceHeapPoints, "РІВЕНЬ 3: АЛГОРИТМ 2");
        PrintBestAndWorst(inPlaceHeapPoints);
        ConsoleChartPrinter.PrintBarChart("АЛГОРИТМ 2: ЧАС ВІД ПОСЛІДОВНОСТІ", inPlaceHeapPoints);

        List<BenchmarkPoint> allPoints = [..priorityQueuePoints, ..inPlaceHeapPoints];
        CsvReportWriter.Save($"{ReportsDirectory}/рівень3.csv", allPoints);
        Console.WriteLine($"Табличний звіт збережено: {ReportsDirectory}/рівень3.csv\n");
    }

    /// <summary>
    /// Друкує таблицю з вимірюваннями.
    /// </summary>
    /// <param name="points">Точки вимірювання.</param>
    /// <param name="title">Заголовок таблиці.</param>
    private static void PrintBenchmarkTable(IReadOnlyCollection<BenchmarkPoint> points, string title)
    {
        Console.WriteLine($"╔════════════════════════ {title} ════════════════════════╗");
        Console.WriteLine("║ №  │ Алгоритм                              │ Мітка               │ Розмір │ Час (мс) ║");
        Console.WriteLine("╠════╪═══════════════════════════════════════╪═════════════════════╪════════╪══════════╣");

        int index = 1;
        foreach (BenchmarkPoint point in points)
        {
            Console.WriteLine(
                $"║ {index,2} │ {TrimOrPad(point.Algorithm, 37)} │ {TrimOrPad(point.Label, 19)} │ {point.ElementCount,6} │ {point.Milliseconds,8:F4} ║");
            index++;
        }

        Console.WriteLine("╚════╧═══════════════════════════════════════╧═════════════════════╧════════╧══════════╝\n");
    }

    /// <summary>
    /// Друкує найкращий і найгірший сценарії для алгоритму.
    /// </summary>
    /// <param name="points">Точки вимірювань одного алгоритму.</param>
    private static void PrintBestAndWorst(IReadOnlyCollection<BenchmarkPoint> points)
    {
        BenchmarkPoint best = points.OrderBy(point => point.Milliseconds).First();
        BenchmarkPoint worst = points.OrderByDescending(point => point.Milliseconds).First();

        Console.WriteLine($"Найменший час: {best.Label} ({best.Milliseconds:F4} мс)");
        Console.WriteLine($"Найбільший час: {worst.Label} ({worst.Milliseconds:F4} мс)\n");
    }

    /// <summary>
    /// Обрізає або доповнює рядок до заданої довжини.
    /// </summary>
    /// <param name="value">Вхідний рядок.</param>
    /// <param name="length">Цільова довжина.</param>
    /// <returns>Рядок фіксованої довжини.</returns>
    private static string TrimOrPad(string value, int length)
    {
        if (value.Length == length)
        {
            return value;
        }

        if (value.Length > length)
        {
            return value[..(length - 1)] + "…";
        }

        return value.PadRight(length);
    }

    /// <summary>
    /// Друкує головний заголовок програми.
    /// </summary>
    /// <param name="title">Текст заголовка.</param>
    private static void PrintHeader(string title)
    {
        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
        Console.WriteLine(title);
        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
    }

    /// <summary>
    /// Друкує заголовок секції.
    /// </summary>
    /// <param name="title">Назва секції.</param>
    private static void PrintSection(string title)
    {
        Console.WriteLine("\n╔══════════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine($"║ {title.PadRight(80)} ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════╝");
    }
}