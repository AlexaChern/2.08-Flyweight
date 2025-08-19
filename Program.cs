using System;

abstract class MilitaryUnitType
{
    protected string unitName { get; init; }
    protected string sprite { get; init; }
    protected int speed { get; init; }
    protected int attack { get; init; }
    public void Show(int x, int y)
    {
        Console.WriteLine($"{this.unitName}'s [{this.sprite}] position: ({x}, {y}).");
    }
}

class LightInfantry : MilitaryUnitType
{
    public LightInfantry()
    {
        this.unitName = "Легкая пехота";
        this.sprite = "lightIngantry.svg";
        this.speed = 20;
        this.attack = 10;
    }
}

class TransportCar : MilitaryUnitType
{
    public TransportCar()
    {
        this.unitName = "Транспортная автомашина";
        this.sprite = "transportCar.svg";
        this.speed = 70;
        this.attack = 0;
    }
}

class HeavyGroundCombat : MilitaryUnitType
{
    public HeavyGroundCombat()
    {
        this.unitName = "Тяжелая наземная боевая техника";
        this.sprite = "heavyGroundCombat.svg";
        this.speed = 15;
        this.attack = 150;
    }
}

class LightGroundCombat : MilitaryUnitType
{
    public LightGroundCombat()
    {
        this.unitName = "Легкая наземная боевая техника";
        this.sprite = "lightGroundCombat.svg";
        this.speed = 50;
        this.attack = 30;
    }
}

class Aerocombat : MilitaryUnitType
{
    public Aerocombat()
    {
        this.unitName = "Авиатехника";
        this.sprite = "aeroCombat.svg";
        this.speed = 300;
        this.attack = 100;
    }
}

class MilitaryUnit
{
    public int X { get; set; }
    public int Y { get; set; }
    public MilitaryUnitType Type { get; set; }
    public void Show() => Type.Show(X, Y);
}

static class MilitaryFactory
{
    private static Dictionary<int, MilitaryUnitType> militaryTypes = new Dictionary<int, MilitaryUnitType>()
    {
        { 1, new LightInfantry() },
        { 2, new TransportCar() },
        { 3, new HeavyGroundCombat() },
        { 4, new LightGroundCombat() },
        { 5, new Aerocombat() }
    };
    public static MilitaryUnitType GetMilitaryType(int type)
    {
        return (militaryTypes.ContainsKey(type)) ? militaryTypes[type] : null;
    }
}

class Program
{
    static void Main(string[] args)
    {
        MilitaryUnit[] type = new MilitaryUnit[5];
        Console.WriteLine("Введите номера типов военных обьектов:");
        Console.WriteLine("1. Легкая пехота\n2. Транспортные автомашины");
        Console.WriteLine("3. Тяжелая наземная боевая техника");
        Console.WriteLine("4. Легкая наземная боевая техника\n5. Авиатехника");
        int choice;
        Random random = new Random();
        for (int i = 0; i < type.Length; i++)
        {
            choice = Convert.ToInt32(Console.ReadLine());
            type[i] = new MilitaryUnit()
            {
                Type = MilitaryFactory.GetMilitaryType(choice),
                X = random.Next(50),
                Y = random.Next(50)
            };
        }
        foreach (MilitaryUnit unit in type)
        {
            unit.Show();
        }
    }
}