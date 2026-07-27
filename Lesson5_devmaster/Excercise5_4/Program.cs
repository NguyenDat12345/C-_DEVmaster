using System;

class Employee
{
    // Fields
    private int id;
    private string name;
    private int age;

    // Properties
    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set { age = value; }
    }

    // Constructor
    public Employee(int id, string name, int age)
    {
        this.id = id;
        this.name = name;
        this.age = age;
    }

    // Display
    public void Display()
    {
        Console.WriteLine($"ID: {id}, Name: {name}, Age: {age}");
    }
}

class Department
{
    // Field
    private string name;
    private Employee[] employees;

    // Constructor
    public Department(string name, int size)
    {
        this.name = name;
        employees = new Employee[size];
    }

    // Indexer
    public Employee this[int index]
    {
        get
        {
            return employees[index];
        }
        set
        {
            employees[index] = value;
        }
    }

    // Display Department
    public void Display()
    {
        Console.WriteLine("Department: " + name);

        foreach (Employee emp in employees)
        {
            if (emp != null)
                emp.Display();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Tạo phòng ban
        Department dep = new Department("IT", 3);

        // Thêm nhân viên bằng Indexer
        dep[0] = new Employee(1, "Nguyen Van A", 20);
        dep[1] = new Employee(2, "Tran Thi B", 22);
        dep[2] = new Employee(3, "Le Van C", 25);

        Console.WriteLine("Danh sách nhân viên:");
        dep.Display();

        Console.WriteLine();

        // Truy cập từng nhân viên qua Indexer
        Console.WriteLine("Nhân viên ở vị trí 1:");
        dep[1].Display();
    }
}