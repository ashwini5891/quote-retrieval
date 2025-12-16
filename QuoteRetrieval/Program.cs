using System;

// Program header
Console.WriteLine("╔════════════════════════════════════════╗");
Console.WriteLine("║   Nationwide Quote Retrieval System    ║");
Console.WriteLine("╚════════════════════════════════════════╝");
Console.WriteLine();

// Collect user information
Console.Write("Please enter your name: ");
string? customerName = Console.ReadLine();

Console.Write("Please enter your postcode: ");
string? postcode = Console.ReadLine();

// Display results
Console.WriteLine();
Console.WriteLine($"Welcome, {customerName}!");
Console.WriteLine($"Searching for quotes registered to {postcode}...");
Console.WriteLine();
Console.WriteLine("Press any key to exit...");
Console.ReadKey();