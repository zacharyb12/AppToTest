using AppToTest.ElementToTest;
using System;
using System.Collections.Generic;
using System.Text;

namespace TestAppConsole.TestConsole
{
    public class TestCalculatrice
    {
        [Fact]
        public void TestAdditionSimpleShouldReturnCorrectResult()
        {
            // Arrange
            Calculatrice calculatrice = new Calculatrice();
            int a = 5;
            int b = 5;

            int resultExpected = 10;

            // Act

            int resultReel = calculatrice.Addition(a, b);

            // Assert
            Assert.Equal(resultExpected, resultReel);
        }

        [Fact]
        public void TestAdditionShouldNotEqual()
        {
            // Arrange
            Calculatrice calculatrice = new Calculatrice();

            int a = 5;
            int b = 5;

            int falseResult = 11;


            // ACT
            int resultReel = calculatrice.Addition(a, b);

            //Assert
            Assert.NotEqual(falseResult, resultReel);
        }

        [Fact]
        public void TestAdditionShouldReturnError()
        {
            // Arrange
            Calculatrice calculatrice = new Calculatrice();

            int a = -5;
            int b = 5;



            // Act : Ne pas executer la methode si elle renvoie une erreur

            // Assert
            Assert.Throws<ArgumentException>(() => calculatrice.Addition(a,b));
        }
    }
}
