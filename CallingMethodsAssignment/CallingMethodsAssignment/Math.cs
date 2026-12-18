using System;
using System.Collections.Generic;
using System.Text;

namespace CallingMethodsAssignment
{
    public class MathOperations
    {
        // Method 1: Squares the input number
        public int Square(int number)
        {
            // Multiply the number by itself and return the result
            return number * number;
        }

        // Method 2: Cubes the input number
        public int Cube(int number)
        {
            // Multiply the number by itself twice (number^3 and return the result
            return number * number * number; 
        }

        // Method 3: Add 10 to the input number
        public int AddTen(int number)
        {
            return number + 10; ;
        }
    }
}
