using AppToTest;

namespace TestAppConsole
{
    public class UnitTest1
    {
        [Fact]
        public void TestExecutionShouldReturnResult()
        {
            // Modèle AAA : Arrange, Act, Assert

            // Arrange : Configuration
            ActionToTest instance = new();

            double a = 1.0;
            double b = 2.0;

            double resultExpected = 3.0;

            // Act : execution
            double resultReel = instance.ReturnDouble(a,b);

            // Assert : Verification
            Assert.Equal(resultExpected,resultReel);

        }

        [Fact]
        public void TestExecutionShouldReturnError()
        {
            // Arrange
            ActionToTest instance = new();

            double a = 0.0;
            double b = 1.0;

            // ACT
            // pas d'execution standard sinon une erreur est levée

            // ASSERT
            Assert.Throws<InvalidDataException>(() => instance.ReturnDouble(a,b));
        }
    }
}
