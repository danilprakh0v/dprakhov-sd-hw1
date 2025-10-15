/*
 * Проект: ZooERP
 * Файл: IVeterinaryClinic.cs
 * Расположение: ZooERP.Core/Interfaces/
 * Назначение: Абстракция для ветеринарной клиники.
 * ======================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
using ZooERP.Core.Entities.Animals;

namespace ZooERP.Core.Interfaces
{
    /// <summary>
    /// Определяет интерфейс для сервиса, способного проводить осмотр животных.
    /// </summary>
    public interface IVeterinaryClinic
    {
        /// <summary>
        /// Проверяет здоровье животного.
        /// </summary>
        /// <param name="animal"> - Животное для проверки. </param>
        /// <returns> - True, если животное здорово, иначе false. </returns>
        bool PerformHealthCheck(Animal animal);
    }
}