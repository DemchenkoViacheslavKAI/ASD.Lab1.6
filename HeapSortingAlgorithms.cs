using System;
using System.Collections.Generic;

namespace Lab_1_6;

/// <summary>
/// Містить реалізації алгоритмів пірамідального сортування.
/// </summary>
public static class HeapSortingAlgorithms
{
    /// <summary>
    /// Сортує масив за зростанням, використовуючи чергу з пріоритетом
    /// (базове пірамідальне сортування).
    /// </summary>
    /// <param name="values">Масив для сортування.</param>
    public static void PriorityQueueHeapSort(int[] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length < 2)
        {
            return;
        }

        PriorityQueue<int, int> minHeap = new(values.Length);
        foreach (int value in values)
        {
            minHeap.Enqueue(value, value);
        }

        for (int index = 0; index < values.Length; index++)
        {
            values[index] = minHeap.Dequeue();
        }
    }

    /// <summary>
    /// Сортує масив за зростанням класичним пірамідальним сортуванням у масиві.
    /// </summary>
    /// <param name="values">Масив для сортування.</param>
    public static void InPlaceHeapSort(int[] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length < 2)
        {
            return;
        }

        BuildMaxHeap(values);

        for (int end = values.Length - 1; end > 0; end--)
        {
            Swap(values, 0, end);
            SiftDown(values, 0, end);
        }
    }

    private static void BuildMaxHeap(int[] values)
    {
        for (int index = values.Length / 2 - 1; index >= 0; index--)
        {
            SiftDown(values, index, values.Length);
        }
    }

    private static void SiftDown(int[] values, int root, int heapSize)
    {
        int current = root;

        while (true)
        {
            int left = 2 * current + 1;
            int right = left + 1;
            int largest = current;

            if (left < heapSize && values[left] > values[largest])
            {
                largest = left;
            }

            if (right < heapSize && values[right] > values[largest])
            {
                largest = right;
            }

            if (largest == current)
            {
                return;
            }

            Swap(values, current, largest);
            current = largest;
        }
    }

    private static void Swap(int[] values, int leftIndex, int rightIndex)
    {
        if (leftIndex == rightIndex)
        {
            return;
        }

        int temp = values[leftIndex];
        values[leftIndex] = values[rightIndex];
        values[rightIndex] = temp;
    }
}