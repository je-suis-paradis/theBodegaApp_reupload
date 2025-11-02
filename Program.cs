using System;
namespace theBodegaApp
{
    class Program
    {
        static void Main(string[] args)
        {
            StoreManager storeManager = new StoreManager();

            storeManager.InitializeProducts();

            storeManager.InitializeCustomers();

            bool exitProgram = false;

            while (!exitProgram)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("====================================");
                Console.WriteLine("= WELCOME! THIS IS THE BODEGA APP! =");
                Console.WriteLine("====================================");
                Console.WriteLine("    - How may we help you today?");
                Console.ResetColor();
                Console.WriteLine("1. Login to your account");
                Console.WriteLine("2. Register and create new account");
                Console.WriteLine("3. Exit");
                Console.Write("\nPlease choose (1-3): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        LoginUser(storeManager);
                        break;
                    case "2":
                        RegisterUser(storeManager);
                        break;
                    case "3":
                        exitProgram = true;
                        Console.WriteLine("Thank you. Have a nice day");
                        break;
                    default:
                        Console.WriteLine("Invalid input. Press any key to try again.");
                        Console.ReadKey();
                        break;

                }

            }

        }
        // logga in, återkommande kund
        static void LoginUser(StoreManager storeManager)
        {
            Console.Clear();
            Console.WriteLine("==== Login ====");
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.Write("Enter your password: ");
            string password = Console.ReadLine();

            try
            {
                Customer loggedInCustomer = storeManager.LoginCustomer(name, password);

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                if (loggedInCustomer.Basket.Count > 0)
                {
                    Console.WriteLine($"Welcome back, {loggedInCustomer}! Would you like to proceed with a current basket or start over?");
                }
                else
                {
                    Console.WriteLine($"Welcome back {loggedInCustomer}! Nice to see you agin.");
                }
                Console.ResetColor();
                Console.WriteLine("Press any key to enter the Bodega...");
                Console.ReadKey();

                ShowAccountMenu(storeManager, loggedInCustomer);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Login failed: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        // skapa konto, ny kund
        static void RegisterUser(StoreManager storeManager)
        {
            Console.Clear();
            Console.WriteLine("=== Register New Account ===");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.Write("Enter a password: ");
            string password = Console.ReadLine();

            try
            {

                Customer newCustomer = storeManager.RegisterCustomer(name, password);

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Your account has been created. Welcome to the Bodega, {newCustomer.Name}!");
                Console.ResetColor();
                Console.WriteLine("Press any key to embark on your shopping experience...");
                Console.ReadKey();

                ShowAccountMenu(storeManager, newCustomer);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Registration failed: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
        static void ShowAccountMenu(StoreManager storeManager, Customer customer)
        {
            bool exitAccount = false;

            while (!exitAccount && storeManager.CurrentCustomer != null)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"=== Hello, {customer.Name}! how can we make your day more special? ===");
                Console.ResetColor();
                Console.WriteLine("1. Do some shopping");
                Console.WriteLine("2. View or Clear current basket");
                Console.WriteLine("3. Checkout");
                Console.WriteLine("4. Logout");
                Console.Write("\nPlease choose (1-4): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowProductMenu(storeManager);
                        break;
                    case "2":
                        ShowBasketMenu(storeManager);
                        break;
                    case "3":
                        Checkout(storeManager);
                        break;
                    case "4":

                        storeManager.LogoutCustomer();
                        exitAccount = true;
                        Console.WriteLine("You were logged out. Cuz' cool kids keep it cool...");
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to try again.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // browse:a och känn in menyn
        static void ShowProductMenu(StoreManager storeManager)
        {
            bool exitProductMenu = false;

            while (!exitProductMenu)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("=== the Bodega Menu of Classics ===");
                Console.ResetColor();
                Console.WriteLine("1. Food");
                Console.WriteLine("2. Soda");
                Console.WriteLine("3. Sweets");
                Console.WriteLine("4. Back to main menu");
                Console.Write("\nPlease choose a category: ");

                string categoryChoice = Console.ReadLine();

                switch (categoryChoice)
                {
                    case "1": // Food
                        ShowFoodMenu(storeManager);
                        break;
                    case "2": // Soda
                        ShowSodaMenu(storeManager);
                        break;
                    case "3": // Sweets
                        ShowSweetsMenu(storeManager);
                        break;
                    case "4":
                        exitProductMenu = true;
                        break;
                    default:
                        Console.WriteLine("That's not an option. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // introducerar olika mat
        static void ShowFoodMenu(StoreManager storeManager)
        {
            Console.Clear();
            Console.WriteLine("=== Food Menu ===");

            List<Product> foodProducts = storeManager.GetProductsByCategory("Food");

            for (int i = 0; i < foodProducts.Count; i++)
            {
                Product product = foodProducts[i];
                Console.WriteLine($"{i + 1}. {product.Name} - {product.Description} - ${product.Price}");
            }

            Console.WriteLine($"{foodProducts.Count + 1}. Back");
            Console.Write("\nSelect a product to add to your basket (or select Back): ");

            if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= foodProducts.Count)
            {
                Product selectedProduct = foodProducts[choice - 1];
                storeManager.AddToBasket(selectedProduct);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"You added {selectedProduct.Name} to your basket!");
                Console.ResetColor();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        // dryckesmeny
        static void ShowSodaMenu(StoreManager storeManager)
        {
            Console.Clear();
            Console.WriteLine("=== Soda Menu ===");

            List<Product> sodaProducts = storeManager.GetProductsByCategory("Soda");

            for (int i = 0; i < sodaProducts.Count; i++)
            {
                Product product = sodaProducts[i];
                Console.WriteLine($"{i + 1}. {product.Name} - {product.Description} - ${product.Price}");
            }

            Console.WriteLine($"{sodaProducts.Count + 1}. Back");
            Console.Write("\nSelect a product to add to your basket (or select Back): ");

            if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= sodaProducts.Count)
            {

                Product selectedProduct = sodaProducts[choice - 1];
                storeManager.AddToBasket(selectedProduct);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"You added {selectedProduct.Name} to your basket!");
                Console.ResetColor();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        // efterrätt 
        static void ShowSweetsMenu(StoreManager storeManager)
        {
            Console.Clear();
            Console.WriteLine("=== Sweets Menu ===");

            List<Product> sweetsProducts = storeManager.GetProductsByCategory("Sweets");

            for (int i = 0; i < sweetsProducts.Count; i++)
            {
                Product product = sweetsProducts[i];
                Console.WriteLine($"{i + 1}. {product.Name} - {product.Description} - ${product.Price}");
            }

            Console.WriteLine($"{sweetsProducts.Count + 1}. Back");
            Console.Write("\nSelect a product to add to your basket (or select Back): ");

            if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= sweetsProducts.Count)
            {
                Product selectedProduct = sweetsProducts[choice - 1];
                storeManager.AddToBasket(selectedProduct);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"You added{selectedProduct.Name} to your basket!");
                Console.ResetColor();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
        // Metod  som visar allt i korgen före checkout

        static void ShowBasketMenu(StoreManager storeManager)
        {
            bool exitBasketMenu = false;

            while (!exitBasketMenu)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("=== Your Basket ===");
                Console.ResetColor();


                if (storeManager.CurrentCustomer.Basket.Count == 0)
                {
                    Console.WriteLine("Your basket is currently empty!");
                }
                else
                {
                    List<StoreManager.BasketItem> basketSummary = storeManager.GetBasketSummary();
                    decimal total = 0;

                    foreach (StoreManager.BasketItem item in basketSummary)
                    {
                        total += item.ItemTotal;

                        Console.WriteLine($"{item.Product.Name} - ${item.Product.Price} x {item.Quantity} = ${item.ItemTotal}");
                    }

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\nTotal: ${total}");
                    Console.ResetColor();
                }

                Console.WriteLine("\n1. Empty basket");
                Console.WriteLine("2. Back to main menu");
                Console.Write("\nPlease choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":

                        if (storeManager.CurrentCustomer.Basket.Count > 0)
                        {
                            Console.Write("Are you sure you want to empty your basket? (Y/N): ");
                            string confirm = Console.ReadLine().ToUpper();

                            if (confirm == "Y")
                            {
                                storeManager.ClearBasket();
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("Your basket was emptied.");
                                Console.ResetColor();
                                Console.WriteLine("Press any key to continue...");
                                Console.ReadKey();
                            }
                        }
                        else
                        {
                            Console.WriteLine("Your basket is already empty. Press any key to continue...");
                            Console.ReadKey();
                        }
                        break;
                    case "2":
                        exitBasketMenu = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to try again.");
                        Console.ReadKey();
                        break;
                }
            }
            
        }

        static void Checkout(StoreManager storeManager)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== Checkout ===");
            Console.ResetColor();

            // Check if the basket is empty
            if (storeManager.CurrentCustomer.Basket.Count == 0)
            {
                Console.WriteLine("Your basket is empty! Nothing to checkout.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }

            // Display the basket summary again for confirmation
            List<StoreManager.BasketItem> basketSummary = storeManager.GetBasketSummary();
            decimal total = 0;

            foreach (var item in basketSummary)
            {
                total += item.ItemTotal;
                Console.WriteLine($"{item.Product.Name} - ${item.Product.Price} x {item.Quantity} = ${item.ItemTotal}");
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nTotal: ${total}");
            Console.ResetColor();

            // betalval
            Console.WriteLine("\nHow would you like to pay?");
            Console.WriteLine("1. Cash (Insert money into disk drive)");
            Console.WriteLine("2. Digital Wallet");
            Console.WriteLine("3. Put it on Larry the Librarian's tab");
            Console.WriteLine("4. Cancel and go back");
            Console.Write("\nPlease choose a payment method: ");

            string paymentChoice = Console.ReadLine();

            switch (paymentChoice)
            {
                case "1":
                case "2":
                case "3":
                    // Process the payment
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nPayment processed successfully!");
                    Console.WriteLine("Thank you for your purchase!");
                    Console.ResetColor();

                    // Clear the basket after successful checkout
                    storeManager.ClearBasket();

                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    break;
                case "4":
                    Console.WriteLine("Checkout cancelled. Press any key to continue...");
                    Console.ReadKey();
                    break;
                default:
                    Console.WriteLine("Invalid option. Checkout cancelled. Press any key to continue...");
                    Console.ReadKey();
                    break;
            }
        }
    }
}