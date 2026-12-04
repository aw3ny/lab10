Console.Write("Введите x: ");
int x = int.Parse(Console.ReadLine()!);
Console.Write("Введите y: ");
int y = int.Parse(Console.ReadLine()!);
Delenie delenie = new Delenie(x, y);
delenie.Print();
Console.Write("Введите z: ");
int z = int.Parse(Console.ReadLine()!);
DelDelenie delDelenie = new DelDelenie(x,y,z);
delDelenie.Print();
class Delenie
{
    private int x;
    public int X
    {
        get { return x; }
        set { x = value; }
    }
    private int y;
    public int Y
    {
        get { return y; }
        set { if (value == 0) Console.WriteLine("Делить на ноль нельзя"); else y = value; }
    }
    public Delenie(int _x, int _y)
    {
        X = _x;
        Y = _y;
    }
    private int Result()
    {
        return x / y;
    }
    public void Print()
    {
        Console.WriteLine($"Целая часть от деления: {Result()}");
    }
}
    class DelDelenie:Delenie
    {
        private int z;
        public int Z
        {
            private get { return z; }
            set { z = value; }
        }
        public DelDelenie(int _x, int _y, int _z) : base(_x, _y)
        {
            Z = _z;
        }
        private int Example()
        {
            int S;
            return (X / Z) + (Y / Z);
        }
        public new void Print()
        {
            Console.WriteLine($"z={Z}, сумма выражения = {Example()}");
        }
    }
