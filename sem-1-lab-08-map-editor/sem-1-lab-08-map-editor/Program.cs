
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

public struct Position
{
    public int X;
    public int Y;

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
}
public enum CellType
{
    Земля,
    Вода,
    Стена
}
public struct Cell
{
    public CellType Type { get; set; }
    public Cell(CellType type)
    {
        Type = type;
    }
}


public struct Player
{
    public Position Pos { get; set; }
    public Player(Position pos)
    {
        Pos = pos;
    }
}
 public class map
{
    public int height { get; private set; }
    public int weight { get; private set; }
    public  Cell[,] cells { get; private set; }
    public Player player { get; set; }
    public static map maploader()
    {
        string[] lines = File.ReadAllLines("map.txt");
        map humap = new map(); 
        string[] separator = lines[0].Split('|');
        humap.height = int.Parse(separator[1]);
        humap.weight = int.Parse(separator[0]);

        humap.cells = new Cell[humap.weight, humap.height];
        //Player player = default;

        for(int y=0; y< humap.height; y++)
        {
            string line = lines[y + 1];
            if (line.Length != humap.weight) continue;
            if (line.Length == humap.weight)
            { }
            for(int x=0; x< humap.weight; x++)
            {
                var symb = line[x];
                CellType type;
                Player pos;
                switch(symb)
                {
                    case '#':
                        type = CellType.Стена;
                        break;
                    case 'W':
                        type = CellType.Вода;
                        break;
                    case '.':
                        type = CellType.Земля;
                        break;
                    case 'P':
                        type = CellType.Земля;
                        humap.player = new Player(new Position(x, y));
                        break;
                    default:
                        type = CellType.Земля;
                        break;
                }
                humap.cells[x, y] = new Cell(type);
            }
        }
        return humap;
        //return (cells, player);
    }
    
    public void DrawMap()
    {
        for (int y=0; y<height; y++)
        {
            for(int x=0; x<weight; x++)
            {
                if (player.Pos.X == x && player.Pos.Y == y)
                {
                    Console.Write("P");
                    continue;
                }
                switch(cells[x, y].Type)
                {
                    case CellType.Стена:
                        Console.Write('#');
                        break;
                    case CellType.Земля:
                        Console.Write('.');
                        break;
                    case CellType.Вода:
                        Console.Write('~');
                        break;
                }
            }
            Console.WriteLine();
        }
    }

    public bool Inbound(int x,int y)
    {
        return x>=0 && x<weight && y>=0 && y<height;
    }
    public string SetCell(int x,int y, CellType type)
    {
        if (!Inbound(x,y))
        {
            return "Ошбика, значение за пределом";
        }
        cells[x, y].Type = type;
        return "Успех";
    }

    public string MovePlayer(int x, int y)
    {
        if(!Inbound(x,y))
        {
            return "Ошбика, значение за пределом";
        }
        if (cells[x,y].Type == CellType.Стена)
        {
            return "Ошбика: стена";
        }
        player= new Player(new Position(x, y));
        return "Учпех";
    }
    public map Snap()
    {
        //Cell[,] snap = new Cell[weight, height];
        //for(int y =0; y < height; y++)
        //{
        //    for (int x=0; x<weight; x++)
        //    {
        //        snap[x, y] = cells[x, y];
        //    }
        //}
        //return snap[x, y];
        map snap = new map();
        snap.weight = weight;
        snap.height = height;
        snap.player = player;
        snap.cells = new Cell[weight, height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < weight; x++)
            {
                snap.cells[x, y] = cells[x, y];
            }
        }
        return snap;
    }
    public void Restore(map snapshot)
    {
        if (snapshot == null)
        {
            return;
        }
        weight = snapshot.weight;
        height = snapshot.height;
        player = snapshot.player;
        cells = new Cell[weight,height];

        for(int y = 0; y<height; y++)
        {
            for(int x =0; x<weight; x++)
            {
                cells[x,y] = snapshot.cells[x, y];
            }
        }
    }
}
internal class Program
{
    static int ReadInt(string req)
    {
        while (true)
        {
            Console.Write(req);
            if (int.TryParse(Console.ReadLine(), out int value))
            {
                return value;
            }
            Console.WriteLine("Ошибка: введите число.");
        }
    }
    public static void Main()
    {
        map Map = map.maploader();
        map snapshot = null;
        while (true)
        {
            Console.WriteLine("Меню");
            Console.WriteLine("Выберите пункт 1-5, 0-выход");
            Console.WriteLine("1. Показать карту");
            Console.WriteLine("2. Изменить клетку");
            Console.WriteLine("3. Переместить игрока");
            Console.WriteLine("4. Сделать снимок");
            Console.WriteLine("5. Восстановить снимок");
            Console.WriteLine("0. Выход");

            string Vibori = Console.ReadLine();

            if(Vibori == "0")
            {
                break;
            }
            switch(Vibori)
            {
                case "1":
                {
                    Map.DrawMap();
                    break;
                }
                case "2":
                    {
                        int x = ReadInt("Введите X: ");
                        int y = ReadInt("Введите Y: ");

                        Console.WriteLine("Выберите тип: 1 - Земля, 2 - Стена, 3 - Вода,");
                        CellType cellType;
                        while (true)
                        {
                            string typeInput = Console.ReadLine();
                            if (typeInput == "1") { cellType = CellType.Земля; break; }
                            if (typeInput == "2") { cellType = CellType.Стена; break; }
                            if (typeInput == "3") { cellType = CellType.Вода; break; }
                            Console.WriteLine("Нужно ввести число от 1 до 3.");
                        }

                        string result = Map.SetCell(x, y, cellType);
                        if (result.StartsWith("Ошибка"))
                        {
                            Console.WriteLine(result);
                        }
                        break;
                    }
                case "3":
                    {
                        int x = ReadInt("Введите X: ");
                        int y = ReadInt("Введите Y: ");

                        string result = Map.MovePlayer(x, y);
                        if (result.StartsWith("Ошибка"))
                        {
                            Console.WriteLine(result);
                        }
                        break;
                    }
                case "4":
                    snapshot = Map.Snap();
                    Console.WriteLine("Снимок сохранён.");
                    break;
                case "5":
                    if (snapshot == null)
                    {
                        Console.WriteLine("Снимка нет");
                    }
                    else
                    {
                        Map.Restore(snapshot);
                        Console.WriteLine("Карта восстановлена.");
                    }
                    break;
                default:
                    Console.WriteLine("Неизвестный пункт меню.");
                    break;
            }

        }
    }

}