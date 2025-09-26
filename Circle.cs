namespace Lab_4_AreaCalc;

public class Circle
{
    public int Radius1 {get; set;}
    public int Radius2 {get; set;}
    public double CircleArea {get; set;}

    public Circle(int radius1, int radius2)
    {
        Radius1 = radius1;
        Radius2 = radius2;
    }

    public double Area()
    {
        return Radius1 * Radius2 * Math.PI;
    }


}