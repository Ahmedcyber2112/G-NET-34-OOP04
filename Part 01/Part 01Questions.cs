using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_34_OOP04.Part_01
{
    internal class Part_01Questions
    {
        #region Q1 difference between static binding and dynamic binding?
        /*
         * Static binding (also known as early binding) occurs at compile time. The method to be called is determined based on the reference type of the object. It is typically used for methods that are not overridden in derived classes. Static binding is faster because it does not require a lookup at runtime.
         * Dynamic binding (also known as late binding) occurs at runtime. The method to be called is determined based on the actual type of the object, which may be a derived class. It is used for methods that are overridden in derived classes. Dynamic binding allows for polymorphism, enabling the program to decide which method to call based on the object's runtime type, but it can be slower than static binding due to the need for a lookup at runtime.
         */
        //example of static binding//
        public void StaticBindingExample()
        {
            Console.WriteLine("This is an example of static binding.");
        }
        //example of dynamic binding//
        class Parent
        {
            public virtual void Show()
            {
                Console.WriteLine("Parent");
            }
        }

        class Child : Parent
        {
            public override void Show()
            {
                Console.WriteLine("Child");
            }
        }

        #endregion
        #region Q2 difference between method overloading and method overriding?
        /*
         * Method overloading is a feature in C# that allows a class to have multiple methods with the same name but different parameters (different type, number, or order of parameters). The correct method to call is determined at compile time based on the method signature. Method overloading is a form of static polymorphism.
         * Method overriding is a feature in C# that allows a derived class to provide a specific implementation of a method that is already defined in its base class. The method in the base class must be marked as virtual, and the method in the derived class must be marked as override. The correct method to call is determined at runtime based on the actual type of the object. Method overriding is a form of dynamic polymorphism.
         */
        //example of method overloading//
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Add(int a, int b, int c)
        {
            return a + b + c;
        }
        //example of method overriding//
        class Parent1
        {
            public virtual void Show()
            {
                Console.WriteLine("Parent");
            }
        }

        private class Child2 : Parent
        {
            public override void Show()
            {
                Console.WriteLine("Child");
            }
        }

        #endregion
        #region Q3 What keywords are used for Method Overriding? What does each one mean?
        /*
         * The keywords used for method overriding in C# are "virtual" and "override".
         * The "virtual" keyword is used in the base class to indicate that a method can be overridden in a derived class. It allows the method to be overridden by derived classes, enabling polymorphism.
         * The "override" keyword is used in the derived class to indicate that a method is overriding a virtual method defined in the base class. It provides a new implementation of the method that will be called when an instance of the derived class is used, even if it is referenced as the base class type.
         */

        #endregion
    }
}
