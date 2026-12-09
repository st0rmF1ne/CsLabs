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

internal class Program
{
    private static double[] CPUm = new double[20];
    private static double[] Ramm = new double[20];
    private static double[] Tm = new double[20];
    private static int count = 0;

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
        if (count<20)
        {
            CPUm[count] = cpu;
            Ramm[count] = ram;
            Tm[count] = temperature;
            count++;
        }
        else
        {
            for (int i = 0; i<CPUm.Length-1; i++)
            {
                CPUm[i] = CPUm[i + 1];
                Ramm[i] = Ramm[i + 1];
                Tm[i] = Tm[i + 1];
            }
            CPUm[count-1] = cpu;
            Ramm[count - 1] = ram;
            Tm[count-1] = temperature;
        }

        for (int h = 10; h >= 1; h--)
        {
            for (int w = 0; w < count ; w++)
            {
                if (Math.Round(CPUm[w]) >= h * 10)
                {
                    Console.Write("#");
                }
                else
                {
                    Console.Write(' ');
                }
            }
            Console.WriteLine();
        }
        //Console.WriteLine(string.Join(" ", CPUm));



    }
}