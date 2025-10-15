/*
 * Проект: ZooERP
 * Файл: Tiger.cs
 * Расположение: ZooERP.Core/Entities/Animals/
 * Назначение: Класс, представляющий тигра.
 * ======================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
namespace ZooERP.Core.Entities.Animals
{
    public class Tiger : Predator
    {
        public override int FoodPerDay => 10;
        public Tiger(string name, bool isHealthy) : base(name, isHealthy) { }
    }
}