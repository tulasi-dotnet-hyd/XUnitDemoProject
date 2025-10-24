using CalculatorLib;
namespace CalculatorTestProject1
{
    public class UnitTest1
    {
        [Fact]// Marks this as a test method
        public void Add_ShouldReturnCorrectSum()
        {
            //Arrange
            var calculator = new Calculator();

            //Act
            var result = calculator.Add(2, 3);

            //Assert
            Assert.Equal(5, result);
        }
        [Fact]
        public void Subtract_ShouldReturnCorrectDifference()
        {
            //Arrange
            var calculator = new Calculator();
            //Act
            var result = calculator.Subtract(5, 3);
            //Assert
            Assert.Equal(2, result);
        }
    }
}