namespace persona
{

    public class dataTypes
    {
        public static void Main(string[] args)
        {
            // Printing a "Hello World"
            Console.WriteLine("Hola mundo");

            // Data types of integer:
            short numCorto = 23;
            int numEntero = 455;
            long numLargo = 14900000000019393;
            
            // Data types of decimal:
            float decimalCorto = 3.141f;
            double numDecimal = 3324.141231;
            decimal decimalLargo = 10342425322.4323232423m;
            
            // Data types of strings:
            char stringCorto = 'c';
            string largeString = "Hello Mark";
            
            // Data type boolean:
            bool verdadero = true;
            
            // 
            DateTime fecha = DateTime.Now;
            TimeSpan des = fecha.Subtract(DateTime.Now);

            // Id unique
            Guid idUnico = Guid.NewGuid();
            
            
            
            // Show on screen:
            
            // This is concatenation:
            Console.WriteLine("My favorite number is " + numCorto);
            Console.WriteLine("Camila's name starts with: " + stringCorto);
            
            // This is interpolation:
            Console.WriteLine($"My friend told me yesterday: '{largeString}'");
            Console.WriteLine($"Distance to sun is: {numLargo} Km.");
            
        }
    }
    
    
}