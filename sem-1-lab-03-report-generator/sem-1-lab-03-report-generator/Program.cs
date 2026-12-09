using System.Runtime.CompilerServices;



public class Program
{
    public static string EventStart(string[] lines)
    {
        string startTime = "";
        bool EventIsRunning = false;
        List<string> EventLines = new List<string>();
        foreach(string line in lines)
        {
            if (line.Contains("Событие началось:"))
            {
                EventIsRunning = true;
                int index = line.IndexOf(' ',(' ') + 1);
                startTime = line.Substring(0, index);

            }
            else if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
            {
                EventIsRunning = false;
            }
        }
        return startTime;
    }

    public static string Winner(string[] lines)
    {
        bool EventIsRunning = false;
        string winner = "";
        foreach (string line in lines)
        {
            if (line.Contains("Событие началось:"))
            {
                EventIsRunning = true;


            }
            else if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
            {
                EventIsRunning = false;
            }
            else if (EventIsRunning && line.Contains(" объявлены победителями"))
            {
                int bracketIdx = line.IndexOf("] ");
                int messageStart = bracketIdx >= 0 ? bracketIdx + 2 : 0;
                int winnerEnd = line.IndexOf(" объявлены победителями", messageStart);
                if (winnerEnd > messageStart)
                {
                    winner = line.Substring(messageStart, winnerEnd - messageStart).Trim();
                }
            }
        }
        return winner;
    }

    public static int Points(string[] lines)
    {
        bool EventIsRunning = false;
        int points = 0;
        const string startText = "Ночные совы получили ";
        foreach (string line in lines)
        {
            if (line.Contains("Событие началось:"))
            {
                EventIsRunning = true;

            }
            else if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
            {
                EventIsRunning = false;
            }
            else if(EventIsRunning)
            {
                int foundIndex = line.IndexOf(startText);
                if (foundIndex >= 0)
                {
                    int start = foundIndex + startText.Length;
                    int end = line.IndexOf(" очков", start);
                    if (end > start)
                    {
                        points = int.Parse(line.Substring(start, end - start));
                    }
                }
            }

        }
        return points;
        
    }
    public static string Loot(string[] lines)
    {
        bool EventIsRunning = false;
    string loot = "";
    const string marker = "ивентовый предмет:";

    foreach (string line in lines)
    {
        if (line.Contains("Событие началось:"))
            EventIsRunning = true;
        else if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
            EventIsRunning = false;
        else if (EventIsRunning)
        {
            int index = line.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (index >= 0)
                loot = line.Substring(index + marker.Length).Trim();
        }
    }
        return loot;
    }

    public static int Warnings(string[] lines)
    {
        bool EventIsRunning = false;
        int warningCount = 0;
        foreach (string line in lines)
        {
            if (line.Contains("Событие началось:"))
            {
                EventIsRunning = true;
            }
            else if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
            {
                EventIsRunning = false;
            }
            else if (EventIsRunning && line.Contains("[Warning]"))
            {
                warningCount++;
            }
        }
        return warningCount;
    }

    public static int Error(string[] lines)
    {
        bool EventIsRunning = false;
        int errorCount = 0;
        foreach (string line in lines)
        {
            if (line.Contains("Событие началось:"))
            {
                EventIsRunning = true;
                errorCount = 0;
            }
            else if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
            {
                EventIsRunning = false;
            }
            else if (EventIsRunning && line.Contains("[Error]"))
            {
                errorCount++;
            }
        }
        return errorCount;
    }


    public static string BuildReport(string[] lines)
    {
        return "Итоги:\n" +
            $"Дата: {EventStart(lines)}\n" +
            $"Победитель: {Winner(lines)}\n" +
            $"Очки победителя: {Points(lines)}\n" +
            $"Ивентовый предмет: {Loot(lines)}\n" +
            $"Предупреждений во время события: {Warnings(lines)}\n" +
            $"Ошибок во время события: {Error(lines)}";
    }
    public static void Main()
    {
        string[] lines = File.ReadAllLines("event_server.log");
        Console.WriteLine(BuildReport(lines));
    }

    
    
}


