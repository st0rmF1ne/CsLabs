using System;
using System.Timers;
using Timer = System.Timers.Timer;

public class ServerMonitor
{
    private readonly Random _random = new();

    private readonly Timer _timer;

    private double _cpu = 35;
    private double _ram = 42;
    private double _temperature = 48;

    public event Action<double, double, double>? DataReceived;

    public ServerMonitor()
    {
        _timer = new Timer(1000);
        _timer.Elapsed += (_, _) => GenerateData();
    }

    public void Start()
    {
        _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
    }

    private void GenerateData()
    {
        _cpu += _random.NextDouble() * 10 - 5;
        _ram += _random.NextDouble() * 6 - 3;
        _temperature += _random.NextDouble() * 4 - 2;

        _cpu = Math.Clamp(_cpu, 0, 100);
        _ram = Math.Clamp(_ram, 10, 100);
        _temperature = Math.Clamp(_temperature, 30, 95);

        DataReceived?.Invoke(
            Math.Round(_cpu, 1),
            Math.Round(_ram, 1),
            Math.Round(_temperature, 1));
    }
}

public static class Monitor
{
    public static double[] CPUm = new double[20];
    public static double[] Ramm = new double[20];
    public static double[] Tm = new double[20];
    private static int count = 0;

    public static void Add(double cpu, double ram, double temperature)
    {
        if (count < 20)
        {
            CPUm[count] = cpu;
            Ramm[count] = ram;
            Tm[count] = temperature;
            count++;
        }
        else
        {
            for (int i = 0; i < CPUm.Length - 1; i++)
            {
                CPUm[i] = CPUm[i + 1];
                Ramm[i] = Ramm[i + 1];
                Tm[i] = Tm[i + 1];
            }
            CPUm[count - 1] = cpu;
            Ramm[count - 1] = ram;
            Tm[count - 1] = temperature;
        }
    }
    public static string[] RenderGraph(double[] values)
    {
        var columns = new string[20];
        for (int w = 0; w < 20; w++)
        {
            string col = "";
            for (int h = 10; h >= 2; h--)
                col += Math.Round(values[w]) >= h * 10 ? "#" : " ";
            columns[w] = col;
        }
        return columns;
    }
}
internal class Program
{
   

    public static void Main()
    {
        var monitor = new ServerMonitor();
        monitor.DataReceived += OnDataReceived;
        monitor.Start();


        Console.WriteLine("Мониторинг запущен");
       
        Console.ReadLine();
        monitor.Stop();


    }

    public static void OnDataReceived(double cpu, double ram, double temperature)
    {
        Monitor.Add(cpu, ram, temperature);
        Console.Clear();
        Draw(Monitor.CPUm);


    }
    private static void Draw(double[] values)
    {
        var columns = Monitor.RenderGraph(values);
        for (int row = 0; row < 9; row++)
        {
            Console.Write($"{(10 - row) * 10,3} |");
            foreach (var col in columns)
                Console.Write(col[row] + "  ");
            Console.WriteLine();
        }
        Console.WriteLine("    +" + new string('-', 60));
    }
}