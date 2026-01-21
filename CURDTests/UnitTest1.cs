namespace CURDTests
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            //Arrange
            MyMath obj = new MyMath();
            int input = 4, input1 = 5;
            int expected = 9;

            //Act
            int actual  = obj.Add(input, input1);

            //Assert
            Assert.Equal(expected,actual);
        }
    }
}