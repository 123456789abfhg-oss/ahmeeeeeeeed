// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Linq;

class StatisticsAssignment
{
    static void Main()
    {
        
        double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

        
        Array.Sort(data);
        int n = data.Length;

       
        double mean = data.Average();

       
        var mode = data.GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key;

        
        double median = GetMedian(data);

        double variance = data.Select(x => Math.Pow(x - mean, 2)).Sum() / n;

        // 5. Percentile P20 & P50
        double p20 = GetPercentile(data, 20);
        double p50 = GetPercentile(data, 50); 

        
        double q1 = GetPercentile(data, 25); 
        double q2 = median;                   
        double q3 = GetPercentile(data, 75); 

       
        double range = data.Max() - data.Min();

        // 8. Interquartile Range (IQR)
        double iqr = q3 - q1;

      
        double stdDev = Math.Sqrt(variance);

        
        double sumDeviations = data.Sum(x => x - mean);

        
        Console.WriteLine($"--- Statistics Results ---");
        Console.WriteLine($"(i) Mean: {mean:F2}");
        Console.WriteLine($"(ii) Mode: {mode}");
        Console.WriteLine($"(iii) Median: {median}");
        Console.WriteLine($"(iv) Variance: {variance:F2}");
        Console.WriteLine($"(v) P20: {p20}");
        Console.WriteLine($"(vi) P50: {p50}");
        Console.WriteLine($"(vii) Q1 (First Quartile): {q1}");
        Console.WriteLine($"(viii) Q2 (Second Quartile): {q2}");
        Console.WriteLine($"(ix) Q3 (Third Quartile): {q3}");
        Console.WriteLine($"(x) Range: {range}");
        Console.WriteLine($"(xi) IQR: {iqr}");
        Console.WriteLine($"(xii) Standard Deviation: {stdDev:F2}");
        Console.WriteLine($"(xiii) Sum of Deviations: {sumDeviations:F2}");

        
        Console.WriteLine("\n--- Outlier Detection ---");
        double lowerBound = q1 - 1.5 * iqr;
        double upperBound = q3 + 1.5 * iqr;

        foreach (var x in data)
        {
            string status = (x < lowerBound || x > upperBound) ? "Outlier" : "Normal";
            Console.WriteLine($"Number {x}: {status}");
        }
    }

    
    static double GetMedian(double[] sortedData)
    {
        int n = sortedData.Length;
        if (n % 2 == 0)
            return (sortedData[n / 2 - 1] + sortedData[n / 2]) / 2.0;
        else
            return sortedData[n / 2];
    }

    
    static double GetPercentile(double[] sortedData, double percentile)
    {
        double index = (percentile / 100.0) * (sortedData.Length - 1);
        int lower = (int)Math.Floor(index);
        int upper = (int)Math.Ceiling(index);
        if (lower == upper) return sortedData[lower];
        return sortedData[lower] + (index - lower) * (sortedData[upper] - sortedData[lower]);
    }
}
