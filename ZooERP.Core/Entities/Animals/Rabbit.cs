/*
 * Проект: ZooERP
 * Файл: Rabbit.cs
 * Расположение: ZooERP.Core/Entities/Animals/
 * Назначение: Класс, представляющий кролика.
 * ======================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
namespace ZooERP.Core.Entities.Animals
{
    public class Rabbit : Herbo
    {
        public override int FoodPerDay => 2;
        public Rabbit(string name, bool isHealthy, int kindness) : base(name, isHealthy, kindness) { }
    }
}