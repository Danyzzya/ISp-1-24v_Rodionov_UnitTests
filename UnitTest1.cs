using Rodionov_Converter;
namespace RodionovTestConverter
{
    public class UnitTest1
    {
        [Fact]
        public void Empty_By_Default()
        {
            //Arrange
            Converter a = new Converter();
            //Act

            //Assert
            Assert.Empty(a.GetHistory());
        }

        [Fact]
        public void Not_Empty_By_Default()
        {
            //Arrange
            Converter a = new Converter();
            //Act
            a.MtrToArs(10);
            //Assert
            Assert.NotEmpty(a.GetHistory());
        }
        
        [Fact]
        public void Clear_History()
        {
            //Arrange
            Converter a = new Converter();
            //Act
            a.MtrToArs(10);
            a.ClearHistory();
            //Assert
            Assert.Empty(a.GetHistory());
        }
        
        [Fact]
        public void Celcius_to_Farengheit()
        {
            //Arrange
            Converter a = new Converter();
            //Act
            double b = a.CelToFar(10);
            //Assert
            Assert.Equal(b, 50);
        }
        
        [Fact]
        public void Farengheit_to_Celcius()
        {
            //Arrange
            Converter a = new Converter();
            //Act
            double b = a.FarToCel(10);
            //Assert
            Assert.Equal(b, -12.22);
        }
        
        [Fact]
        public void Meters_to_Arshin()
        {
            //Arrange
            Converter a = new Converter();
            //Act
            double b = a.MtrToArs(10);
            //Assert
            Assert.Equal(b, 14.06);
        }
        
        [Fact]
        public void Arshin_to_meters()
        {
            //Arrange
            Converter a = new Converter();
            //Act
            double b = a.ArsToMtr(10);
            //Assert
            Assert.Equal(b, 7.11);
        }

        [Fact]
        public void Kilos_to_Pounds()
        {
            //Arrange
            Converter a = new Converter();
            //Act
            double b = a.KilToPnd(10);
            //Assert
            Assert.Equal(b, 22.05);
        }

        [Fact]
        public void Pounds_to_Kilos()
        {
            //Arrange
            Converter a = new Converter();
            //Act
            double b = a.PndToKil(10);
            //Assert
            Assert.Equal(b, 4.54);
        }

    }
}