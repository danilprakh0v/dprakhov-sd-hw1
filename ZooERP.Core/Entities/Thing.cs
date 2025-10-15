/*
 * Проект: ZooERP
 * Файл: Thing.cs
 * Расположение: ZooERP.Core/Entities/
 * Назначение: Класс для неживых объектов подвергающихся инвентаризации.
 * =====================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
namespace ZooERP.Core.Entities
{
    /// <summary>
    /// Представляет неживой̆ предмет подвергающийся инвентаризации.
    /// </summary>
    public class Thing : IInventory
    {
        private static int _counter = 5000;
        public int InventoryNumber { get; }
        public string Name { get; }

        public Thing(string name)
        {
            Name = name;
            InventoryNumber = _counter++;
        }
    }
}