/*
 * Проект: ZooERP
 * Файл: MenuItem.cs
 * Расположение: ZooERP.ConsoleApp/UI/
 * Назначение: Представляет класс элемента в консольном меню.
 * ==========================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
namespace ZooERP.ConsoleApp.UI
{
    /// <summary>
    /// Класс-модель, представляющий один пункт в объекте Menu.
    /// Хранит всю необходимую информацию для отображения и выполнения действия.
    /// </summary>
    public class MenuItem
    {
        /// <summary>
        /// Текст, отображаемый для данного пункта меню.
        /// </summary>
        public string Text { get; }
        
        /// <summary>
        /// Делегат Action, который будет вызван при выборе этого пункта. Может быть null.
        /// </summary>
        public Action? Action { get; }

        /// <summary>
        /// Ссылка на вложенное меню, которое будет отображено при выборе этого пункта. Может быть null.
        /// </summary>
        public Menu? SubMenu { get; }
        
        /// <summary>
        /// Вычисляемое свойство, определяющее, доступен ли пункт меню для выбора.
        /// Возвращает результат выполнения IsEnabledDelegate или true, если делегат не задан.
        /// </summary>
        public bool IsEnabled => IsEnabledDelegate?.Invoke() ?? true;

        /// <summary>
        /// Делегат Func (bool), позволяющий динамически определять доступность пункта меню.
        /// </summary>
        public Func<bool>? IsEnabledDelegate { get; }

        /// <summary>
        /// Флаг, указывающий, является ли данный элемент визуальным разделителем.
        /// </summary>
        public bool IsSeparator { get; }

        /// <summary>
        /// Инициализирует новый экземпляр класса MenuItem с заданными параметрами.
        /// </summary>
        /// <param name="text">Отображаемый текст.</param>
        /// <param name="action">Действие при выборе.</param>
        /// <param name="subMenu">Вложенное меню.</param>
        /// <param name="isEnabled">Делегат для определения доступности.</param>
        /// <param name="isSeparator">Является ли элемент разделителем.</param>
        public MenuItem(string text, Action? action = null, Menu? subMenu = null, Func<bool>? isEnabled = null, bool isSeparator = false)
        {
            Text = text;
            Action = action;
            SubMenu = subMenu;
            IsEnabledDelegate = isEnabled;
            IsSeparator = isSeparator;
        }
    }
}