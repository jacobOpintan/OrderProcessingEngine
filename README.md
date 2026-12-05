# Order Processing Engine

## 1. Project Overview

The Order Processing Engine is a C# console application that reads customer and order information from JSON files, validates the data, calculates order totals using different pricing rules, and generates sales reports.

The application demonstrates object-oriented programming, file handling, JSON deserialization, LINQ queries, exception handling, and automated unit testing.

## 2. Features

- Load customer and order information from JSON files.
- Validate customer and order data.
- Detect duplicate IDs and invalid references.
- Calculate order subtotals and final totals.
- Apply bulk purchase discounts.
- Apply VIP customer discounts.
- Generate top-customer sales reports.
- Generate daily sales reports.
- Calculate overall revenue and order counts.
- Export sales reports to a text file.
- Automated unit tests using xUnit.

## 3. Technology Stack

- C#
- .NET 9
- JSON
- LINQ
- xUnit
- Git and GitHub

## 4. Project Structure

```text
OrderProcessingEngine/
├── src/
│   └── OrderProcessingEngine/
│       ├── Data/
│       │   ├── customers.json
│       │   └── orders.json
│       ├── Models/
│       ├── Services/
│       ├── Reports/
│       │   └── sales-report.txt
│       └── Program.cs
├── tests/
│   └── OrderProcessingEngine.Tests/
├── OrderProcessingEngine.sln
└── README.md
```

### Architecture

The application separates responsibilities into models and services.

- **Models:** Represent customers, orders, order items, pricing breakdowns, and report data.
- **JsonDataService:** Loads customer and order information from JSON files.
- **OrderValidationService:** Checks the loaded data for invalid values, missing references, and duplicate IDs.
- **PricingService:** Calculates order subtotals and applies discounts.
- **ReportingService:** Uses LINQ to generate customer and daily sales reports.
- **ReportExportService:** Exports the generated reports to a text file.
- **Program.cs:** Coordinates the application workflow.

## 5. Pricing Rules

The application implements the following pricing rules:

| Rule | Description |
|---|---|
| Bulk discount | 10% discount when the order subtotal is GH₵5,000 or more. |
| VIP discount | 5% discount for VIP customers. |

Both discounts are calculated against the original subtotal and added together.

**Example:**

For a VIP customer placing an order worth GH₵6,000:

- Subtotal: GH₵6,000
- Bulk discount: GH₵600
- VIP discount: GH₵300
- Final total: GH₵5,100

## 6. Reporting

The application uses LINQ to generate:

- **Top customers:** Groups processed orders by customer, calculates total spending, and ranks customers by spending.
- **Sales per day:** Groups orders by date and calculates daily sales.
- **Overall summary:** Calculates total revenue and the number of processed orders.

Reports are displayed in the console and exported to:

`src/OrderProcessingEngine/Reports/sales-report.txt`

## 7. Getting Started

### Prerequisites

- .NET 9 SDK
- Visual Studio Code or another C# compatible IDE
- Git

### Clone the repository

```bash
git clone https://github.com/jacobOpintan/OrderProcessingEngine.git
cd OrderProcessingEngine
```

### Build the application

```bash
dotnet build
```

### Run the application

```bash
dotnet run --project src/OrderProcessingEngine
```

### Run automated tests

```bash
dotnet test
```

## 8. Assumptions

- Customer IDs and order IDs must be unique.
- Every order must reference an existing customer.
- Orders must contain at least one valid item.
- Product quantities and unit prices must be greater than zero.
- Bulk discounts apply when the subtotal is at least GH₵5,000.
- VIP discounts apply to customers marked as VIP.
- Discounts are calculated independently against the original subtotal.

## 9. Known Limitations

- Data is loaded from local JSON files rather than a database.
- Pricing rules are currently fixed in the application.
- The application is designed as a console application and does not provide a graphical user interface.
- The report is exported as a plain-text file.

## 10. Testing

The application includes automated unit tests covering:

- Pricing calculations and discount rules.
- Customer and daily sales reporting.
- Report file generation.
- Customer and order validation.
- Invalid and missing data scenarios.

Run the tests using:

```bash
dotnet test
```

## 11. Future Improvements

Possible enhancements include:

- Configurable pricing rules.
- Support for additional report formats such as CSV.
- More comprehensive email validation.
- Database persistence.
- A graphical user interface or REST API.
