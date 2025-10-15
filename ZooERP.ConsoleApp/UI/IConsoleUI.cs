/*
 * Проект: ZooERP
 * Файл: IConsoleUI.cs
 * Расположение: ZooERP.ConsoleApp/UI/
 * Назначение: Интерфейс для сервиса, отвечающего за пользовательский интерфейс в консоли.
 * =======================================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */

using ZooERP.Application.Interfaces;

namespace ZooERP.ConsoleApp.UI
{
    /// <summary>
    /// Определяет контракт для сервиса, отвечающего за весь
    /// жизненный цикл пользовательского интерфейса в консоли.
    /// </summary>
    public interface IConsoleUI
    {
        /// <summary>
        /// Выполняет и отображает процесс предварительной загрузки данных.
        /// </summary>
        /// <param name="zooService">Сервис приложения для выполнения операций.</param>
        void PrepopulateData(IZooService zooService);

        /// <summary>
        /// Запускает главный цикл интерактивного меню.
        /// </summary>
        /// <param name="zooService">Сервис приложения для выполнения операций.</param>
        void RunMainMenu(IZooService zooService);
    }
}