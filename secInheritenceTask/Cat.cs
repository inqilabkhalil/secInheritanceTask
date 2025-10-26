namespace secInheritenceTask;

public class Cat : Animal
{
    public string color;

    public Cat(string inputName, byte inputAge, string inputSound,string inputColor) : base(inputName, inputAge, inputSound)
    {
        color=inputColor;
    }

    public override void GetInfo()
    {
        base.GetInfo();
        Console.WriteLine($"Color :{color}");
        Console.WriteLine("--------");
    }
}