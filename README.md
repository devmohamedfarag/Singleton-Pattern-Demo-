# Singleton Pattern Demo – Currency Converter

This project is a simple **C# console application** that demonstrates the **Singleton Design Pattern** using a currency converter example.

The main idea is to ensure that **only one instance** of the `CurrencyConverter` class exists throughout the application’s lifetime.  
This is useful when loading configuration data, caching, connecting to DB, logging, or anytime initialization is expensive.

---

## Features

- Implements the **Singleton Design Pattern** (Thread-safe version).
- Loads exchange rates **once** when the application starts.
- Converts amounts between multiple currencies.
- Demonstrates real use cases of Singleton (caching + expensive initialization).
- Uses **.NET 8** and modern C# features.

---

## How the Singleton Works

```csharp
private static Object _lock = new();
private static CurrencyConverter _instance;

public static CurrencyConverter Instance
{
    get
    {
        lock (_lock)
        {
            if (_instance == null)
                _instance = new();
        }
        return _instance;
    }
}
```
### Ensures:
- Only one instance is created.
- Thread safety using lock.
- Lazy initialization (instance created when needed).
- Private constructor prevents external instantiation.

---

## Running the Project

1. **Clone the repository:**
   ```bash
    https://github.com/devmohamedfarag/Singleton-Pattern-Demo-.git
2. Open the solution in Visual Studio or VS Code.
3. Run the application:
   ```bash
   dotnet run

