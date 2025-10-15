/*
 * Проект: ZooERP
 * Файл: IZooService.cs
 * Расположение: ZooERP.Application/Interfaces/
 * Назначение: Определяет интерфейс для основного сервиса приложения.
 * =============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
using ZooERP.Core.Entities;
using ZooERP.Core.Entities.Animals;

namespace ZooERP.Application.Interfaces
{
    /// <summary>
    /// Определяет набор операций для управления зоопарком.
    /// </summary>
    public interface IZooService
    {
        /// <summary>
        /// Возвращает все инвентаризируемые предметы.
        /// </summary>
        IReadOnlyCollection<IInventory> InventoryItems { get; }

        /// <summary>
        /// Добавляет новый инвентарный предмет.
        /// </summary>
        void AddInventoryItem(IInventory item);

        /// <summary>
        /// Принимает новое животное в зоопарк после ветеринарной проверки.
        /// </summary>
        string AcceptAnimal(Animal animal);

        /// <summary>
        /// Формирует текстовый отчет о потребностях в питании.
        /// </summary>
        string GenerateFoodReport();

        /// <summary>
        /// Возвращает список животных, подходящих для контактного зоопарка.
        /// </summary>
        IEnumerable<Herbo> GetPettingZooAnimals();

        /// <summary>
        /// Генерирует текстовый инвентарный отчет.
        /// </summary>
        string GenerateInventoryReport();
    }
}