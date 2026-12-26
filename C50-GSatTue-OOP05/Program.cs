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


        }
    }
}
