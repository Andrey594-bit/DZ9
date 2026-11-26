using System;

public abstract class Figure
{
    protected string color;
    protected bool visible;

    public Figure(string color, bool visible)
    {
        this.color = color;
        this.visible = visible;
    }

    public Figure() : this("black", true) { }

    public virtual void MoveHorizontal(double dx) { }
    public virtual void MoveVertical(double dy) { }

    public virtual void Move(double dx, double dy)
    {
        MoveHorizontal(dx);
        MoveVertical(dy);
    }

    public virtual void SetColor(string newColor)
    {
        color = newColor;
    }

    public bool IsVisible()
    {
        return visible;
    }

    public void SetVisible(bool v)
    {
        visible = v;
    }

    public string GetColor()
    {
        return color;
    }

    public virtual double GetArea()
    {
        return 0;
    }

    public virtual void Show()
    {
        string state;
        if (visible)
        {
            state = "видимая";
        }
        else
        {
            state = "невидимая";
        }
        Console.WriteLine("Фигура: цвет = " + color + ", видимость = " + state);
    }
}