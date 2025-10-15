/*
 * Проект: ZooERP
 * Файл: Animal.cs
 * Расположение: ZooERP.Core/Entities/Animals/
 * Назначение: Абстрактный базовый класс для всех животных.
 * =======================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
namespace ZooERP.Core.Entities.Animals
{
    /// <summary>
    /// Абстрактный базовый класс, представляющий животное.
    /// Реализует IAlive и IInventory.
    /// </summary>
    public abstract class Animal : IAlive, IInventory
    {
        private static int _counter = 1000;

        public int InventoryNumber { get; }
        public string Name { get; }
        public bool IsHealthy { get; }
        
        public abstract int FoodPerDay { get; }

        protected Animal(string name, bool isHealthy)
        {
            Name = name;
            IsHealthy = isHealthy;
            InventoryNumber = _counter++;
        }

        public override string ToString()
        {
            return $"Тип: {GetType().Name}, Имя: {Name}, Инвент. номер: {InventoryNumber}";
        }
    }
}