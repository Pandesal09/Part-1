using System;

namespace Lab1Part1
{
    public class Program
    {
        static void Main()
        {
            TelemetryProcessor processor = new TelemetryProcessor();

            processor.PrintSessionReport(
                "Valkyrie_09",
                5025,
                18,
                24,
                42.5f,
                1250.50m
            );
        }
    }
}