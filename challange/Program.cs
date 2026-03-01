namespace challange
{
    enum PositionEnum
    {
        Manager , 
        Developer,
        Tester,
        Unknown
    }

    class employee {
        int salary;
        PositionEnum position;
        public string Name { get; set; }
        public int Salary
        {
            get { return salary; }
            set
            {
                if (value > 0)
                {
                    salary = value;
                }
            }
        }

            
        public PositionEnum Position {
            get { return position; }
            set
            {
                if (value == PositionEnum.Developer)
                {
                    position = value;
                }
                else if (value == PositionEnum.Tester)
                {
                    position = value;
                }else if (value == PositionEnum.Manager )
                {
                    position = value;
                }
                else if (value == PositionEnum.Unknown) {
                    position = value;
                }
            }
        }
        
      public  void DisplayInfo() {
            Console.WriteLine(Name);
            Console.WriteLine(Salary);
            Console.WriteLine(Position);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            
        }
    }
}
