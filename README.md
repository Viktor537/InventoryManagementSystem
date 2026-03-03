Inventory Management System (Bulgarian Edition)
A lightweight C# Console Application designed for efficient stock management with persistent data storage.

Note: The user interface of this application is in Bulgarian.

Key Features
* Inventory Control: Easily add, view, and delete items from your stock.
* JSON Persistence: Uses a local JSON file to ensure all your data is saved and retrieved automatically when the app restarts.
* Smart ID Logic: Implemented a unique ID system that automatically recalibrates based on existing data to prevent ID duplication.
* Input Validation: Basic checks to ensure quantities and prices are valid numbers.

Technical Stack

Language: C# (.NET)
* Storage: JSON Serialization (System.Text.Json / Newtonsoft.Json)
* Concepts: Object-Oriented Programming (OOP), File I/O, Static Members, and List Management.

How it Works
1. Startup: The app reads the products.json file and calculates the next available ID.
2. Management: Users can interact with a simple text-based menu to manage their inventory.
3. Save: Every change is synchronized with the JSON file, making the app "crash-proof" for data loss.
