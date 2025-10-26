    namespace secInheritenceTask;

    public class Bird : Animal
    {
        public decimal wingLength;

        public Bird( string inputName, byte inputAge, string inputSound,decimal inputwinglength) : base(inputName, inputAge, inputSound)
        {
            if (inputwinglength > 0)
            {
                wingLength=inputwinglength;
            }
            else
            {
                Console.WriteLine("Qanad 0 ve ya menfi ola bilmez.");
            }
        }
        public override void GetInfo()
        {
           base.GetInfo();
           Console.WriteLine($"wingLength: {wingLength}");
           Console.WriteLine("--------");
        }
            
            
        }
        
    