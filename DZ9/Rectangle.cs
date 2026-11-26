using System;

public class Rectangle : Point
{
    private double width;
    private double height;

    public Rectangle(double x, double y, double width, double height, string color, bool visible)
        : base(x, y, color, visible)
    {
        if (width < 0 || height < 0)
            throw new ArgumentException("Стороны не могут быть отрицательными");
        this.width = width;
        this.height = height;
    }

    public Rectangle(double x, double y, double width, double height)
        : this(x, y, width, height, "black", true) { }

    public double Width
    {
        get { return width; }
    }

    public double Height
    {
        get { return height; }
    }

    public override double GetArea()
    {
        return width * height;
    }

    public override void Show()
    {
        base.Show();
        string area = GetArea().ToString("F2");
        Console.WriteLine($"Прямоугольник: ширина = {width}, высота = {height}, площадь = {area}");
    }
}