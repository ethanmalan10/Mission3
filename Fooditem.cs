using System;

namespace FoodBankInventory
{
    public class FoodItem
    {
        // Properties for the food item
        public string Name;
        public string Category;
        public int Quantity;
        public DateTime ExpirationDate;

        // Constructor to initialize a food item
        public FoodItem(string name, string category, int quantity, DateTime expirationDate)
        {
            Name = name;
            Category = category;
            Quantity = quantity;
            ExpirationDate = expirationDate;
        }

        // Method to display food item information
        public override string ToString()
        {
            return Name + " - " + Category + " - Quantity: " + Quantity + " - Expires: " + ExpirationDate.ToShortDateString();
        }
    }
}