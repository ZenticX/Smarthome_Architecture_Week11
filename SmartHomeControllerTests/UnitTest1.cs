using NetTopologySuite.Algorithm;
using SmartHomeController;

namespace SmartHomeControllerTests
{
    public class UnitTest1
    {
        [Fact]
        public void Constructor_SetIDAndStatus()
        {
            // Arrange and Act
            SmartDevice device = new SmartDevice(7, "Test Device", true);

            // Assert

            Assert.Equal(7, device.DeviceID);
            Assert.Equal("Test Device", device.DeviceName);
            Assert.True(device.Status);
        }

        [Fact]
        public void TurnOn_ChangesStatusToTrue()
        {
            // Arrange
            SmartDevice device = new SmartDevice(1, "Test Device", false);
            // Act
            device.TurnOn();
            // Assert
            Assert.True(device.Status);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]

        public void TurnOn_ChangesStatusToFalse(bool startsOn)
        {
            // Arrange
            SmartDevice device = new SmartDevice(1, "Test Device", startsOn);
            // Act
            device.TurnOn();
            // Assert
            Assert.True(device.Status);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(int.MinValue)]
        
        public void Constructor_IDBelowMinValue_Throw(int id)
        {
            Assert.Throws<ArgumentException>(() => new SmartDevice(id, "Test Device", true));
      
        }


        [Theory]
        [InlineData(0)]
        [InlineData(30)]
     
        

        public void Constructor_NameLengthOutOfRange_Throw(string name)
        {
            string Name = new('a', length);

            Assert.Throws<ArgumentException>(() => new SmartDevice(1, Name, true));
        }






    }
}
