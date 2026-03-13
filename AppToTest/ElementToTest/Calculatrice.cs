using System;
using System.Collections.Generic;
using System.Text;

namespace AppToTest.ElementToTest
{
    public class Calculatrice
    {
        public int Addition(int a , int b)
        {
            if(a > 0 && b > 0)
            {
                return a + b;
            }

            throw new ArgumentException();
        }

        public int Soustraction(int a, int b)
        {
            if(a > b)
            {
                return a - b;
            }
            else
            {
                return b - a;
            }
        }

        public int Multiplication(int a, int b)
        {
            if(b == 0)
            {
                throw new ArgumentException();
            }

            return a * b;
        }

        public int Division(int a , int b )
        {
            if(b == 0)
            {
                throw new ArgumentException(); 
            }

            return a / b;
        }
    }
}
