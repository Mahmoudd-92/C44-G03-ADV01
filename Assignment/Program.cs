using System;
using System.Reflection;
using System.Xml.Linq;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //create a generic Range<T> class that represents a range of values from a
            //minimum value to a maximum value. The range should support basic
            //operations such as checking if a value is within the range and determining
            //the length of the range.
            //Requirements:
            //  1.Create a generic class named Range<T> where T represents the type of values.
            //  2. Implement a constructor that takes the minimum and maximum values to define the range.
            //  3. Implement a method IsInRange(T value) that returns true if the given
            //      value is within the range, otherwise false.
            //  4. Implement a method Length() that returns the length of the range
            //      (the difference between the maximum and minimum values).
            //  5. Note: You can assume that the type T used in the Range<T> class implements the
            //      IComparable<T> interface to allow for comparisons.

            //Range<int> range = new(15, 19);
            //int value = 18;
            //Console.WriteLine($"Is the value {value} is in range? =>: {range.IsInRange(value)}");
            //Console.WriteLine($"Length = {range.Length()}");
            #endregion

            #region Q2
            //2. You are given an ArrayList containing a sequence of elements. try to
            //reverse the order of elements in the ArrayList in-place(in the same arrayList)
            //without using the built-in Reverse. Implement a function that takes the ArrayList
            //as input and modifies it to have the reversed order of elements.


            //MyArrayList<int> ArrayList = new MyArrayList<int>();
            //int[] array = { 9, 33, 2, 1 };
            //MyArrayList<int>.Reverse(array);
            //Console.WriteLine($"Reversed array:{string.Join(", ", array)}");
            #endregion

            #region Q3
            //3. You are given a list of integers. Your task is to find and return a new list
            //containing only the even numbers from the given list.

            //var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
            //var evenNumbers = EvenNumbers.GetEvenNumbers(numbers);
            //Console.WriteLine($"Even Numbers=> {string.Join(", ", evenNumbers)}");
            #endregion

            #region Q4
            //4. implement a custom list called FixedSizeList<T> with a predetermined capacity.
            //This list should not allow more elements than its capacity and should provide clear
            //messages if one tries to exceed it or access invalid indices.
            //Requirements:
            //1.Create a generic class named FixedSizeList<T>.
            //2. Implement a constructor that takes the fixed capacity of the list as a parameter.
            //3. Implement an Add method that adds an element to the list, but throws an exception if
            //      the list is already full.
            //4.Implement a Get method that retrieves an element at a specific index in the list but
            //      throws an exception for invalid indices.

            //FixedSizeList<string> names = new FixedSizeList<string>(3);

            //names.Add("Aya");
            //names.Add("AMr");
            //names.Add("Mahmoud");
            //int n = 1;
            ////Console.WriteLine($"Name {n}: {names.Get(n)}");

            //names.Add("Ahmed");
            #endregion
        }
    }
}
