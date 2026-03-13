using System;
using System.Collections.Generic;
using System.Text;

namespace AppToTest
{
    public class ActionToTest
    {
        public double ReturnDouble(double a , double b)
        {

            if( a != 0)
            {
                return a + b;
            }
            throw new InvalidDataException("Erreur lors de l'execution");
        }
    }
}
