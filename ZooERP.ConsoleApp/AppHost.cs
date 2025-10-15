/*
 * Проект: ZooERP
 * Файл: AppHost.cs
 * Расположение: ZooERP.ConsoleApp/
 * Назначение: Класс-управитель, контролирующий жизненный цикл консольного приложения.
 * ===================================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ2-20-2
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
using ZooERP.Application.Interfaces;
using ZooERP.ConsoleApp.UI;

namespace ZooERP.ConsoleApp
{
    /// <summary>
    /// Корневой класс приложения (Composition Root), ответственный за инициализацию
    /// основных сервисов и запуск главного цикла приложения.
    /// </summary>
    public class AppHost
    {
        // Зависимость от сервиса бизнес-логики (Application Layer).
        private readonly IZooService _zooService;
        // Зависимость от сервиса пользовательского интерфейса (UI Layer).
        private readonly IConsoleUI _consoleUI;

        /// <summary>
        /// Конструктор, реализующий принцип внедрения зависимостей (Dependency Injection).
        /// </summary>
        /// <param name="zooService">Экземпляр сервиса бизнес-логики.</param>
        /// <param name="consoleUI">Экземпляр сервиса UI.</param>
        // Зависимости внедряются через конструктор
        public AppHost(IZooService zooService, IConsoleUI consoleUI)
        {
            _zooService = zooService;
            _consoleUI = consoleUI;
        }

        /// <summary>
        /// Запускает выполнение приложения, определяя последовательность инициализации и работы.
        /// </summary>
        public void Run()
        {
            // Этап 1: Предзагрузка данных
            // Инициализация системы начальным набором данных для демонстрации.
            _consoleUI.PrepopulateData(_zooService);
            
            // Этап 2: Запуск главного меню
            // Передача управления пользовательскому интерфейсу для начала интерактивной сессии.
            _consoleUI.RunMainMenu(_zooService);
        }
    }
}