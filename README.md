SmartEnum.Humanizer
  
  SmartEnum.Humanizer is a lightweight extension for the SmartEnum library. It provides a simple way to convert SmartEnum names into human-readable strings.

🚀 Key Features
Zero Configuration: Works out of the box with your existing SmartEnums.

Intuitive Formatting: Automatically converts CamelCase or PascalCase to readable text (e.g., WaitingForApproval → Waiting for approval).

Fluent API: Adds a single, predictable extension method to your workflow.

📦 Installation

  dotnet add package SmartEnum.Humanizer

🛠 Usage

  Simply import the namespace and call the extension method on any SmartEnum instance.

Example
    C#
  
    using SmartEnum.Humanizer;
    
    // Assuming you have a SmartEnum instance
    var status = OrderStatus.ProcessingInProgress;
    
    // Call the extension method
    string displayValue = status.ToHumanizedString();
    
    Console.WriteLine(displayValue); 
    // Output: "Processing in progress"

⚙️ Requirements
  
  Runtime: .NET 6.0, .NET 8.0, or .NET Standard 2.0+

  Dependency: This package is designed to extend SmartEnum.

📄 License

  This project is licensed under the MIT License.

Why this package?

  Standard SmartEnum names are often written in PascalCase for code compatibility. Showing PaymentPending in a UI or a PDF report looks unpolished. SmartEnum.Humanizer solves this with a single method call, ensuring your data is always "human-ready."
