/*
 * Проект: ZooERP
 * Файл: Wolf.cs
 * Расположение: ZooERP.Core/Entities/Animals/
 * Назначение: Класс, представляющий волка.
 * ======================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
namespace ZooERP.Core.Entities.Animals
{
    public class Wolf : Predator
    {
        public override int FoodPerDay => 8;
        public Wolf(string name, bool isHealthy) : base(name, isHealthy) { }
    }
}