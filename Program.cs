using oopDavaleba2;

internal class Program
{
    private static void Main(string[] args)
    {

       // დავალება 11


        Dog dog = new Dog("husky");

        dog.Speak();
        Console.WriteLine(dog.mustHave);
        Console.WriteLine(dog.legs);
        Console.WriteLine(dog.breed);


        //დავალება 12

        Circles circles = new Circles(15);
        circles.Colour();
        Console.WriteLine(circles.Radius);



        //დავალება 13

        Bike bike = new Bike("motorcycle");
        bike.Sound();
        Console.WriteLine(bike.type);


       // დავალება 14

        Student student = new Student(95);
        student.Thinking();
        Console.WriteLine(student.Grade);


        //დავალება 15


        Manager manager = new Manager();
        manager.position = "manager";
        manager.name = "giorgi";
        manager.TeamSize = 2;
        manager.age = 35;

        Console.WriteLine(manager.position);
        Console.WriteLine(manager.name);
        Console.WriteLine(manager.age);
        Console.WriteLine(manager.TeamSize);


       // დავალება 16

        MathHelper.Sum(15, 20);



        //დავალება 17


        StringHelper.Check("");



        //დავალება 18



        ConversionHelper.Conversion(100);



        //დავალება 19



        TemperatureConverter.Temperature(30);



        //  დავალება 20



















    }
}