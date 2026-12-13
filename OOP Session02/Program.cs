namespace OOP_Session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            /*
             *  a) What is the difference between a class and a struct?
             *      - struct                     - class
             *      - Value Type                 - Reference Type
             *      - implement interfaces       - support inhertance and implement interfaces
             *      - can't be null (unless ?)   - can be null
             *      - copy value                 - copy reference
             *      - small and simple data      - complex data with behavior
             *      
             *   b) Why are classes more suitable than structs for large applications?
             *      - Support for Inheritance and Polymorphism such Large applications rely on inheritance to reuse code
             *      - Better Memory and Performance with Large Data: Because classes are reference types, passing them to methods
             */
            #endregion
            #region question 2
            /*
             *  a) Which class is the parent class?
             *         -> Shipment
             *  b) Which class is the child class?
             *         -> ExpressShipment
             *  c) What members are inherited by ExpressShipment?
             *         -> inhert property (public string TrackingCode { get; set; })
             *  d) Why is inheritance better than duplicating the same code in multiple classes?
             *         ->Code Reusability
             *         ->Easier Maintenance
             *         ->Fewer Bugs & Consistency  
             */

            #endregion
        }
    }
}
