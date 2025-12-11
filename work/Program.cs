
using System;
using System.Text;


    struct Product
    {
        private static int Id_Start = 1;
        public int Id { get; private set; }
        public string Name { get; set; } = "";
        public int Price { get; set; } = 0;
        public int Quantity { get; set; }
        public string Category { get; set; }
        public Product(string name, int price, int quantity, string category)
        {
            Id = Id_Start++;
            Name = name;
            Price = price;
            Quantity = quantity;
            Category = category;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"| {Id,-3} | {Name,-20} | {Category,-12} | {Price,10} $ | {Quantity,5} шт. |");
        }
        public bool IsEmpty()
        {
            return String.IsNullOrWhiteSpace(Name);
        }
    }



    internal class Program
    {

        static List<Product> products = new List<Product>();
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Login();
            SeedData();
            MainMenu();
        }
        static void SeedData()
        {
            products.Add(new Product("Audi e-tron gt", 50000, 5, "електрика"));
            products.Add(new Product("Audi Q8", 60000, 2, "дизель"));
            products.Add(new Product("Audi A8", 40000, 3, "бензин"));
            products.Add(new Product("Audi A6 quattro", 75000, 10, "гібрид"));
            products.Add(new Product("Audi ID - 4", 35000, 5, "елекртика"));
        }
        static void Login()
        {
            string correctUsername = "Ivan";
            string correctPassword = "9909";
            int attempts = 0;
            int maxAttempts = 3;
            do
            {
                Console.Write("Введіть ваш логін: ");
                string inputUsername = Console.ReadLine();
                Console.Write("Введіть ваш пароль: ");
                string inputPassword = Console.ReadLine();
                if (inputUsername == correctUsername && inputPassword == correctPassword)
                {
                    Console.WriteLine("Вхід успішний! Ласкаво просимо до магазину електроніки.");
                    Console.ReadKey();
                    return;
                }
                else
                {
                    attempts++;
                    Console.WriteLine($"Невірний логін або пароль. Спроба {attempts} з {maxAttempts}.");
                }
            } while (attempts < maxAttempts);
            Console.WriteLine("Перевищено максимальну кількість спроб. Вихід з програми.");
            Exit();
        }

        static double GetUserInput(string text = "")
        {
            try
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(text);
                double choice = double.Parse(Console.ReadLine());
                Console.ResetColor();
                return choice;
            }
            catch (FormatException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Невірний формат вводу. Будь ласка, введіть число.");
                Console.ResetColor();
                return GetUserInput(text);
            }
        }

        public static void AskForProduct()
        {
            while (true)
            {
                Console.Write("Введіть назву продукта: ");
                string name = Console.ReadLine();
                double price = GetUserInput("Введіть ціну продукта");
                int quantity = (int)GetUserInput("Введіть кількість продукта");
                Console.Write("Введіть категорію продукта: ");
                string category = Console.ReadLine();
                products.Add(new Product(name, (int)price, quantity, category));

                Console.WriteLine("================================");
                Console.WriteLine("Чи хочете додати ще один продукт 1 - Yes, 0 - No");
                int choice = (int)GetUserInput();

                if (choice == 1)
                {
                    Console.Clear();
                }
                else if (choice == 0)
                {
                    Console.WriteLine("Ваші продукти:");
                    ShowProducts();
                    break;
                }
            }
        }

        static void MainMenu()
        {
            bool exit = true;
            while (exit)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("====================================");
                Console.WriteLine("===========ГОЛОВНЕ МЕНЮ=============");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Товари");
                Console.WriteLine("2. Статистика");
                Console.WriteLine("3. Оформити замовлення");
                Console.WriteLine("4. Акції та знижки");
                Console.WriteLine("5. Сервіс");
                Console.WriteLine("6. Вихід");
                Console.WriteLine("====================================");
                Console.ResetColor();

                double choice = GetUserInput("Введіть число від 1-6 ");
                switch (choice)
                {
                    case 1:
                        ProductsMenu();
                        break;
                    case 2:
                        ShowStatistic();
                        break;
                    case 3:
                          SellMeneger();
                        break;
                    case 4:
                          ShowdDiscounts();
                        break;
                    case 5:
                        ShowCustomerSupport();
                        break;
                    case 6:
                        exit = false;
                        Exit();
                        break;
                    default:
                        Console.WriteLine("Невірний вибір. Будь ласка, спробуйте ще раз.");
                        break;
                }
            }
        }
        static void ProductsMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========= Товари =========");
            Console.WriteLine("1. Додати товари");
            Console.WriteLine("2. Показати всі товари");
            Console.WriteLine("3. Пошук товару");
            Console.WriteLine("4. Видалити товар");
            Console.WriteLine("5. Сортування товарів");
            Console.WriteLine("6. Повернутись до головного меню");
            Console.WriteLine("================================");
            Console.ResetColor();
            double choice = GetUserInput("Введіть число від 1-6: ");
            switch (choice)
            {
                case 1:
                    AskForProduct();
                    break;
                case 2:
                    ShowProducts();
                    break;
                case 3:
                    SearchProduct();
                    break;
                case 4:
                    DeleteProduct();
                    break;
                case 5:
                    SortProduct();
                    break;
                case 6:
                    return;
                default:
                    Console.WriteLine("Невірний вибір.");
                    return;
            }
        }
        static void SearchProduct()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n============= Пошук =============");
            string query = Console.ReadLine();
            Console.WriteLine($"Шукаємо: {query}");
            bool found = false;

            Console.WriteLine("Результати:");
            foreach (var p in products)
            {
                if (p.Name.ToLower().Contains(query))
                {
                    p.ShowInfo();
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("Товар не знайдено.");
            }
            Stop();
            Console.ResetColor();
        }
        static void DeleteProduct()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n--- Видалення товару ---");
            ShowProducts();
            Console.WriteLine("================================");
            int idToDelete = (int)GetUserInput("Введіть ID товару для видалення: ");
            if (idToDelete <= 0 || idToDelete > products.Count)
            {
                Console.WriteLine("Невірний ID товару.");
                Stop();
                return;
            }
            products.RemoveAt(idToDelete);
            Console.WriteLine("Товар успішно видалено.");
            Stop();
            Console.ResetColor();
        }
        static void SortProduct()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n======= Сортування товарів =======");
            Console.WriteLine("1. За ціною");
            Console.WriteLine("2. За назвою");
            Console.WriteLine("===================================");
            double choice = GetUserInput("Введіть число від 1-2: ");
            switch (choice)
            {
                case 1:
                    SortByPrice();
                    break;
                case 2:
                    SortByName();
                    break;
                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
            Console.ResetColor();
            Console.WriteLine("Товари відсортовані.");
            ShowProducts();
        }
        static void SortByPrice()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n--- Сортування за ЦІНОЮ (Bubble Sort) ---");
            int n = products.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (products[j].Price > products[j + 1].Price)
                    {
                        Product temp = products[j];
                        products[j] = products[j + 1];
                        products[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("Список відсортовано від найдешевшого до найдорожчого!");
            Console.ResetColor();
        }
        static void SortByName()
        {
            Console.WriteLine("\n======= Сортування товарів за назвою =======");
            int n = products.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (String.Compare(products[j].Name, products[j + 1].Name) > 0)
                    {
                        Product temp = products[j];
                        products[j] = products[j + 1];
                        products[j + 1] = temp;
                    }
                }
            }
        }
        static void ShowProducts()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Всього товарів: {products.Count}");
            Console.WriteLine("========= Наші товари =========");

            Console.WriteLine(new string('=', 75));
            Console.WriteLine($"| {"ID",-3} | {"Назва",-20} | {"Категорія",-12} | {"Ціна",14} | {"К-сть",9} |");
            Console.WriteLine(new string('=', 75));
            foreach (var product in products)
            {
                product.ShowInfo();
            }
            Console.WriteLine(new string('=', 75));
            if (products.Count == 0)
            {
                Console.WriteLine("Список товарів порожній.");
            }
            Stop();
            Console.ResetColor();
        }
        static void ShowStatistic()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("========= Статистика =========");
            Console.WriteLine("1. Подивитися продукти");
            Console.WriteLine("2. Фінансовий звіт");
            Console.WriteLine("3. Повернутись до головного меню");
            Console.WriteLine("================================");
            double choice = GetUserInput("Введіть число від 1-3: ");
            switch (choice)
            {
                case 1:
                    ShowProducts();
                    break;
                case 2:
                    Financial();
                    break;
                case 3:
                    return;
                default:
                    Console.WriteLine("Невірний вибір.");
                    return;
            }
            Console.ResetColor();
        }

        static void Financial()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("========= Фінансовий звіт =========");

            if (products.Count == 0)
            {
                Console.WriteLine("Дані відсутні.");
                return;
            }

            Console.Clear();
            int totalSum = 0;
            int totalQuantity = 0;
            double maxPrice = double.MinValue;
            double minPrice = double.MaxValue;
            int expensiveItemsCount = 0;

            for (int i = 0; i < products.Count; i++)
            {
                totalSum += products[i].Price * products[i].Quantity;
                totalQuantity += products[i].Quantity;
                if (products[i].Price > maxPrice)
                {
                    maxPrice = products[i].Price;
                }
                if (products[i].Price < minPrice)
                {
                    minPrice = products[i].Price;
                }
                if (products[i].Price > 50000)
                {
                    expensiveItemsCount++;
                }
            }
            double averagePrice = (double)totalSum / totalQuantity;

            Console.WriteLine($"Загальна вартість складу: {totalSum}$");
            Console.WriteLine($"Загальна кількість товарів: {totalQuantity}");
            Console.WriteLine($"Середня ціна товару: {averagePrice:F2}$");
            Console.WriteLine($"Найдорожчий товар: {maxPrice}$");
            Console.WriteLine($"Найдешевший товар: {minPrice}$");
            Console.WriteLine($"Кількість дорогих товарів (>50000$): {expensiveItemsCount}");

            Console.ResetColor();
            Stop();
        }

    static void ShowdDiscounts()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("====================================");
        Console.WriteLine("==========АКЦІЇ ТА ЗНИЖКИ===========");
        Console.WriteLine("====================================");
        Console.WriteLine("1.Знижка - 10 % на заміну масла");
        Console.WriteLine("2.Купи версію RS — отримай комплект шин у подарунок");
        Console.WriteLine("3.Акція Чорна П’ятниця — до - 30");
        Console.WriteLine("4.Розпродаж лед ламп");
        Console.WriteLine("5.Назад до головного меню");
        Console.WriteLine("====================================");
        Console.ResetColor();
        double choice = GetUserInput("Введіть число від 1-5: ");

        switch (choice)
            {
                case 1:
                    Console.WriteLine("Функція в розробці...");
                    Stop();
                    break;
                case 2:
                    Console.WriteLine("Функція в розробці...");
                    Stop();
                    break;
                case 3:
                    Console.WriteLine("Функція в розробці...");
                    Stop();
                    break;
                case 4:
                    Console.WriteLine("Функція в розробці...");
                    Stop();
                    break;
                case 5:
                    break;
                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }

        static void ShowCustomerSupport()
        {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("---------СЕРВІС---------");
        Console.WriteLine("Телефон: +380 66 593 65 80");
        Console.WriteLine("Електронна пошта: c.fenov.ivan@student.uzhnu.edu.ua");
        Console.WriteLine("---------------------------");
        Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутись...");
            Console.ReadKey();
        }
        static void Stop()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутись...");
            Console.ReadKey();
        }
        static void Exit()
        {
            Console.WriteLine("Вихід з програми. До побачення!");
            Console.ReadKey();
            Environment.Exit(1);
        }

        static void SellMeneger()
        {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("-Автосалон AUDI-");
        Console.ForegroundColor = ConsoleColor.White;
        int s5 = 45000;
        int s6 = 60000;
        int s7 = 70000;
        int Q5 = 75000;
        int Q8 = 90000;

        Console.WriteLine("Audi S5 - 45000$");
        Console.WriteLine("Audi S6 - 60000$");
        Console.WriteLine("Audi S7 - 70000$");
        Console.WriteLine("Audi Q5 - 75000$");
        Console.WriteLine("Audi Q8 - 90000$");

        Console.ForegroundColor = ConsoleColor.Yellow;

        Console.Write("Введіть кількість Audi S5:");
        int numberS5 = int.Parse(Console.ReadLine());
        Console.Write("Введіть кількість Audi S6:");
        int numberS6 = int.Parse(Console.ReadLine());
        Console.Write("Введіть кількість Audi S7:");
        int numberS7 = int.Parse(Console.ReadLine());
        Console.Write("Введіть кількість Audi Q5:");
        int numberQ5 = int.Parse(Console.ReadLine());
        Console.Write("Введіть кількість Audi Q8:");
        int numberQ8 = int.Parse(Console.ReadLine());

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Red;
        int all = s5 * numberS5 + s6 * numberS6 + s7 * numberS7 + Q5 * numberQ5 + Q8 * numberQ8;
        Console.WriteLine("Загальеа сумма: " + all + "$");

        int skidka;
        if (all >= 10000)
        {
            skidka = 20;
        }
        else if (all >= 6000)
        {
            skidka = 15;
        }
        else if (all >= 3000)
        {
            skidka = 10;
        }
        else
        {
            skidka = 0;
        }


        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\nВаша знижка: {skidka}%");
        Console.ResetColor();
        double discountAmount = all * (skidka / 100.0);

        double finalPrice = all - discountAmount;
        finalPrice = Math.Round(finalPrice, 2);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\nЦіна зі знижкою: {finalPrice} $");
        Console.ResetColor();


        double korin = Math.Sqrt(all);
        Console.WriteLine($"Квадратний корінь з {all}$ = {korin}");





        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("-Кількість покупок-");
        Console.WriteLine("Загальна кількість Audi S5:" + numberS5);
        Console.WriteLine("Загальна кількість Audi S6:" + numberS6);
        Console.WriteLine("Загальна кількість Audi S7:" + numberS7);
        Console.WriteLine("Загальна кількість Audi Q5:" + numberQ5);
        Console.WriteLine("Загальна кількість Audi Q8:" + numberQ8);

        Console.ForegroundColor = ConsoleColor.DarkGray;
    }
    }

