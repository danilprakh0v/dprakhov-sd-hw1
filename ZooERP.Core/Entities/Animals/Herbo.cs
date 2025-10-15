/*
 * Проект: ZooERP
 * Файл: Herbo.cs
 * Расположение: ZooERP.Core/Entities/Animals/
 * Назначение: Абстрактный класс для травоядных животных.
 * ======================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
namespace ZooERP.Core.Entities.Animals
{
    /// <summary>
    /// Представляет абстрактный класс травоядное животное.
    /// </summary>
    public abstract class Herbo : Animal
    {
        /// <summary>
        /// Уровень доброты от 1 до 10.
        /// </summary>
        public int Kindness { get; }

        protected Herbo(string name, bool isHealthy, int kindness) : base(name, isHealthy)
        {
            if (kindness is < 1 or > 10)
                throw new ArgumentOutOfRangeException(nameof(kindness), "Доброта должна быть в диапазоне от 1 до 10!");
            
            Kindness = kindness;
        }
    }
}