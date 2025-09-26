namespace Lab_4_AreaCalc;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Please enter the radius of the circle:");

        int intRadius;
        int intRadius2;
        
        while (true)
        {
            string strRadius = Console.ReadLine();
            bool success = int.TryParse(strRadius, out intRadius);
            intRadius2 = intRadius;
            
            if (success)
            {
                Console.Clear();
                Circle myCircle = new Circle(intRadius, intRadius2);
                double area = myCircle.Area();
                Console.WriteLine($"Area is: {area}");
                break;
            }
        Console.Clear();    
        Console.WriteLine("That's not a valid number, Please enter the radius of the circle:");
        
        }

    }
}