using Microsoft.VisualBasic;
using System.Xml.Schema;
Console.Write("Введите марку автомобиля: ");
string carBrand=Console.ReadLine()!;
Console.Write("Введите мощность автомобиля: ");
int msh=int.Parse(Console.ReadLine()!);
Console.Write("Введите число мест: ");
int s=int.Parse(Console.ReadLine()!);
Car car=new Car(carBrand, msh, s);
Console.WriteLine(car);

Console.Write("Введите марку автомобиля: ");
carBrand = Console.ReadLine()!;
Console.Write("Введите мощность автомобиля: ");
msh = int.Parse(Console.ReadLine()!);
Console.Write("Введите число мест: ");
s = int.Parse(Console.ReadLine()!);
Console.Write("Введите год выпуска автомобиля: ");
int my = int.Parse(Console.ReadLine()!);
Console.Write("Введите текущий год: ");
int y = int.Parse(Console.ReadLine()!);
CarMade carMade=new CarMade(carBrand, msh, s, my, y);
Console.WriteLine(carMade);

class Car
{
    public string? CarBrand { get; set; }
    private double power;
    public double Power
    {
        get { return power; }
        set
        {
            if(value >= 0) power = value;
        }
    }
    private int seats;
    public int Seats
    {
        get { return seats;  }
        set
        {
            if(value >= 1) seats = value;
        }
    }
    public Car(string carBrand, double _power, int _seats)
    {
        CarBrand = carBrand;
        Power = _power;
        Seats = _seats;
    }
    protected virtual double Quality()
    {
        return 0.1 * Power * Seats;
    }

    public override string? ToString()
    {
        return $"Марка автомобиля: {CarBrand}, мощность: {Power} кВт," +
            $" число мест в автомобиле: {Seats}, качество автомобиля: {Quality():f2}";
    }
}
class CarMade : Car
{
    private int madeYear;
    public int MadeYear
    {
        get { return madeYear; }
        set
        {
            if (value>=0) madeYear=value;
        }
    }
    private int year;
    public int Year
    {
        get { return year; }
        set
        {
            if (value >= 0) year = value;
        }
    }
    public CarMade(string carBrand, double _power, int _sit, int _madeYear, int _year)
        : base(carBrand, _power, _sit)
    {
        MadeYear = _madeYear;
        Year = _year;
    }

    public override string? ToString()
    {
        return $"Марка автомобиля: {CarBrand}, мощность: {Power} кВт," +
            $" число мест в автомобиле: {Seats},качество автомобиля: {Quality():f2}";
    }
    protected override double Quality()
    {
        return base.Quality()-1.5*(Year-MadeYear);
    }
}