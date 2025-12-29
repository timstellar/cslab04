using System;
using System.Collections;
using System.Collections.Generic;

class MyMatrix
{
    private int[,] data;
    public int Rows { get; }
    public int Cols { get; }

    public MyMatrix(int rows, int cols, int minValue, int maxValue)
    {
        Rows = rows;
        Cols = cols;
        data = new int[rows, cols];
        var rand = new Random();
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                data[i, j] = rand.Next(minValue, maxValue + 1);
    }

    public int this[int row, int col]
    {
        get => data[row, col];
        set => data[row, col] = value;
    }

    public static MyMatrix operator +(MyMatrix a, MyMatrix b)
    {
        if (a.Rows != b.Rows || a.Cols != b.Cols)
            throw new ArgumentException("Matrix sizes must match");
        var result = new MyMatrix(a.Rows, a.Cols, 0, 0);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                result[i, j] = a[i, j] + b[i, j];
        return result;
    }

    public static MyMatrix operator -(MyMatrix a, MyMatrix b)
    {
        if (a.Rows != b.Rows || a.Cols != b.Cols)
            throw new ArgumentException("Matrix sizes must match");
        var result = new MyMatrix(a.Rows, a.Cols, 0, 0);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                result[i, j] = a[i, j] - b[i, j];
        return result;
    }

    public static MyMatrix operator *(MyMatrix a, MyMatrix b)
    {
        if (a.Cols != b.Rows)
            throw new ArgumentException("Invalid matrix sizes for multiplication");
        var result = new MyMatrix(a.Rows, b.Cols, 0, 0);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < b.Cols; j++)
                for (int k = 0; k < a.Cols; k++)
                    result[i, j] += a[i, k] * b[k, j];
        return result;
    }

    public static MyMatrix operator *(MyMatrix a, int num)
    {
        var result = new MyMatrix(a.Rows, a.Cols, 0, 0);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                result[i, j] = a[i, j] * num;
        return result;
    }

    public static MyMatrix operator /(MyMatrix a, int num)
    {
        var result = new MyMatrix(a.Rows, a.Cols, 0, 0);
        for (int i = 0; i < a.Rows; i++)
            for (int j = 0; j < a.Cols; j++)
                result[i, j] = a[i, j] / num;
        return result;
    }

    public void Print()
    {
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Cols; j++)
                Console.Write(data[i, j] + " ");
            Console.WriteLine();
        }
    }
}

class Car
{
    public string Name { get; set; }
    public int ProductionYear { get; set; }
    public int MaxSpeed { get; set; }
    public override string ToString() => $"{Name}, {ProductionYear}, {MaxSpeed} км/ч";
}

enum CarSortType { Name, ProductionYear, MaxSpeed }

class CarComparer : IComparer<Car>
{
    private CarSortType sortType;
    public CarComparer(CarSortType type) => sortType = type;
    public int Compare(Car x, Car y)
    {
        switch (sortType)
        {
            case CarSortType.Name:
                return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
            case CarSortType.ProductionYear:
                return x.ProductionYear.CompareTo(y.ProductionYear);
            case CarSortType.MaxSpeed:
                return x.MaxSpeed.CompareTo(y.MaxSpeed);
            default:
                return 0;
        }
    }
}

class CarCatalog : IEnumerable<Car>
{
    private Car[] cars;
    public CarCatalog(Car[] cars) => this.cars = cars;

    // Прямой проход
    public IEnumerator<Car> GetEnumerator()
    {
        for (int i = 0; i < cars.Length; i++)
            yield return cars[i];
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // Обратный проход
    public IEnumerable<Car> Reverse()
    {
        for (int i = cars.Length - 1; i >= 0; i--)
            yield return cars[i];
    }

    // Фильтр по году выпуска
    public IEnumerable<Car> FilterByYear(int year)
    {
        foreach (var car in cars)
            if (car.ProductionYear == year)
                yield return car;
    }

    // Фильтр по максимальной скорости
    public IEnumerable<Car> FilterBySpeed(int minSpeed)
    {
        foreach (var car in cars)
            if (car.MaxSpeed >= minSpeed)
                yield return car;
    }
}

// ...existing code...
class Program
{
    static void Main()
    {
        // Демонстрация задания №1
        Console.WriteLine("Введите количество строк, столбцов, минимальное и максимальное значение:");
        int m = int.Parse(Console.ReadLine() ?? "0");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int min = int.Parse(Console.ReadLine() ?? "0");
        int max = int.Parse(Console.ReadLine() ?? "0");
        var matrixA = new MyMatrix(m, n, min, max);
        var matrixB = new MyMatrix(m, n, min, max);
        Console.WriteLine("Матрица A:");
        matrixA.Print();
        Console.WriteLine("Матрица B:");
        matrixB.Print();
        Console.WriteLine("A + B:");
        (matrixA + matrixB).Print();
        Console.WriteLine("A - B:");
        (matrixA - matrixB).Print();
        Console.WriteLine("A * 2:");
        (matrixA * 2).Print();
        Console.WriteLine("A / 2:");
        (matrixA / 2).Print();

        // Демонстрация задания №2
        Car[] cars =
        {
            new Car { Name = "Audi", ProductionYear = 2020, MaxSpeed = 240 },
            new Car { Name = "BMW", ProductionYear = 2018, MaxSpeed = 250 },
            new Car { Name = "Lada", ProductionYear = 2015, MaxSpeed = 180 },
            new Car { Name = "Tesla", ProductionYear = 2022, MaxSpeed = 260 },
            new Car { Name = "Toyota", ProductionYear = 2019, MaxSpeed = 210 }
        };

        void PrintCars(Car[] arr)
        {
            foreach (var car in arr)
                Console.WriteLine(car);
            Console.WriteLine();
        }

        Console.WriteLine("Сортировка по названию:");
        Array.Sort(cars, new CarComparer(CarSortType.Name));
        PrintCars(cars);
        Console.WriteLine("Сортировка по году выпуска:");
        Array.Sort(cars, new CarComparer(CarSortType.ProductionYear));
        PrintCars(cars);
        Console.WriteLine("Сортировка по максимальной скорости:");
        Array.Sort(cars, new CarComparer(CarSortType.MaxSpeed));
        PrintCars(cars);

        // Демонстрация задания №3
        var catalog = new CarCatalog(cars);
        Console.WriteLine("\nПрямой проход:");
        foreach (var car in catalog)
            Console.WriteLine(car);
        Console.WriteLine("\nОбратный проход:");
        foreach (var car in catalog.Reverse())
            Console.WriteLine(car);
        Console.WriteLine("\nФильтр по году выпуска (2019):");
        foreach (var car in catalog.FilterByYear(2019))
            Console.WriteLine(car);
        Console.WriteLine("\nФильтр по максимальной скорости (>= 220):");
        foreach (var car in catalog.FilterBySpeed(220))
            Console.WriteLine(car);
    }
}
