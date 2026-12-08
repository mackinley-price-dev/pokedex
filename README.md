# Pokédex Desktop Application (C# / .NET / REST API)

An interactive Pokédex desktop application built in C# and .NET Windows Forms that consumes live data from **PokeAPI**. Engineered with asynchronous REST API requests, JSON deserialization (`Newtonsoft.Json`), and object-oriented data models.

## Key Features
* **REST API & JSON Deserialization:** Fetches live Pokémon data from **PokeAPI** and deserializes JSON payloads into strongly-typed C# objects using `Newtonsoft.Json`.
* **Object-Oriented Data Architecture:** Encapsulates entity properties in `Pokemon.cs` and manages collection state, caching, and lookups through `AllPokemon.cs`.
* **Interactive Search & Filtering:** Allows users to search, filter, and inspect detailed stats, types, and sprites dynamically through an event-driven UI.

## Tech Stack
* **Language:** C#
* **Framework:** .NET (Windows Forms)
* **API & Libraries:** PokeAPI (REST), Newtonsoft.Json (NuGet)
* **IDE:** Visual Studio

## How to Run
1. Clone the repository:
   ```bash
   git clone https://github.com
   ```
2. Open `Pokedex.slnx` in **Visual Studio 2022+**.
3. Restore NuGet packages (`Newtonsoft.Json`) if prompted, then press **F5** to build and run.
