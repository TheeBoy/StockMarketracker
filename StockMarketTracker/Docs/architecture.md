# Stock Market Tracker – System Architecture

## 1. Overview
The Stock Market Tracker follows a layered architecture that separates the user interface, business logic, and data access.  
This design improves maintainability, scalability, and code readability.

## 2. Architectural Pattern
The application uses the **MVVM (Model-View-ViewModel)** architecture pattern.

### Key Benefits:
- Separation of concerns
- Easier testing and debugging
- Better code organization

## 3. System Components

### 3.1 View (UI Layer)
- Responsible for displaying data to the user
- Built using WPF / Windows Forms
- Contains buttons, text fields, and data displays
- Communicates with the ViewModel through data binding

### 3.2 ViewModel (Logic Layer)
- Acts as a bridge between the View and the Model
- Handles user input and application logic
- Fetches stock data from services
- Processes data before sending it to the View

### 3.3 Model (Data Layer)
- Represents stock market data structures
- Includes properties such as:
  - Stock Symbol
  - Company Name
  - Current Price
  - Daily Change
  - Historical Prices

### 3.4 Services
- Handles communication with external stock market APIs
- Sends HTTP requests and receives JSON data
- Converts API responses into usable model objects

### 3.5 Data Storage
- Stores selected or historical stock data locally
- Can be implemented using:
  - Local files
  - SQLite
  - SQL Server (optional for future upgrades)

## 4. Data Flow
1. The user enters a stock symbol in the UI.
2. The View sends the request to the ViewModel.
3. The ViewModel requests data from the Stock API Service.
4. The Service retrieves data from the external API.
5. The ViewModel processes the data.
6. The View updates and displays the stock information.

## 5. Technology Stack
- Programming Language: C#
- Framework: .NET
- IDE: Visual Studio
- Architecture Pattern: MVVM
- API: Third-party stock market API
- Data Format: JSON

## 6. Future Enhancements
- User authentication
- Watchlist functionality
- Graphical stock trend charts
- Notifications for price changes
- Integration with multiple stock exchanges
