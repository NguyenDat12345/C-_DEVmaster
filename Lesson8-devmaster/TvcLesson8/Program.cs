namespace TvcLesson8
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("LINQ to object");
            string[] a = { "One", "Two", "Three", "Four", "Five" };
            IEnumerable<string> query = from str in a select str;
            foreach (string str in query)
            {
                Console.WriteLine(str);
            }
            IEnumerable<string> query1 = from str in a
                                         where str.Length > 4 
                                         select str;
            foreach (var str in query1)
            {
                Console.WriteLine(str);
            }

            //data
            List<Customer> customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "John Doe", Age= 20, City = "Ha Noi" },
                new Customer { Id = 2, Name = "Jane Smith", Age= 35, City = "TP Ho Chi Minh" },
                new Customer { Id = 3, Name = "Mike Johnson", Age = 25, City = "Hai Phong" },
                new Customer { Id = 4, Name = "Emily Davis", Age = 21, City = "Ha Noi" },
                new Customer { Id = 5, Name = "Chris Brown", Age = 30, City = "Ha Noi" }
            };

            List<Provines> provines = new List<Provines>
            {
                new Provines { City = "Ha Noi", Capacity = 100 },
                new Provines { City = "TP Ho Chi Minh", Capacity = 200 },
                new Provines { City = "Hai Phong", Capacity = 150 }
            };

            //LINQ to entity
            var query2 = from c in customers
                         where c.Age >= 25 && c.Age <= 30
                         select new
                         {
                             c.Name,
                             c.Age
                         };
            Console.WriteLine("Customer with age between 25 and 30: ");
            foreach (var customer in query2)
            {
                Console.WriteLine(customer);
            }

            Console.WriteLine("Customers in Ha Noi: ");
            var query3 = from c in customers
                         where c.City.StartsWith("Ha Noi")
                         select c;
            foreach (var c in query3)
            {
                Console.WriteLine(c);
            }

            Console.WriteLine("Customers in Ha Noi and show Capacity: ");
            var query4 = from cust in customers
                         join prov in provines on cust.City equals prov.City
                         select new
                         {
                             cust.Id,
                             cust.Name,
                             cust.Age,
                             cust.City,
                             prov.Capacity
                         };
            foreach (var cust in query4)
            {
                Console.WriteLine(cust);
            }
        }
    }

    /// <summary>
    /// Customer class
    /// </summary>
    class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string City { get; set; }

        override public string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Age: {Age} City: {City}";
        }
    }

    class Provines
    {
        public string City { get; set; }
        public int Capacity { get; set; }
    }
}