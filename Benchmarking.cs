using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Lab_1_6;

/// <summary>
/// Точка вимірювання часу виконання алгоритму.
/// </summary>
/// <param name="Algorithm">Назва алгоритму.</param>
/// <param name="Label">Мітка вимірювання (N, тип послідовності тощо).</param>
/// <param name="ElementCount">Кількість елементів у наборі даних.</param>
/// <param name="Milliseconds">Середній час у мілісекундах.</param>
public sealed record BenchmarkPoint(
    string Algorithm,
    string Label,
    int ElementCount,
    double Milliseconds);

/// <summary>
/// Надає методи емпіричного вимірювання часу виконання алгоритмів.
/// </summary>
public static class BenchmarkRunner
{
    /// <summary>
    /// Виконує вимірювання для набору розмірів вхідних даних.
    /// </summary>
    /// <param name="algorithmName">Назва алгоритму.</param>
    /// <param name="sizes">Розміри масивів.</param>
    /// <param name="iterations">Кількість повторів для усереднення.</param>
    /// <param name="dataFactory">Фабрика даних (розмір, номер ітерації).</param>
    /// <param name="sortAction">Алгоритм сортування.</param>
    /// <returns>Колекція точок вимірювання.</returns>
    public static List<BenchmarkPoint> MeasureBySize(
        string algorithmName,
        IReadOnlyCollection<int> sizes,
        int iterations,
        Func<int, int, int[]> dataFactory,
        Action<int[]> sortAction)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(algorithmName);
        ArgumentNullException.ThrowIfNull(sizes);
        ArgumentNullException.ThrowIfNull(dataFactory);
        ArgumentNullException.ThrowIfNull(sortAction);

        if (iterations <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(iterations), "Кількість ітерацій має бути додатною.");
        }

        List<BenchmarkPoint> points = [];

        foreach (int size in sizes)
        {
            WarmUp(sortAction, dataFactory(size, -1));

            double totalMilliseconds = 0;
            for (int iteration = 0; iteration < iterations; iteration++)
            {
                int[] data = dataFactory(size, iteration);

                Stopwatch stopwatch = Stopwatch.StartNew();
                sortAction(data);
                stopwatch.Stop();

                if (!IsSortedAscending(data))
                {
                    throw new InvalidOperationException($"Алгоритм '{algorithmName}' не відсортував масив розміру {size}.");
                }

                totalMilliseconds += stopwatch.Elapsed.TotalMilliseconds;
            }

            points.Add(new BenchmarkPoint(
                algorithmName,
                $"N={size}",
                size,
                totalMilliseconds / iterations));
        }

        return points;
    }

    /// <summary>
    /// Виконує вимірювання для різних послідовностей елементів однакового розміру.
    /// </summary>
    /// <param name="algorithmName">Назва алгоритму.</param>
    /// <param name="sequenceCases">Набір сценаріїв (мітка, генератор).</param>
    /// <param name="elementCount">Розмір масиву.</param>
    /// <param name="iterations">Кількість повторів.</param>
    /// <param name="sortAction">Алгоритм сортування.</param>
    /// <returns>Колекція точок вимірювання.</returns>
    public static List<BenchmarkPoint> MeasureBySequenceCase(
        string algorithmName,
        IReadOnlyCollection<(string Label, Func<int, int, int[]> Generator)> sequenceCases,
        int elementCount,
        int iterations,
        Action<int[]> sortAction)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(algorithmName);
        ArgumentNullException.ThrowIfNull(sequenceCases);
        ArgumentNullException.ThrowIfNull(sortAction);

        if (elementCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(elementCount), "Розмір масиву має бути додатним.");
        }

        if (iterations <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(iterations), "Кількість ітерацій має бути додатною.");
        }

        List<BenchmarkPoint> points = [];

        foreach ((string label, Func<int, int, int[]> generator) in sequenceCases)
        {
            WarmUp(sortAction, generator(elementCount, -1));

            double totalMilliseconds = 0;
            for (int iteration = 0; iteration < iterations; iteration++)
            {
                int[] data = generator(elementCount, iteration);

                Stopwatch stopwatch = Stopwatch.StartNew();
                sortAction(data);
                stopwatch.Stop();

                if (!IsSortedAscending(data))
                {
                    throw new InvalidOperationException($"Алгоритм '{algorithmName}' не відсортував сценарій '{label}'.");
                }

                totalMilliseconds += stopwatch.Elapsed.TotalMilliseconds;
            }

            points.Add(new BenchmarkPoint(
                algorithmName,
                label,
                elementCount,
                totalMilliseconds / iterations));
        }

        return points;
    }

    private static void WarmUp(Action<int[]> sortAction, int[] sample)
    {
        sortAction(sample);
    }

    private static bool IsSortedAscending(IReadOnlyList<int> values)
    {
        for (int index = 1; index < values.Count; index++)
        {
            if (values[index] < values[index - 1])
            {
                return false;
            }
        }

        return true;
    }
}