

Dictionary<string, string> lookup = new Dictionary<string, string>();

lookup["animal"] = "Not a human";
lookup["fish"] = "Not a human that swims";
lookup["human"] = "Us";

Console.WriteLine($"The definition of fish is: {lookup["fish"]}");

Dictionary<int,String> employees = new Dictionary<int,String>();

employees[95] = "Neven Grguric";
employees[28] = "Sue Storm";

Console.WriteLine($"The employee with ID number 28 is: {employees[28]}.");

Dictionary<string,int> dayOfWeek =  new Dictionary<string,int>();

dayOfWeek["Wednesday"] = 3;
dayOfWeek["Thrusday"] = 4;
dayOfWeek["Friday"] = 5;

Console.WriteLine($"Wednesday is day number {dayOfWeek["Wednesday"]}.");