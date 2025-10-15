/*
 * Проект: ZooERP
 * Файл: Menu.cs
 * Расположение: ZooERP.ConsoleApp/UI/
 * Назначение: Класс для создания и управления интерактивным консольным меню.
 * ==========================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
namespace ZooERP.ConsoleApp.UI
{
    /// <summary>
    /// Инкапсулирует логику для создания, отображения и управления интерактивным консольным меню.
    /// </summary>
    public class Menu
    {
        // Внутренняя коллекция, хранящая все пункты данного меню.
        private readonly List<MenuItem> _items = new();
        // Индекс текущего выбранного (подсвеченного) пункта меню.
        private int _selectedIndex;
        // Заголовок, отображаемый над меню.
        private readonly string _title;
        // Флаг, определяющий, является ли это меню главным (влияет на поведение клавиши Escape).
        private readonly bool _isMainMenu;

        /// <summary>
        /// Инициализирует новый экземпляр класса Menu.
        /// </summary>
        /// <param name="title">Заголовок меню.</param>
        /// <param name="isMainMenu">True, если это главное меню приложения.</param>
        public Menu(string title, bool isMainMenu = false)
        {
            _title = title;
            _isMainMenu = isMainMenu;
        }

        /// <summary>
        /// Добавляет новый пункт в меню.
        /// </summary>
        /// <param name="text">Отображаемый текст пункта.</param>
        /// <param name="action">Действие, выполняемое при выборе пункта.</param>
        /// <param name="subMenu">Вложенное меню, которое откроется при выборе.</param>
        /// <param name="isEnabled">Предикат, определяющий доступность пункта.</param>
        public void AddItem(string text, Action? action = null, Menu? subMenu = null, Func<bool>? isEnabled = null)
        {
            _items.Add(new MenuItem(text, action, subMenu, isEnabled));
        }
        
        /// <summary>
        /// Добавляет визуальный разделитель в список пунктов меню.
        /// </summary>
        public void AddSeparator()
        {
            _items.Add(new MenuItem("", isSeparator: true));
        }

        /// <summary>
        /// Запускает основной цикл отображения и обработки взаимодействия с меню.
        /// </summary>
        public void Display()
        {
            // Если в меню нет активных пунктов, отображение не требуется.
            if (!_items.Any(it => it.IsEnabled && !it.IsSeparator)) return;

            // Инициализация: находит первый доступный для выбора пункт.
            while (!_items[_selectedIndex].IsEnabled || _items[_selectedIndex].IsSeparator)
            {
                _selectedIndex = (_selectedIndex + 1) % _items.Count;
            }
            
            // Главный цикл обработки ввода пользователя.
            while (true)
            {
                Console.Clear();
                DrawMenu();
                ConsoleKeyInfo key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        MoveSelection(-1); // Перемещение выбора вверх.
                        break;
                    case ConsoleKey.DownArrow:
                        MoveSelection(1); // Перемещение выбора вниз.
                        break;
                    case ConsoleKey.Enter:
                        MenuItem selectedItem = _items[_selectedIndex];
                        if (!selectedItem.IsEnabled) continue; // Игнорирование выбора неактивного пункта.
                        
                        // Если действие - это возврат, прерываем цикл и выходим из текущего меню.
                        if (selectedItem.Action == GoBackAction) return;

                        Console.Clear();
                        // Вызов связанного действия и/или отображение вложенного меню.
                        selectedItem.Action?.Invoke();
                        selectedItem.SubMenu?.Display();

                        // Пауза после выполнения действия, чтобы пользователь мог увидеть результат.
                        if (selectedItem.Action != null && selectedItem.SubMenu == null)
                        {
                            Console.Write("\nНажмите любую клавишу для возврата...");
                            Console.ReadKey(true);
                        }
                        break;
                    case ConsoleKey.Escape:
                        // По клавише Escape выходим из программы (если это главное меню) или возвращаемся на уровень выше.
                        if (_isMainMenu) ExitProgram();
                        return;
                }
            }
        }

        // Управляет изменением _selectedIndex, пропуская неактивные пункты и разделители.
        private void MoveSelection(int direction)
        {
            if (!_items.Any(it => it.IsEnabled && !it.IsSeparator)) return;
            int originalIndex = _selectedIndex;
            do
            {
                // Циклическое смещение индекса в заданном направлении.
                _selectedIndex = (_selectedIndex + direction + _items.Count) % _items.Count;
            } while ((!_items[_selectedIndex].IsEnabled || _items[_selectedIndex].IsSeparator) && _selectedIndex != originalIndex);
        }
        
        /// <summary>
        /// Статическое действие-маркер для обозначения возврата из подменю.
        /// </summary>
        public static void GoBackAction() { }

        // Отрисовывает меню в консоли, включая рамку, заголовок и пункты.
        private void DrawMenu()
        {
            const int width = 60;
            ConsoleUI.DrawBoxedHeader(_title);

            for (int i = 0; i < _items.Count; i++)
            {
                var item = _items[i];
                Console.Write("║");

                if (item.IsSeparator)
                {
                    // Отрисовка разделителя.
                    Console.Write("".PadRight(width - 2));
                }
                else
                {
                    string text = " " + item.Text;
                    // Специальное форматирование для выделенного пункта.
                    if (i == _selectedIndex)
                    {
                        Console.Write("    ");
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.Write("o-->");
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(" ✓ ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write(text.PadRight(width - 13));
                    }
                    else
                    {
                        // Стандартное форматирование: белый для активных, серый для неактивных.
                        Console.ForegroundColor = item.IsEnabled ? ConsoleColor.White : ConsoleColor.DarkGray;
                        Console.Write("".PadRight(10) + text.PadRight(width - 12));
                    }
                    Console.ResetColor();
                }
                Console.WriteLine("║");
            }
            Console.WriteLine("╚" + new string('═', width - 2) + "╝");
            Console.WriteLine("\nНаведитесь на соответствующий пункт и нажмите Enter:");
        }

        /// <summary>
        /// Статический метод для корректного завершения работы приложения.
        /// </summary>
        public static void ExitProgram()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Сеанс работы с ZooERP успешно завершён!");
            Console.ResetColor();
            Environment.Exit(0);
        }
    }   
}