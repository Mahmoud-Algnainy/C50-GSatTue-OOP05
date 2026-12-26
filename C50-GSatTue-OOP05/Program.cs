namespace C50_GSatTue_OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions Q1: Object Copying
            // a) What happens when you assign one object variable to another object variable?
            // Only the reference is copied. Both variables then point to the same object,
            // so a change made through one variable is visible through the other.

            // b) Does assigning one object to another create a new object? Explain.
            // No. "new" is the only thing that creates an object. just creates
            // a second variable on the stack that refers to the same object in the heap.

            // c) What is the difference between copying an object and copying its reference?
            // Copying the reference gives two variables and ONE object.
            // Copying the object gives two variables and TWO independent objects, each with its own data in the heap.

            #endregion

            #region Part 01 — Theoretical Questions Q2: Shallow Copy vs Deep Copy
            // a) What is a Shallow Copy?
            // A new object is created and the Value-type fields are copied by value,
            // reference-type fields are copied as references only.

            // b) What is a Deep Copy?
            // A new object is created, the copy and the original share nothing.

            // c) What happens to reference-type members when a Shallow Copy is created?
            // Only their references are copied. The original and the copy point to the SAME inner object,
            // so a change made through one is visible through the other.

            // d) What happens to reference-type members when a Deep Copy is created?
            // Each reference-type member gets its own new object with the same data,
            // so the original and the copy have independent inner objects.

            // e) Give one situation where Deep Copy would be safer than Shallow Copy.
            // When you copy a shipment and then change the copy's address.
            // Example: shipment SH001 goes to Cairo. We copy it and change the copy's address to Giza.
            // Shallow Copy: the original shipment also becomes Giza, because both share one address object.
            // Deep Copy: the original stays Cairo, because each shipment has its own address object.
            #endregion

            #region Part 01 — Theoretical Questions Q3: Static Members
            // a) What is a static field, and how is it different from an instance field?
            // A static field belongs to the class, so there is ONE copy shared by all objects
            // An instance field belongs to each object, so every object has its own copy.

            // b) What is a static method? Can a static method directly access instance members?
            // A static method belongs to the class and is called without creating an object (ClassName.Method()).
            // No, it cannot access instance members directly, because it has no "this" keyword and does not know which object to use.
            // It can only access other static members.

            // c) What is a static constructor, and when is it executed?
            // A constructor with no access modifier and no parameters that initializes static members.
            // It runs automatically, only once, before the first object is created or the first static member is used.
            // It cannot be called manually.

            // d) What is a static class? Can you create an object from a static class?
            // A class that contains only static members and cannot be inherited.
            // No, you cannot create an object from it. It is used for helper methods.

            #endregion

            #region Part 01 — Theoretical Questions Q4: Extension Methods
            // a) What is an Extension Method?
            // A static method that adds a new method to an existing class without changing its source code.

            // b) What keyword must be used in the first parameter of an extension method?
            // "this" keyword.

            // c) Where must an extension method be declared?
            // Inside a static class, as a static method.

            // d) Can an extension method access private members of the class it extends?
            // No. It is a normal static method outside the class, so it can only use public members.

            #endregion

            #region Part 01 — Theoretical Questions Q5: Partial Classes and Partial Methods
            // a) What is a Partial Class?
            // A class whose definition is split across two or more files using the "partial" keyword.
            // The compiler merges all the parts into one class.

            // b) Why would a developer split one class into multiple files?
            // To let several developers work on it at the same time, and to keep generated code separate.

            // c) What is a Partial Method?
            // A method declared in one part of a partial class, and implemented in another part of the same class.

            // d) What happens if a declared partial method has no implementation?
            // The compiler removes the declaration and every call to it, so there is no error.

            #endregion

            #region Part 02 — Practical

            // 7. Static class: title and separators
            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine();

            // 5, 6. First use of Shipment runs the static constructor (prints "Shipment System Initialized")
            Shipment.GetTotalShipmentsCreated();

            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
            Console.WriteLine();

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80,
                new DeliveryAddress("Cairo", "Tahrir Street", 15));
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30,
                new DeliveryAddress("Giza", "Pyramids Street", 7));
            Console.WriteLine("Express Shipment Created");

            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, 100, "Germany",
                new DeliveryAddress("Berlin", "Main Street", 20));
            Console.WriteLine("International Shipment Created");

            // 4. Static field shared by all shipments
            Console.WriteLine($"\nTotal Shipments Created : {Shipment.TotalShipmentsCreated}\n");

            // 1. Object copying: reference assignment vs a real copy
            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Console.WriteLine();

            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;   // copies the reference only
            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {shipment2.TrackingCode}");
            Console.WriteLine($"\nSame Object : {ReferenceEquals(shipment1, shipment2)}\n");

            // 2. Shallow copy: the DeliveryAddress object is shared
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();

            Shipment shallow = standard.ShallowCopy();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
            Console.WriteLine("\nChanging copied shipment address...\n");
            shallow.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
            Console.WriteLine($"\nSame DeliveryAddress Object : {ReferenceEquals(standard.Destination, shallow.Destination)}\n");

            standard.Destination.City = "Cairo";   // restore, so the deep copy demo starts from Cairo again

            // 3. Deep copy: the DeliveryAddress object is independent
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();

            Shipment deep = standard.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
            Console.WriteLine("\nChanging copied shipment address...\n");
            deep.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
            Console.WriteLine($"\nSame DeliveryAddress Object : {ReferenceEquals(standard.Destination, deep.Destination)}\n");

            // 8. Extension methods (the statuses are set silently through the property)
            express.TrackingStatus = "Out For Delivery";
            international.TrackingStatus = "Delivered";

            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine();
            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine($"\nSH001 Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {international.IsDelivered()}\n");

            // 9, 10. Tracking status through UpdateTrackingStatus (calls the partial method)
            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            Console.WriteLine();
            express.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            // 6, 7. Static method and static class
            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Delivery Center", '-');
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

            // 10. Partial method: declared in Shipment.Tracking.cs, implemented in Shipment.cs
            DeliveryUtilities.PrintSystemTitle("Partial Method");
            Console.WriteLine();
            international.UpdateTrackingStatus("Delivered");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");

            #endregion
        }
    }
}
