namespace Assignment_OOP05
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
        }
    }
}
