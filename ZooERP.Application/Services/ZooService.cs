/*
 * Проект: ZooERP
 * Файл: ZooService.cs
 * Расположение: ZooERP.Application/Services/
 * Назначение: Реализация основного сервиса приложения, управляющего бизнес-логикой.
 * =================================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
using System.Text;
using ZooERP.Application.Interfaces;
using ZooERP.Core.Entities;
using ZooERP.Core.Entities.Animals;
using ZooERP.Core.Interfaces;

namespace ZooERP.Application.Services
{
    /// <summary>
    /// Основной сервис, инкапсулирующий бизнес-логику управления зоопарком.
    /// Отвечает за операции с инвентарём, приём животных и генерацию отчётности.
    /// </summary>
    public class ZooService : IZooService
    {
        // Зависимость от сервиса ветеринарной клиники для проведения медосмотра животных.
        private readonly IVeterinaryClinic _clinic;
        
        // Внутренняя коллекция для хранения всех инвентарных единиц, включая животных и вещи.
        private readonly List<IInventory> _inventoryItems = new();

        // Публичное представление инвентарного списка в режиме "только для чтения" для предотвращения несанкционированных модификаций.
        public IReadOnlyCollection<IInventory> InventoryItems => _inventoryItems.AsReadOnly();

        /// <summary>
        /// Конструктор класса. Инициализирует сервис с обязательной зависимостью от IVeterinaryClinic.
        /// </summary>
        /// <param name="clinic"> Экземпляр ветеринарной клиники. </param>
        public ZooService(IVeterinaryClinic clinic)
        {
            // Внедрение зависимости через конструктор.
            _clinic = clinic;
        }

        /// <summary>
        /// Добавляет новую инвентарную единицу в общую коллекцию.
        /// </summary>
        /// <param name="item"> Объект, реализующий интерфейс IInventory. </param>
        public void AddInventoryItem(IInventory item)
        {
            _inventoryItems.Add(item);
        }
        
        /// <summary>
        /// Реализует процесс приёма нового животного. Включает обязательную проверку состояния здоровья.
        /// </summary>
        /// <param name="animal"> Объект животного для приёма. </param>
        /// <returns> Строка с результатом операции. </returns>
        public string AcceptAnimal(Animal animal)
        {
            // Перед добавлением животного в зоопарк обязателен ветеринарный осмотр.
            if (_clinic.PerformHealthCheck(animal))
            {
                // Успешный осмотр позволяет зарегистрировать животное.
                _inventoryItems.Add(animal);
                return $"[ПРИЕМ] УСПЕХ: {animal} принят(о) в зоопарк.";
            }
            
            // В случае провала осмотра, животное не принимается.
            return $"[ПРИЕМ] ОТКАЗ: {animal} не прошел/прошло вет. осмотр.";
        }

        /// <summary>
        /// Формирует строковый отчёт о суточной потребности в пище для всех животных.
        /// </summary>
        /// <returns>Отформатированная строка с отчётом.</returns>
        public string GenerateFoodReport()
        {
            // Агрегация данных о потребности в пище по всем живым существам.
            var totalFood = _inventoryItems.OfType<IAlive>().Sum(a => a.FoodPerDay);
            // Подсчет общего количества животных на учёте.
            var animalsCount = _inventoryItems.OfType<Animal>().Count();
            
            // Использование StringBuilder для эффективного сложения строк.
            var content = new StringBuilder();
            content.AppendLine($"Всего животных на учете: {animalsCount}");
            content.AppendLine($"Требуется еды в день (кг): {totalFood}");
            return content.ToString();
        }

        /// <summary>
        /// Возвращает коллекцию травоядных животных, подходящих для контактного зоопарка.
        /// </summary>
        /// <returns>Перечисление объектов Herbo, удовлетворяющих критерию.</returns>
        public IEnumerable<Herbo> GetPettingZooAnimals()
        {
            // Константа, определяющая минимальный уровень "дружелюбия" для контактного зоопарка.
            const int minKindnessForPettingZoo = 5;
            // Фильтрация инвентаря: выбор травоядных с уровнем дружелюбия выше порогового.
            return _inventoryItems
                .OfType<Herbo>()
                .Where(h => h.Kindness > minKindnessForPettingZoo);
        }

        /// <summary>
        /// Создаёт и форматирует полный отчёт по всем инвентарным единицам.
        /// </summary>
        /// <returns>Отформатированная таблица в виде строки.</returns>
        public string GenerateInventoryReport()
        {
            var report = new StringBuilder();
            // Проверка на наличие записей в инвентарном списке.
            if (!_inventoryItems.Any())
            {
                report.Append("Инвентарь пуст.");
                return report.ToString();
            }

            // Формирование заголовка таблицы отчёта.
            string header = $"{"ИН:",-7} | {"Тип:",-10} | {"Наименование:",-20}";
            report.AppendLine(header);
            report.AppendLine($"{new string('-', 7)} | {new string('-', 10)} | {new string('-', 20)}");

            // Итерация по отсортированному по инвентарному номеру списку.
            foreach (var item in _inventoryItems.OrderBy(i => i.InventoryNumber))
            {
                // Добавление строки с данными об инвентарной единице.
                report.AppendLine($"{item.InventoryNumber,-7} | {item.GetType().Name,-10} | {item.Name,-20}");
            }
            
            return report.ToString();
        }
    }
}