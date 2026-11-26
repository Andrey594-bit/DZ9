using System;

public class Circle : Point
{
    private double radius;

    public Circle(double x, double y, double radius, string color, bool visible)
        : base(x, y, color, visible)
    {
        if (radius < 0)
            throw new ArgumentException("Радиус не может быть отрицательным");
        this.radius = radius;
    }

    public Circle(double x, double y, double radius)
        : this(x, y, radius, "black", true) { }

    public double Radius
    {
        get { return radius; }
    }

    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }

    public override void Show()
    {
        base.Show();
        string area = GetArea().ToString("F2");
        Console.WriteLine($" Окружность: радиус = {radius}, площадь = {area}");
    }
}
