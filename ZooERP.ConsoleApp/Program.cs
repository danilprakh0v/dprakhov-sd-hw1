/*
 * Проект: ZooERP
 * Файл: Program.cs
 * Расположение: ZooERP.ConsoleApp/
 * Назначение: Точка входа в приложение и корень композиции (Composition Root).
 * ============================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
using Microsoft.Extensions.DependencyInjection;
using System.Text;
using ZooERP.Application.Interfaces;
using ZooERP.Application.Services;
using ZooERP.Core.Interfaces;
using ZooERP.Infrastructure.Services;
using ZooERP.ConsoleApp.UI;

namespace ZooERP.ConsoleApp
{
    /// <summary>
    /// Главный класс приложения, содержащий точку входа - (Main).
    /// Отвечает за конфигурацию и построение контейнера внедрения зависимостей - (DI Container).
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Точка входа в консольное приложение.
        /// </summary>
        /// <param name="args"> Аргументы командной строки (в данном приложении не используются). </param>
        public static void Main(string[] args)
        {
            // Первичная настройка консоли для корректного отображения заголовка и кодировки.
            Console.Title = "ZooERP";
            Console.OutputEncoding = Encoding.UTF8;
            
            // Инициализация стандартного DI-контейнера от Microsoft.
            var services = new ServiceCollection();
            // Делегирование регистрации всех зависимостей отдельному методу.
            ConfigureServices(services);
            // Построение провайдера служб на основе сконфигурированной коллекции.
            var serviceProvider = services.BuildServiceProvider();
            
            // Извлечение корневого объекта приложения (AppHost) из DI-контейнера.
            var app = serviceProvider.GetRequiredService<AppHost>();
            // Запуск основного цикла приложения.
            app.Run();
        }

        /// <summary>
        /// Конфигурирует коллекцию служб, регистрируя все необходимые зависимости приложения.
        /// </summary>
        /// <param name="services"> Коллекция служб для конфигурации. </param>
        private static void ConfigureServices(IServiceCollection services)
        {
            // Регистрация сервисов слоя Infrastructure.
            // AddSingleton гарантирует, что на всё приложение будет один экземпляр - VeterinaryClinic, и так далее.
            services.AddSingleton<IVeterinaryClinic, VeterinaryClinic>();
            
            // Регистрация сервисов слоя Application.
            services.AddSingleton<IZooService, ZooService>();
            
            // Регистрация сервисов слоя UI (Presentation).
            services.AddSingleton<IConsoleUI, ConsoleUI>();
            
            // Регистрация управляющего класса AppHost.
            services.AddSingleton<AppHost>();
        }
    }
}