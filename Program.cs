using InventoryManagementSystem.Services;

InventoryManager Inventory = new InventoryManager();
Inventory.LoadFromFile();

while (true)
{
    Console.WriteLine("\n--- СИСТЕМА ЗА УПРАВЛЕНИЕ НА СКЛАД ---");
    Console.WriteLine("1. Добави продукт");
    Console.WriteLine("2. Премахни продукт");
    Console.WriteLine("3. Покажи инвентар");
    Console.WriteLine("4. Изход");
    Console.Write("Избери опция: ");

    string choice = Console.ReadLine();

    switch(choice)
    {
        case "1":
            Console.WriteLine("Въведете име на продукта:");
            string productName = Console.ReadLine();

            Console.WriteLine("Въведете описание на продукта:");
            string productDescription = Console.ReadLine();

            Console.WriteLine("Въведете количество на продукта:");
            int productQuantity = int.Parse(Console.ReadLine());

            Console.WriteLine("Въведете цена на продукта:");
            decimal productPrice = decimal.Parse(Console.ReadLine());

            Inventory.AddProduct(productName, productDescription, productQuantity, productPrice);
            Inventory.SaveToFile();
            break;

        case "2":
            Console.WriteLine("Въведете ID на продукта, когото желаете да премахнете.");
            int productId = int.Parse(Console.ReadLine());
            Inventory.RemoveProduct(productId);
            Inventory.SaveToFile();
            break;

        case "3":
            Inventory.DisplayInventory();
            break;

        case "4":
            return;

        default:
            Console.WriteLine("Невалидна опция");
            break;
    }
}