/*
 * Проект: ZooERP
 * Файл: VeterinaryClinic.cs
 * Расположение: ZooERP.Infrastructure/Services/
 * Назначение: Конкретная реализация интерфейса IVeterinaryClinic.
 * ===============================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
using ZooERP.Core.Entities.Animals;
using ZooERP.Core.Interfaces;

namespace ZooERP.Infrastructure.Services
{
    /// <summary>
    /// Представляет собой внешний сервис - Ветеринарной Клиники.  
    /// В данной реализации содержит упрощённую логику для осуществления проверок здоровья животных.
    /// </summary>
    public class VeterinaryClinic : IVeterinaryClinic
    {
        public bool PerformHealthCheck(Animal animal)
        {
            // Имитация работы внешнего сервиса
            Console.WriteLine($"[Infrastructure] - Клиника проводит осмотр для {animal.Name}.\nРезультат: {animal.Name} {(animal.IsHealthy ? "здоров" : "болен")}.");
            return animal.IsHealthy;
        }
    }
}