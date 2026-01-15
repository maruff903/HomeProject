
namespace Task2;

public class Circle
{
    private double Radius{get;set;}
    private  double Pi = 3.14;

    public Circle(double radius)
    {
        Radius = radius;
    }
    public Circle()
    {
        Radius = 0.0;
    }

    public void SetRadius(double radius)
    {
        Radius = radius;
    }

    public double GetRadius()
    {
        return Radius;
    }
    public double GetArea()
    {
        return Pi * Radius * Radius;
    }
    public double GetDiameter()
    {
       return Radius * 2;
    }
    public double GetCircumference()
    {
        return 2 * Pi * Radius;
    }
    


}