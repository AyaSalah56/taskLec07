using System;
using System.Buffers.Text;
using System.Drawing;
using System.Runtime.Intrinsics.X86;
using System.Security.Principal;

namespace SearchTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region When should I use a struct instead of a class?

            //  Use struct when :

            //1-The type is small and simple

            //2-It represents a value, not an entity

            //3-It has no independent identity

            //4- It is rarely modified

            //5- It does not require inheritance

            //6- It has no lifecycle

            //7- It is not related to other objects

            //8- Equality is based on values, not references

            //9- It can be copied safely without side effects

            //10- Performance matters and it is used frequently
            #endregion

            #region Record Vs Struct Vs Class

            /*
             
             Feature	Class	      Struct	Record

                Type	Reference	    Value	Reference / Value (record struct)
             Identity	Yes	             No   	No
             Equality	Reference	   Value	Value
           Inheritance	Yes           	No	    Yes (class)
            Mutability	Mutable      Mutable    Immutable by default
             Storage	Heap	     Stack/Heap 	Heap
             Use case	Complex        Entity	Small Value	Immutable Data / DTO
             
             */

            #endregion
        }
    }
}
