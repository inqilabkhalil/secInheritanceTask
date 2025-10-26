namespace secInheritenceTask;

public class Dog : Animal
{
    public string breed;

    public Dog(string inputName, byte inputAge, string inputSound, string inputBreed) :base(inputName,inputAge,inputSound)
    {
        breed=inputBreed;
    }

    public override void GetInfo()
    {
        base.GetInfo();
        Console.WriteLine($"Breed: {breed}");
        Console.WriteLine("--------");
    }
}