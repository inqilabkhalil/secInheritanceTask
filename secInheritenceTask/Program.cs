using System;
using secInheritenceTask;

class Program
{
    static void Main(string[] args)
    {
      
        // 🐦 Quşlar
        Bird bird1 = new Bird("Serçe", 2, "cıq-cıq", 5.2m);
        Bird bird2 = new Bird("Qarga", 3, "qa-qa", 8.1m);

        // 🐱 Pişiklər
        Cat cat1 = new Cat("Elza", 4, "miyav", "qara");
        Cat cat2 = new Cat("Mika", 3, "miyav", "ağ");

        // 🐶 İtlər 
        Dog dog1 = new Dog("Fido", 5, "hav-hav", "ağ");
        Dog dog2 = new Dog("Köpük", 6, "vov-vov", "qara");
        Animal[] animals = new Animal[6];
        animals[0] = bird1;
        animals[1] = bird2;
        animals[2] = cat1;
        animals[3] = cat2;
        animals[4] = dog1;
        animals[5] = dog2;
   foreach (var animal in animals)
        {
            animal.GetInfo();
        }
    }
}