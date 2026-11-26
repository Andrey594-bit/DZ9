using System;

public class Point : Figure
{
    protected double x;
    protected double y;

    public Point(double x, double y, string color, bool visible)
        : base(color, visible)
    {
        this.x = x;
        this.y = y;
    }

    public Point(double x, double y) : this(x, y, "black", true) { }
    public Point() : this(0, 0, "black", true) { }

    public double X
    {
        get { return x; }
    }

    public double Y
    {
        get { return y; }
    }

    public override void MoveHorizontal(double dx)
    {
        x += dx;
    }

    public override void MoveVertical(double dy)
    {
        y += dy;
    }

    public override void Show()
    {
        base.Show();
        Console.WriteLine($"Точка: Координаты ({x} , {y})");
    }
}