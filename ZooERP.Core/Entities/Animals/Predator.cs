/*
 * Проект: ZooERP
 * Файл: Predator.cs
 * Расположение: ZooERP.Core/Entities/Animals/
 * Назначение: Абстрактный класс для хищных животных.
 * ======================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
namespace ZooERP.Core.Entities.Animals
{
    /// <summary>
    /// Представляет абстрактный класс хищного животного.
    /// </summary>
    public abstract class Predator : Animal
    {
        protected Predator(string name, bool isHealthy) : base(name, isHealthy) { }
    }
}