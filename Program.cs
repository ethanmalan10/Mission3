using System;
using System.Collections.Generic;

namespace FoodBankInventory
{
    class Program
    {
        // List to store all food items
        static List<FoodItem> inventory = new List<FoodItem>();

        static void Main(string[] args)
        {
            Console.WriteLine("Food Bank Inventory System");
            Console.WriteLine();

            bool running = true;

            while (running)
            {
                // Display menu
                Console.WriteLine("MENU:");
                Console.WriteLine("1. Add Food Item");
                Console.WriteLine("2. Delete Food Item");
                Console.WriteLine("3. Print List of Current Food Items");
                Console.WriteLine("4. Exit the Program");
                Console.Write("Enter your choice: ");
                
                string choice = Console.ReadLine();

                // Handle user choice
                if (choice == "1")
                {
                    AddFoodItem();
                }
                else if (choice == "2")
                {
                    DeleteFoodItem();
                }
                else if (choice == "3")
                {
                    PrintInventory();
                }
                else if (choice == "4")
                {
                    Console.WriteLine("Thank you for using the Food Bank Inventory System!");
                    running = false;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.");
                    Console.WriteLine();
                }
            }
        }

        // Add a new food item to inventory
        static void AddFoodItem()
        {
            Console.WriteLine();
            Console.WriteLine("ADD FOOD ITEM");
            
            // Get food name
            Console.Write("Enter food name: ");
            string name = Console.ReadLine();

            // Get category
            Console.Write("Enter category: ");
            string category = Console.ReadLine();

            // Get quantity
            Console.Write("Enter quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            // Check if quantity is valid
            if (quantity <= 0)
            {
                Console.WriteLine("Error: Quantity must be greater than 0.");
                Console.WriteLine();
                return;
            }

            // Get expiration date
            Console.Write("Enter expiration date (MM/DD/YYYY): ");
            DateTime expirationDate = DateTime.Parse(Console.ReadLine());

            // Create and add the food item
            FoodItem newItem = new FoodItem(name, category, quantity, expirationDate);
            inventory.Add(newItem);

            Console.WriteLine("Food item added successfully!");
            Console.WriteLine();
        }

        // Delete a food item from inventory
        static void DeleteFoodItem()
        {
            Console.WriteLine();
            Console.WriteLine("DELETE FOOD ITEM");

            if (inventory.Count == 0)
            {
                Console.WriteLine("Inventory is empty. Nothing to delete.");
                Console.WriteLine();
                return;
            }

            // Display current inventory
            Console.WriteLine("Current Inventory:");
            for (int i = 0; i < inventory.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + inventory[i].Name);
            }

            // Get user selection
            Console.Write("Enter the number of the item to delete: ");
            int selection = int.Parse(Console.ReadLine());

            // Check if selection is valid
            if (selection < 1 || selection > inventory.Count)
            {
                Console.WriteLine("Error: Invalid selection.");
                Console.WriteLine();
                return;
            }

            // Remove the item
            inventory.RemoveAt(selection - 1);
            Console.WriteLine("Item deleted successfully!");
            Console.WriteLine();
        }

        // Print all food items in inventory
        static void PrintInventory()
        {
            Console.WriteLine();
            Console.WriteLine("CURRENT INVENTORY");

            if (inventory.Count == 0)
            {
                Console.WriteLine("Inventory is empty.");
                Console.WriteLine();
                return;
            }

            // Print each item
            for (int i = 0; i < inventory.Count; i++)
            {
                Console.WriteLine(inventory[i]);
            }
            Console.WriteLine();
        }
    }
}