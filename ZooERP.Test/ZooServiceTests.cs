/*
 * Проект: ZooERP
 * Файл: ZooServiceTests.cs
 * Расположение: ZooERP.Tests/
 * Назначение: Юнит-тесты для ZooService, покрывающие основные бизнес-сценарии.
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */

using Moq;
using Xunit;
using ZooERP.Application.Services;
using ZooERP.Core.Entities;
using ZooERP.Core.Entities.Animals;
using ZooERP.Core.Interfaces;

namespace ZooERP.Test 
{
    public class ZooServiceTests
    {
        private readonly Mock<IVeterinaryClinic> _mockClinic;
        private readonly ZooService _zooService;

        public ZooServiceTests()
        {
            _mockClinic = new Mock<IVeterinaryClinic>();
            _zooService = new ZooService(_mockClinic.Object);
        }

        #region Тесты для AcceptAnimal

        [Fact]
        public void AcceptAnimal_ShouldAddAnimalToInventory_WhenHealthCheckIsPassed()
        {
            // Arrange
            var tiger = new Tiger("ТестовыйТигр", isHealthy: true);
            _mockClinic.Setup(c => c.PerformHealthCheck(tiger)).Returns(true);

            // Act
            _zooService.AcceptAnimal(tiger);

            // Assert
            Assert.Contains(tiger, _zooService.InventoryItems);
        }

        [Fact]
        public void AcceptAnimal_ShouldNotAddAnimalToInventory_WhenHealthCheckIsFailed()
        {
            // Arrange
            var wolf = new Wolf("БольнойВолк", isHealthy: false);
            _mockClinic.Setup(c => c.PerformHealthCheck(wolf)).Returns(false);

            // Act
            _zooService.AcceptAnimal(wolf);

            // Assert
            Assert.DoesNotContain(wolf, _zooService.InventoryItems);
        }
        
        [Fact]
        public void AcceptAnimal_ShouldReturnSuccessMessage_WhenHealthCheckIsPassed()
        {
            // Arrange
            var tiger = new Tiger("Шерхан", isHealthy: true);
            _mockClinic.Setup(c => c.PerformHealthCheck(It.IsAny<Animal>())).Returns(true);
            
            // Act
            var result = _zooService.AcceptAnimal(tiger);
            
            // Assert
            Assert.Contains("УСПЕХ", result);
            Assert.Contains(tiger.Name, result);
        }
        
        [Fact]
        public void AcceptAnimal_ShouldReturnFailureMessage_WhenHealthCheckIsFailed()
        {
            // Arrange
            var wolf = new Wolf("Серый", isHealthy: false);
            _mockClinic.Setup(c => c.PerformHealthCheck(It.IsAny<Animal>())).Returns(false);
            
            // Act
            var result = _zooService.AcceptAnimal(wolf);
            
            // Assert
            Assert.Contains("ОТКАЗ", result);
            Assert.Contains(wolf.Name, result);
        }

        [Fact]
        public void AcceptAnimal_ShouldCallVeterinaryClinicExactlyOnce()
        {
            // Arrange
            var rabbit = new Rabbit("Кролик", isHealthy: true, kindness: 5);
            _mockClinic.Setup(c => c.PerformHealthCheck(It.IsAny<Animal>())).Returns(true);

            // Act
            _zooService.AcceptAnimal(rabbit);

            // Assert
            _mockClinic.Verify(c => c.PerformHealthCheck(rabbit), Times.Once);
        }

        #endregion
        
        #region Тесты для GenerateFoodReport

        [Fact]
        public void GenerateFoodReport_ShouldReturnCorrectSum_ForMultipleAnimals()
        {
            // Arrange
            var tiger = new Tiger("Тигр", true);
            var monkey = new Monkey("Обезьяна", true, 5);
            _mockClinic.Setup(c => c.PerformHealthCheck(It.IsAny<Animal>())).Returns(true);
            _zooService.AcceptAnimal(tiger);
            _zooService.AcceptAnimal(monkey);
            _zooService.AddInventoryItem(new Thing("Грабли"));

            // Act
            string report = _zooService.GenerateFoodReport();

            // Assert
            Assert.Contains("Требуется еды в день (кг): 15", report);
            Assert.Contains("Всего животных на учете: 2", report);
        }

        [Fact]
        public void GenerateFoodReport_ShouldReturnZero_ForEmptyZoo()
        {
            // Act
            string report = _zooService.GenerateFoodReport();

            // Assert
            Assert.Contains("Требуется еды в день (кг): 0", report);
            Assert.Contains("Всего животных на учете: 0", report);
        }

        #endregion

        #region Тесты для GetPettingZooAnimals

        [Theory]
        [InlineData(6)]
        [InlineData(10)]
        public void GetPettingZooAnimals_ShouldInclude_WhenKindnessIsAboveThreshold(int kindness)
        {
            // Arrange
            var rabbit = new Rabbit("ДобрыйКролик", true, kindness);
            _mockClinic.Setup(c => c.PerformHealthCheck(It.IsAny<Animal>())).Returns(true);
            _zooService.AcceptAnimal(rabbit);

            // Act
            var pettingAnimals = _zooService.GetPettingZooAnimals();

            // Assert
            var collectionAnimals = pettingAnimals as Herbo[] ?? pettingAnimals.ToArray();
            Assert.Single(collectionAnimals);
            Assert.Contains(rabbit, collectionAnimals);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(5)]
        public void GetPettingZooAnimals_ShouldExclude_WhenKindnessIsNotAboveThreshold(int kindness)
        {
            // Arrange
            var monkey = new Monkey("ОбычнаяОбезьяна", true, kindness);
            _mockClinic.Setup(c => c.PerformHealthCheck(It.IsAny<Animal>())).Returns(true);
            _zooService.AcceptAnimal(monkey);

            // Act
            var pettingAnimals = _zooService.GetPettingZooAnimals();

            // Assert
            Assert.Empty(pettingAnimals);
        }
        
        [Fact]
        public void GetPettingZooAnimals_ShouldExcludePredators()
        {
            // Arrange
            var tiger = new Tiger("ДобрыйХищник?", true);
            _mockClinic.Setup(c => c.PerformHealthCheck(It.IsAny<Animal>())).Returns(true);
            _zooService.AcceptAnimal(tiger);
            
            // Act
            var pettingAnimals = _zooService.GetPettingZooAnimals();
            
            // Assert
            Assert.Empty(pettingAnimals);
        }
        
        #endregion

        #region Тесты для GenerateInventoryReport
        
        [Fact]
        public void GenerateInventoryReport_ShouldListAllItems_IncludingAnimalsAndThings()
        {
            // Arrange
            var tiger = new Tiger("Шерхан", true);
            var shovel = new Thing("Лопата");
            _mockClinic.Setup(c => c.PerformHealthCheck(It.IsAny<Animal>())).Returns(true);
            _zooService.AcceptAnimal(tiger);
            _zooService.AddInventoryItem(shovel);
            
            // Act
            string report = _zooService.GenerateInventoryReport();
            
            // Assert
            Assert.Contains("Шерхан", report);
            Assert.Contains("Лопата", report);
            Assert.Contains(tiger.InventoryNumber.ToString(), report);
            Assert.Contains(shovel.InventoryNumber.ToString(), report);
        }
        
        [Fact]
        public void GenerateInventoryReport_ShouldReturnEmptyMessage_WhenNoItems()
        {
            // Act
            var report = _zooService.GenerateInventoryReport();
            
            // Assert
            Assert.Equal("Инвентарь пуст.", report);
        }
        
        #endregion
    }
}