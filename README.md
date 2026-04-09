FirstBank ATM Simulator

A console-based ATM application built in C# to simulate backend banking logic, secure sessions, and in-memory data handling.

Features

1. Architecture: Uses Models, Services, and Repositories to separate business logic from data access.
2. Interfaces: Implements `IAccountRepository` to manage data contracts.
3. Authentication: Handles user login, PIN validation, and active sessions.
4. State Management: In-memory tracking of account balances and physical ATM cash reserves using LINQ.
5. Transactions: Processes and logs withdrawals, deposits, and account transfers.
6. Console UI: Custom FirstBank blue-and-white terminal styling with color-coded feedback.

Tech Stack

1. C# / .NET 8
2. Object-Oriented Programming (OOP)

How to Run

1. Clone the repository:
   ```bash
   git clone [https://github.com/MereEmeka/FirstBank-ATM-Simulator.git](https://github.com/MereEmeka/FirstBank-ATM-Simulator.git)
2. Go to the Project Directory
   ```bash
   cd "FirstBank-ATM-Simulator/FirstBank.ATM"
3. Run the Application
   ```bash
   dotnet run

--- LIVE DEMONSTRATION ---
![ATM Simulator Demo](https://github.com/user-attachments/assets/21fd9898-cd6a-421f-be9b-fde7086ba9c6)



