//Console.Write("Введите x: ");
//int x = int.Parse(Console.ReadLine()!);
//Console.Write("Введите y: ");
//int y = int.Parse(Console.ReadLine()!);
//Delenie delenie = new Delenie(x, y);
//delenie.Print();
//Console.Write("Введите z: ");
//int z = int.Parse(Console.ReadLine()!);
//DelDelenie delDelenie = new DelDelenie(x, y, z);
//delDelenie.Print();
//class Delenie
//{
//    private int x;
//    public int X
//    {
//        get { return x; }
//        set { x = value; }
//    }
//    private int y;
//    public int Y
//    {
//        get { return y; }
//        set { if (value == 0) Console.WriteLine("Делить на ноль нельзя"); else y = value; }
//    }
//    public Delenie(int _x, int _y)
//    {
//        X = _x;
//        Y = _y;
//    }
//    private int Result()
//    {
//        return x / y;
//    }
//    public void Print()
//    {
//        Console.WriteLine($"Целая часть от деления: {Result()}");
//    }
//}
//class DelDelenie : Delenie
//{
//    private int z;
//    public int Z
//    {
//        private get { return z; }
//        set { z = value; }
//    }
//    public DelDelenie(int _x, int _y, int _z) : base(_x, _y)
//    {
//        Z = _z;
//    }
//    private int Example()
//    {
//        int S;
//        return (X / Z) + (Y / Z);
//    }
//    public new void Print()
//    {
//        Console.WriteLine($"z={Z}, сумма выражения = {Example()}");
//    }
//}


Console.Write("Введите фио полководца: ");
string fio= Console.ReadLine()!;
Console.Write("Введите число битв: ");
int cb = int.Parse(Console.ReadLine()!);
Console.Write("Введите число побед: ");
int cv = int.Parse(Console.ReadLine()!);
MilitaryCommander militaryCommander=new MilitaryCommander(fio, cb, cv);
Console.WriteLine(militaryCommander);

Console.Write("Введите фио полководца: ");
fio = Console.ReadLine()!;
Console.Write("Введите число битв: ");
cb = int.Parse(Console.ReadLine()!);
Console.Write("Введите число побед: ");
cv = int.Parse(Console.ReadLine()!);
Console.Write("Введите число побед с меньшими силами: ");
int cvl = int.Parse(Console.ReadLine()!);
SuperMilitary superMilitary = new SuperMilitary(fio, cb, cv, cvl);
Console.WriteLine(superMilitary);   
class MilitaryCommander
{
    public string? FIO { get; set; }
    private int numberOfBattles;
    public int NumberOfBattles
    {
        get { return numberOfBattles; }
        set
        {
            if(value>=0) numberOfBattles = value; 
        }
    }
    private int numberOfVictories;
    public int NumberOfVictories
    {
        get { return numberOfVictories; }
        set
        {
            if (value >= 0) numberOfVictories = value;
        }
    }
    public MilitaryCommander(string fio,int  _numberOfBattles,int _numberOfVictories)
    {
        FIO = fio;
        NumberOfBattles = _numberOfBattles;
        NumberOfVictories = _numberOfVictories;
    }
    protected virtual double Effect()
    {
        return (double)(NumberOfVictories * NumberOfVictories) / NumberOfBattles;
    }
    public override string? ToString()
    {
        return $"Фамилия:{FIO}, количество битв:{NumberOfBattles}," +
            $" количество побед:{NumberOfVictories}, эффективность {Effect():f2}";
    }
}
class SuperMilitary : MilitaryCommander
{
    private int numberOfVictoriesLess;
    public int NumberOfVictoriesLess
    {
        get { return numberOfVictoriesLess; }
        set
        {
            if (value >= 0) numberOfVictoriesLess = value;
        }
    }
    public SuperMilitary(string fio, int _numberOfBattles,
        int _numberOfVictories, int _numberOfVictoriesLess)
        : base(fio, _numberOfBattles, _numberOfVictories)
    {
    NumberOfVictoriesLess= _numberOfVictoriesLess;
    }

    public override string? ToString()
    {
        return $"Фамилия:{FIO}, количество битв:{NumberOfBattles}," +
            $" количество побед:{NumberOfVictories}, эффективность {Effect():f2}";
    }
    protected override double Effect()
    {
        return (double)(NumberOfVictoriesLess * NumberOfVictoriesLess)/NumberOfVictories
            + base.Effect();
    }
}