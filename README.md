# Jewellery Investment Shop

A website for buying jewellery, pawning items and making investments.

## Features
- Product catalogue, shopping cart and card checkout with Stripe
- Pawn requests for bags, jewellery and watches, with email updates
- Investment pages and calculators
- Points system
- Separate admin roles for products, investments, pawning and accounts
- Google sign-in
- Live sensor dashboard using SignalR and Azure IoT Hub

## Tools used
C#, ASP.NET Core 7 MVC, Entity Framework Core, SQL Server, Stripe, SignalR, Azure IoT Hub, Bootstrap

## How to run it
1. Install the .NET 7 SDK and SQL Server Express.
2. Run `database/schema.sql` to create the database. Change the two file paths near the top if your SQL Server is installed somewhere else.
3. Copy `appsettings.example.json`, name the copy `appsettings.json`, and fill in your own details.
4. Check that the database connection in `Models/EliteDbContext.cs` matches yours.
5. Replace the other `YOUR_...` placeholders in the `Controllers`, `Views`, `Services` and `Areas` folders. Payments, emails, gold prices and the sensor dashboard need them.
6. In `Controllers/CheckoutController.cs`, change the path to `PurConfirm.html` to where the project is on your computer.
7. Run `dotnet run`.

The first run creates sample accounts. They are listed in `Program.cs`.

## About
Made in August 2023.
