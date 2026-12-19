//DrawSquare(4, '*');

//void DrawSquare(int size, char symbol)
//{
//    for (int i = 0; i < size; i++)
//    {
//        for (int j = 0; j < size; j++)
//        {
//            Console.Write(symbol);
//        }
//        Console.WriteLine();
//    }
//}




//Console.WriteLine(IsPalindrome(1221));
//Console.WriteLine(IsPalindrome(7854));

//bool IsPalindrome(int number)
//{
//    string s = number.ToString();
//    char[] arr = s.ToCharArray();
//    Array.Reverse(arr);
//    string reversed = new string(arr);
//    return s == reversed;
//}



//int[] original = { 1, 2, 6, -1, 88, 7, 6 };
//int[] filter = { 6, 88, 7 };
//int[] result = FilterArray(original, filter);

//Console.WriteLine(string.Join(" ", result));

//int[] FilterArray(int[] arr, int[] filterArr)
//{
//    List<int> list = new List<int>();
//    foreach (int item in arr)
//    {
//        if (!filterArr.Contains(item))
//        {
//            list.Add(item);
//        }
//    }
//    return list.ToArray();
//}



//Website site = new Website();
//site.Input();
//site.Print();

//class Website
//{
//    private string name;
//    private string path;
//    private string description;
//    private string ip;

//    public string GetName() => name;
//    public void SetName(string value) => name = value;

//    public string GetPath() => path;
//    public void SetPath(string value) => path = value;

//    public string GetDescription() => description;
//    public void SetDescription(string value) => description = value;

//    public string GetIp() => ip;
//    public void SetIp(string value) => ip = value;

//    public void Input()
//    {
//        Console.Write("Назва: ");
//        name = Console.ReadLine();
//        Console.Write("Шлях: ");
//        path = Console.ReadLine();
//        Console.Write("Опис: ");
//        description = Console.ReadLine();
//        Console.Write("IP: ");
//        ip = Console.ReadLine();
//    }

//    public void Print()
//    {
//        Console.WriteLine($"{name} | {path} | {description} | {ip}");
//    }
//}







//Journal journal = new Journal();
//journal.Input();
//journal.Print();

//class Journal
//{
//    private string name;
//    private int year;
//    private string description;
//    private string phone;
//    private string email;

//    public string GetName() => name;
//    public void SetName(string value) => name = value;

//    public int GetYear() => year;
//    public void SetYear(int value) => year = value;

//    public string GetDescription() => description;
//    public void SetDescription(string value) => description = value;

//    public string GetPhone() => phone;
//    public void SetPhone(string value) => phone = value;

//    public string GetEmail() => email;
//    public void SetEmail(string value) => email = value;

//    public void Input()
//    {
//        Console.Write("Назва: ");
//        name = Console.ReadLine();
//        Console.Write("Рік: ");
//        year = int.Parse(Console.ReadLine());
//        Console.Write("Опис: ");
//        description = Console.ReadLine();
//        Console.Write("Телефон: ");
//        phone = Console.ReadLine();
//        Console.Write("Email: ");
//        email = Console.ReadLine();
//    }

//    public void Print()
//    {
//        Console.WriteLine($"{name} ({year}) | {description} | {phone} | {email}");
//    }
//}






//Journal journal = new Journal();
//journal.Input();
//journal.Print();

//class Journal
//{
//    private string name;
//    private int year;
//    private string description;
//    private string phone;
//    private string email;

//    public string GetName() => name;
//    public void SetName(string value) => name = value;

//    public int GetYear() => year;
//    public void SetYear(int value) => year = value;

//    public string GetDescription() => description;
//    public void SetDescription(string value) => description = value;

//    public string GetPhone() => phone;
//    public void SetPhone(string value) => phone = value;

//    public string GetEmail() => email;
//    public void SetEmail(string value) => email = value;

//    public void Input()
//    {
//        Console.Write("Назва: ");
//        name = Console.ReadLine();
//        Console.Write("Рік: ");
//        year = int.Parse(Console.ReadLine());
//        Console.Write("Опис: ");
//        description = Console.ReadLine();
//        Console.Write("Телефон: ");
//        phone = Console.ReadLine();
//        Console.Write("Email: ");
//        email = Console.ReadLine();
//    }

//    public void Print()
//    {
//        Console.WriteLine($"{name} ({year}) | {description} | {phone} | {email}");
//    }
//}






//Shop shop = new Shop();
//shop.Input();
//shop.Print();

//class Shop
//{
//    private string name;
//    private string address;
//    private string description;
//    private string phone;
//    private string email;

//    public string GetName() => name;
//    public void SetName(string value) => name = value;

//    public string GetAddress() => address;
//    public void SetAddress(string value) => address = value;

//    public string GetDescription() => description;
//    public void SetDescription(string value) => description = value;

//    public string GetPhone() => phone;
//    public void SetPhone(string value) => phone = value;

//    public string GetEmail() => email;
//    public void SetEmail(string value) => email = value;

//    public void Input()
//    {
//        Console.Write("Назва: ");
//        name = Console.ReadLine();
//        Console.Write("Адреса: ");
//        address = Console.ReadLine();
//        Console.Write("Опис профілю: ");
//        description = Console.ReadLine();
//        Console.Write("Телефон: ");
//        phone = Console.ReadLine();
//        Console.Write("Email: ");
//        email = Console.ReadLine();
//    }

//    public void Print()
//    {
//        Console.WriteLine($"{name} | {address} | {description} | {phone} | {email}");
//    }
//}






//Reservoir tank = new Reservoir(100, "Сталь", false);

//try
//{
//    tank.Fill(60);
//    tank.Fill(50);
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//tank.Empty();

//class Reservoir
//{
//    public double Volume { get; set; }
//    public string Material { get; set; }
//    public double CurrentLevel { get; private set; }
//    public bool IsFull => CurrentLevel >= Volume;

//    public Reservoir(double volume)
//    {
//        Volume = volume;
//        Material = "Невідомо";
//        CurrentLevel = 0;
//    }

//    public Reservoir(double volume, string material) : this(volume)
//    {
//        Material = material;
//    }

//    public Reservoir(double volume, string material, bool isFull) : this(volume, material)
//    {
//        CurrentLevel = isFull ? volume : 0;
//    }

//    public void Fill(double amount)
//    {
//        if (CurrentLevel + amount > Volume)
//        {
//            throw new Exception("Помилка: переповнення резервуара!");
//        }
//        CurrentLevel += amount;
//        Console.WriteLine($"Заповнено: {CurrentLevel}/{Volume}");
//    }

//    public void Empty()
//    {
//        CurrentLevel = 0;
//        Console.WriteLine("Резервуар спустошено.");
//    }
//}