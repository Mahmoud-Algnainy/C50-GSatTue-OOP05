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
        }
    }
}
