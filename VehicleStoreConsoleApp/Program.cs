using System;
using System.Collections.Generic;
using VehicleClassLibrary.Models; // Keep this for VehicleModel
using VehicleClassLibrary; // Removed .BusinessLogicLayer

Console.WriteLine("🚗 Welcome to the Vehicle Store!");

// Main control loop
ControlLoop();

static void ControlLoop()
{
    StoreLogic storeLogic = new StoreLogic();
    int choice = -1;

    while (choice != 0)
    {
        choice = ReadChoice();

        switch (choice)
        {
            case 0:
                Console.WriteLine("Exiting... Thank you!");
                break;

            case 1:
                Console.WriteLine("\n--- Inventory ---");
                foreach (var v in storeLogic.Inventory) // Changed from GetInventoryList()
                    Console.WriteLine(v);
                break;

            case 2:
                Console.WriteLine("\n--- Shopping Cart ---");
                foreach (var v in storeLogic.Cart) // Changed from GetCartList()
                    Console.WriteLine(v);
                break;

            case 3:
                Console.Write("Enter Vehicle ID: ");
                int id = SafeInt();
                Console.Write("Enter Make: ");
                string make = Console.ReadLine() ?? "";
                Console.Write("Enter Model: ");
                string model = Console.ReadLine() ?? "";
                Console.Write("Enter Year: ");
                int year = SafeInt();
                Console.Write("Enter Price: ");
                decimal price = SafeDecimal();
                Console.Write("Enter Number of Wheels: ");
                int numWheels = SafeInt();
                Console.Write("Enter Color: ");
                string color = Console.ReadLine() ?? "";
                Console.Write("Is the vehicle new? (y/n): ");
                bool isNew = Console.ReadLine()?.ToLower() == "y";

                var newVehicle = new VehicleModel(id, make, model, year, price, numWheels, color, isNew);
                storeLogic.AddVehicleToInventory(newVehicle);
                Console.WriteLine("✅ Vehicle added successfully!");
                break;

            case 4:
                Console.Write("Enter Vehicle ID to add to cart: ");
                int addId = SafeInt();
                storeLogic.AddVehicleToCart(addId);
                break;

            case 5:
                decimal total = storeLogic.Checkout();
                Console.WriteLine($"🧾 Checkout complete. Total: ${total}");
                break;

            default:
                Console.WriteLine("❌ Invalid option, please try again.");
                break;
        }
    }
}

static int ReadChoice()
{
    Console.WriteLine("\n--- MENU ---");
    Console.WriteLine("1. Show Inventory");
    Console.WriteLine("2. Show Cart");
    Console.WriteLine("3. Add Vehicle");
    Console.WriteLine("4. Add Vehicle to Cart");
    Console.WriteLine("5. Checkout");
    Console.WriteLine("0. Exit");
    Console.Write("Enter your choice: ");
    return SafeInt();
}

// --- Safe parsing methods ---
static int SafeInt()
{
    while (true)
    {
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int result))
            return result;
        Console.Write("Invalid number, try again: ");
    }
}

static decimal SafeDecimal()
{
    while (true)
    {
        string? input = Console.ReadLine();
        if (decimal.TryParse(input, out decimal result))
            return result;
        Console.Write("Invalid decimal, try again: ");
    }
}
