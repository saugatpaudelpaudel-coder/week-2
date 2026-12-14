namespace VariablesAndDatatypes
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1: variables and interpolated strings ----

            // TODO 1: declare a variable called userName that holds your name.
            //         Text needs the type string.
            string username = "saugat";


            // TODO 2: declare a variable called luckyNumber holding your
            //         favourite single-digit number. A whole number is int.
            int luckyNumber = 7;

            
// TODO 3

            // TODO 3: print ONE line that reads exactly:
            //         Hello, <your name>! Your lucky number is <the number>.
            //         Use string interpolation, not the + operator.
            Console.WriteLine($"Hello {username}!, Your Lucky Number is {luckyNumber}.");
        
            Circle circle = new Circle();
            Console.WriteLine($"Circle.PI = {Circle.PI}");
            Console.WriteLine($"Area(5)      = {circle.Area(5)}");
            Console.WriteLine($"Perimeter(5) = {circle.Perimeter(5)}");

             byte tiny = 200;
            short small = 30000;
            int count = 123456;
            long big = 9000000000L;
            float ratio = 3.14f;
            double precise = 2.718281828;
            decimal price = 19.99m;
            char grade = 'A';
            bool isStudent = true;

            string fortyTwoText = 42.ToString();
            double parsedPi = double.Parse("3.14");

            Console.WriteLine($"byte   = {tiny}      (type: byte)");
            Console.WriteLine($"short  = {small}     (type: short)");
            Console.WriteLine($"int    = {count}    (type: int)");
            Console.WriteLine($"long   = {big} (type: long)");
            Console.WriteLine($"float  = {ratio}      (type: float)");
            Console.WriteLine($"double = {precise}  (type: double)");
            Console.WriteLine($"decimal= {price}     (type: decimal)");
            Console.WriteLine($"char   = {grade}        (type: char)");
            Console.WriteLine($"bool   = {isStudent}     (type: bool)");
            Console.WriteLine($"string = {fortyTwoText}       (type: string, from int 42)");
            Console.WriteLine($"double = {parsedPi}     (type: double, from string \"3.14\")");

            // ---- Task 4: arrays and Array methods ----
            int[] numbers = { 42, 7, 19, 3, 88 };

            Console.WriteLine("Original : " + string.Join(", ", numbers));

            Array.Sort(numbers);
            Console.WriteLine("Sorted   : " + string.Join(", ", numbers));

            Array.Reverse(numbers);
            Console.WriteLine("Reversed : " + string.Join(", ", numbers));

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"  [{i}] = {numbers[i]}");
            }

            Console.WriteLine($"IndexOf(19)  = {Array.IndexOf(numbers, 19)}");
            Console.WriteLine($"IndexOf(100) = {Array.IndexOf(numbers, 100)}");

            // ---- Task 5: DateTime and TimeSpan ----
            DateTime birthDate = new DateTime(2004, 3, 15);

            DateTime today = DateTime.Now;
            TimeSpan ageSpan = today - birthDate;
            int years = (int)(ageSpan.TotalDays / 365.25);

            Console.WriteLine($"Birth date : {birthDate:yyyy-MM-dd}");
            Console.WriteLine($"Today      : {today:yyyy-MM-dd}");
            Console.WriteLine($"Total days : {(int)ageSpan.TotalDays}");
            Console.WriteLine($"Age        : {years} years");
            Console.WriteLine($"Birth + 10 days : {birthDate.AddDays(10):yyyy-MM-dd}");

            // ---- Task 6: List<T> and Dictionary<K,V> ----
            List<string> fruits = new() { "Apple", "Mango", "Banana" };

            fruits.Add("Orange");
            fruits.Remove("Mango");

            foreach (string fruit in fruits)
            {
                Console.WriteLine($"  {fruit}");
            }

            Dictionary<int, string> byId = new Dictionary<int, string>
            {
                { 1, "Apple" },
                { 2, "Mango" },
                { 3, "Banana" }
            };

            byId.Add(4, "Orange");

            foreach (KeyValuePair<int, string> pair in byId)
            {
                Console.WriteLine($"  {pair.Key} -> {pair.Value}");
            }
        }
    }
}