namespace secInheritenceTask;

public class Animal
{
    public string name;
    public byte age;
    public string sound;

    public Animal(string inputName, byte inputAge, string inputSound)
    {
        name = inputName;
        
       if(inputAge > 1)
        age = inputAge;
       else
       {
           Console.WriteLine("Age cox kicikdir.");
       }
       sound = inputSound;
    }

    public virtual void GetInfo()
    {
        Console.WriteLine($" Name: {name},\n Age: {age},\n Sound: {sound}");
        
    }
}
