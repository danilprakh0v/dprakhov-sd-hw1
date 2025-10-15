/*
 * Проект: ZooERP
 * Файл: Monkey.cs
 * Расположение: ZooERP.Core/Entities/Animals/
 * Назначение: Класс, представляющий обезьяну.
 * ======================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
namespace ZooERP.Core.Entities.Animals
{
    public class Monkey : Herbo
    {
        public override int FoodPerDay => 5;
        public Monkey(string name, bool isHealthy, int kindness) : base(name, isHealthy, kindness) { }
    }
}