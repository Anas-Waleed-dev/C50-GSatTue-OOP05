using Assignment_OOP05.static_class;

namespace Assignment_OOP05.Shipment

{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions 
            #region Q1  Object Copying 
            //a) What happens when you assign one object variable to another object variable? 
            //------------------------Answer----------------------------
            /*
             *  when you assign one object variable to another object variable reference is copied to the stack not the actual object in the heap.
             */

            //b) Does assigning one object to another create a new object? Explain. 
            //------------------------Answer----------------------------
            /*
             * No it doesnot create a new object it only create a new reference pointing to the existing object so any change at any variable wll affect the other.
             */

            //c) What is the difference between copying an object and copying its reference? 
            //------------------------Answer----------------------------
            /*
             * coping a referance means create a new variable that points to the same object in memory, coping object is create a new object in memoryand distinct in memory. 
             */
            #endregion
            #region Q2  Shallow Copy vs Deep Copy 
            //a) What is a Shallow Copy? 
            //-----------------Answer------------------
            /*
             * Shallow copy create a new object and copies all value type fields to new object it only copy the reference.
             */

            //b) What is a Deep Copy?
            //-----------------Answer------------------ 
            /*
             *  Deep copy creates a new object and recursively creates new copies of all nested reference-type objects The original object and the copied object are completely independent.
             */

            //c) What happens to reference-type members when a Shallow Copy is created? 
            //-----------------Answer------------------ 
            /*
             * Only their reference is copied not the underlying object itself and both the original and copied objects share the same reference-type .
             */

            //d) What happens to reference-type members when a Deep Copy is created? 
            //-----------------Answer------------------ 
            /*
             * New objects are instantiated for all reference-type members, and their values are copied into these new objects and unaffected from the orginal object.
             */

            //e) Give one situation where Deep Copy would be safer than Shallow Copy. 
            //-----------------Answer------------------ 
            /*
             * When an object contains nested reference-type members (Delivery Address)and you want to modify these nested members in the copied object without corrupting or accidentally altering the original object's data.
             */


            #endregion
            #region Q3  Static Members 
            //a) What is a static field, and how is it different from an instance field? 
            //-------------------------Answer------------------
            /*
             *  static field belongs to the class itself and is shared across all instances of that class (only one copy exists in memory). An instance field belongs to a specific object.
             */

            //b) What is a static method? Can a static method directly access instance members? 
            //-------------------------Answer------------------
            /*
             *  static method is a method that belongs to the class and can be called without creating an object. No, a static method cannot directly access instance members.
             */

            //c) What is a static constructor, and when is it executed? 
            //-------------------------Answer------------------
            /*
             *  static constructor is used to initialize static fields or perform actions needed only once. It executes automatically once before the first instance is created or any static member is accessed, and it cannot be called directly.
             */

            //d) What is a static class? Can you create an object from a static class? 
            //-------------------------Answer------------------
            /*
             *  static class is a class that contains only static members and cannot be inherited. No, you cannot create an object from a static class
             */

            #endregion
            #region Q5  Partial Classes and Partial Methods 
            //a) What is a Partial Class? 
            //-------------------------Answer-----------------
            /*
             * A class allows you to split the definition of a class into mulitipe files,When the code is compiled the compiler merges all parts into a single complete class.
             */

            //b) Why would a developer split one class into multiple files? 
            //-------------------------Answer-----------------
            /*
             * Developers split a class into multiple files to organize large codebases, improve readability and maintainability.
             */

            //c) What is a Partial Method?
            //-------------------------Answer-----------------
            /*
             * A partial method is a method declared in one part of a partial class and optionally implemented in another part. It must return void.
             */

            //d) What happens if a declared partial method has no implementation? 
            //-------------------------Answer-----------------
            /*
             *If a partial method has no implementation the compiler completely removes its declaration signature and all calls to it at compile time. 
             */

            #endregion

            #endregion
            #region Part 02 — Practical 
            //Shipment shipment1 = new Shipment("SHoo1","Standerd Box",3,50,"Cairo","Nasr city",10);
            //Shipment shipment3 = new Shipment("SHoo1", "Standerd Box", 4, 50, "Cairo", "Nasr city", 10);

            ////Shallow copy
            //Shipment shipment2 = shipment1.ShallowCopy();


            ////Deep copy
            //shipment1.Destination.City = "Cairo";

            //Shipment deepCopy = (Shipment)shipment1.Clone();

            //deepCopy.Destination.City = "Giza";
            //Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}"); // Cairo
            //Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");  // Giza
            ////static method
            //Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Smart Delivery Management System");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

             Shipment.GetTotalShipmentsCreated();
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Shipment shipment1 = new StandardShipment("SH001", "Books", 3, 50, "Cairo", "Nasr City", 10);
            Console.WriteLine("Standard Shipment Created");

            Shipment shipment2 = new ExpressShipment("SH002", "Electronics", 2, 80, "Alexandria", "Smouha", 5,30);
            Console.WriteLine("Express Shipment Created");

            Shipment shipment3 = new InternationalShipment("SH003", "Clothes", 8, 200, "Giza", "Dokki", 12,"UAE",100);
            Console.WriteLine("International Shipment Created");
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Shipment assignedShipment = shipment1;
            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, assignedShipment)}");
            Console.WriteLine();
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine();

            Shipment shallowCopy = shipment1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shallowCopy.Destination)}");
            Console.WriteLine();
            shipment1.Destination.City = "Cairo";

            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine();
            Shipment deepCopy = shipment1.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();
            deepCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, deepCopy.Destination)}");
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            shipment1.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();


            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            shipment1.UpdateTrackingStatus("Delivered");
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
          
            DeliveryUtilities.PrintSeparator();

            #endregion
        }
    }
}
