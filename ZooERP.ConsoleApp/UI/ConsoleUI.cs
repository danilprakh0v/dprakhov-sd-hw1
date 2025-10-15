/*
 * Проект: ZooERP
 * Файл: ConsoleUI.cs
 * Расположение: ZooERP.ConsoleApp/UI/
 * Назначение: Класс, инкапсулирующий всю логику по взаимодействию с пользователем в консоли.
 * ==========================================================================================
 * Дисциплина: "Конструирование программного обеспечения"
 * Группа: БПИ246-1
 * Студент: Прахов Данил
 * Дата: 14.10.2025
 */
using System.Text;
using ZooERP.Application.Interfaces;
using ZooERP.Core.Entities;
using ZooERP.Core.Entities.Animals;

namespace ZooERP.ConsoleApp.UI
{
    /// <summary>
    /// Реализует пользовательский интерфейс для консольного приложения.
    /// Отвечает за отображение меню, обработку ввода пользователя и форматирование вывода.
    /// </summary>
    public class ConsoleUI : IConsoleUI
    {
        /// <summary>
        /// Запускает главный цикл отображения меню и обработки действий пользователя.
        /// </summary>
        /// <param name="zooService"> Сервис бизнес-логики для выполнения операций. </param>
        public void RunMainMenu(IZooService zooService)
        {
            // --- Конфигурация вложенного меню для добавления животных ---
            var addAnimalMenu = new Menu("Выбор типа животного");
            addAnimalMenu.AddItem("Тигр", () => CreateAndAcceptAnimalUI(zooService, typeof(Tiger)));
            addAnimalMenu.AddItem("Волк", () => CreateAndAcceptAnimalUI(zooService, typeof(Wolf)));
            addAnimalMenu.AddItem("Кролик", () => CreateAndAcceptAnimalUI(zooService, typeof(Rabbit)));
            addAnimalMenu.AddItem("Обезьяна", () => CreateAndAcceptAnimalUI(zooService, typeof(Monkey)));
            addAnimalMenu.AddSeparator();
            addAnimalMenu.AddItem("Назад в главное меню", Menu.GoBackAction);

            // --- Конфигурация вложенного меню для добавления инвентаря ---
            var addThingMenu = new Menu("Выбор типа инвентаря");
            addThingMenu.AddItem("Стол", () => CreateAndAcceptThingUI(zooService, typeof(Table)));
            addThingMenu.AddItem("Компьютер", () => CreateAndAcceptThingUI(zooService, typeof(Computer)));
            addThingMenu.AddItem("Другое", () => CreateAndAcceptThingUI(zooService, typeof(Thing)));
            addThingMenu.AddSeparator();
            addThingMenu.AddItem("Назад в главное меню", Menu.GoBackAction);

            // --- Конфигурация главного меню ---
            var mainMenu = new Menu("ERP Московского Зоопарка", isMainMenu: true);
            // Предикат для динамической активации/деактивации пунктов меню.
            Func<bool> hasContent = () => zooService.InventoryItems.Any();

            mainMenu.AddItem("1. Принять новое животное...", null, addAnimalMenu);
            mainMenu.AddItem("2. Принять инвентарь...", null, addThingMenu);
            // Пункты меню, доступные только при наличии инвентарных записей.
            mainMenu.AddItem("3. Сформировать отчёт по питанию", () => DisplayFoodReportUI(zooService), isEnabled: hasContent);
            mainMenu.AddItem("4. Показать животных для контактного зоопарка", () => DisplayPettingZooUI(zooService), isEnabled: hasContent);
            mainMenu.AddItem("5. Показать инвентарный отчет", () => DisplayInventoryReportUI(zooService), isEnabled: hasContent);
            mainMenu.AddSeparator();
            mainMenu.AddItem("6. Выход", Menu.ExitProgram);

            // Запуск отображения и обработки меню.
            mainMenu.Display();
        }

        #region UI Methods

        // Метод реализует UI-логику для создания и последующей регистрации животного.
        private static void CreateAndAcceptAnimalUI(IZooService zooService, Type animalType)
        {
            // Запрос и валидация имени.
            string name = DrawAndReadForField("Введите имя", animalType);
            if (string.IsNullOrWhiteSpace(name)) { ShowError("Имя не может быть пустым."); return; }

            // Запрос и валидация состояния здоровья.
            string isHealthyStr = DrawAndReadForField("Животное здорово? (y/n)", animalType, ("Имя", name));
            if (isHealthyStr?.Trim().ToLower() != "y" && isHealthyStr?.Trim().ToLower() != "n")
            {
                ShowError("Некорректный ввод!\nВведите 'y' или 'n'.");
                return;
            }
            var isHealthy = isHealthyStr == "y";

            Animal? newAnimal = null;
            try
            {
                // Динамическое создание экземпляра животного в зависимости от его типа.
                // Для травоядных (Herbo) запрашивается дополнительный параметр "доброты".
                if (typeof(Herbo).IsAssignableFrom(animalType))
                {
                    string kindnessStr = DrawAndReadForField("Введите уровень доброты (1-10)", animalType, ("Имя", name), ("Здоровье (y/n)", isHealthyStr));
                    if (!int.TryParse(kindnessStr, out int kindness))
                    {
                        ShowError("Неверный формат числа для доброты!");
                        return;
                    }
                    // Динамическое создание экземпляра с помощью Activator.CreateInstance.
                    newAnimal = (Animal)Activator.CreateInstance(animalType, name, isHealthy, kindness)!;
                }
                else 
                {
                    newAnimal = (Animal)Activator.CreateInstance(animalType, name, isHealthy)!;
                }
            }
            catch (Exception ex)
            {
                // Обработка исключений, которые могут возникнуть при создании объекта - (например, ошибки в конструкторе).
                ShowError($"Не удалось создать животное: {ex.InnerException?.Message ?? ex.Message}");
                return;
            }
            
            Console.Clear();
            DrawBoxedHeader($"Результат приема: {animalType.Name}");
            // Передача созданного животного в сервис для обработки.
            string result = zooService.AcceptAnimal(newAnimal);
            Console.WriteLine();
            // Цветовая индикация результата операции.
            Console.ForegroundColor = result.Contains("УСПЕХ") ? ConsoleColor.Green : ConsoleColor.Red;
            // Перенос длинного текста для корректного отображения.
            var wrappedResult = WrapText(result, 76);
            foreach (var line in wrappedResult)
            {
                Console.WriteLine(line);
            }
            Console.ResetColor();
        }

        // Реализует UI-логику для создания и регистрации инвентарной единицы.
        private static void CreateAndAcceptThingUI(IZooService zooService, Type thingType)
        {
            string name = DrawAndReadForField($"Введите наименование для '{thingType.Name}'", thingType);
            if (string.IsNullOrWhiteSpace(name)) { ShowError("Наименование не может быть пустым."); return; }

            // Динамическое создание и добавление инвентаря.
            var newItem = (IInventory)Activator.CreateInstance(thingType, name)!;
            zooService.AddInventoryItem(newItem);
            
            Console.Clear();
            DrawBoxedHeader($"Результат приема инвентаря", 80);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[ИНВЕНТАРЬ] УСПЕХ: {newItem.Name} (ИН: {newItem.InventoryNumber}) добавлен на баланс."); 
            Console.ResetColor();
        }
        
        // Отображает отчёт по питанию, полученный от сервиса.
        private static void DisplayFoodReportUI(IZooService zooService)
        {
            Console.Clear();
            DrawBoxedContent("Отчёт по питанию", zooService.GenerateFoodReport(), ConsoleColor.Yellow);
        }
        
        // Отображает список животных, подходящих для контактного зоопарка.
        private static void DisplayPettingZooUI(IZooService zooService)
        {
            Console.Clear();
            var pettingAnimals = zooService.GetPettingZooAnimals().ToList();
            var content = new StringBuilder();
            if (pettingAnimals.Any())
            {
                foreach (var animal in pettingAnimals) content.AppendLine($"{animal} (Доброта: {animal.Kindness})");
            }
            else
            {
                content.AppendLine("Нет подходящих животных.");
            }
            DrawBoxedContent("Животные для контактного зоопарка - (доброта > 5)", content.ToString(), ConsoleColor.Magenta);
        }

        // Отображает полный инвентарный отчет.
        private static void DisplayInventoryReportUI(IZooService zooService)
        {
            Console.Clear();
            DrawBoxedContent("Инвентарный отчет", zooService.GenerateInventoryReport(), ConsoleColor.Green);
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Выполняет предварительное заполнение системы тестовыми данными.
        /// </summary>
        /// <param name="zooService"> Сервис для добавления данных. </param>
        public void PrepopulateData(IZooService zooService)
        {
            Console.Clear();
            DrawBoxedHeader("Выполнение предварительной загрузки данных...", 80);

            var prepopulateLog = new StringBuilder();
            
            // Добавление инвентаря.
            var wheelbarrow = new Thing("Садовая тачка");
            zooService.AddInventoryItem(wheelbarrow);
            prepopulateLog.AppendLine($"[ИНВЕНТАРЬ] Добавлен: {wheelbarrow.Name} (ИН: {wheelbarrow.InventoryNumber})");
            
            var shovel = new Thing("Лопата");
            zooService.AddInventoryItem(shovel);
            prepopulateLog.AppendLine($"[ИНВЕНТАРЬ] Добавлен: {shovel.Name} (ИН: {shovel.InventoryNumber})");
            
            // Добавление животных с различными параметрами.
            prepopulateLog.AppendLine(zooService.AcceptAnimal(new Tiger("Шерхан", true)));
            prepopulateLog.AppendLine(zooService.AcceptAnimal(new Wolf("Серый", false)));
            prepopulateLog.AppendLine(zooService.AcceptAnimal(new Rabbit("Роджер", true, 8)));
            prepopulateLog.AppendLine(zooService.AcceptAnimal(new Monkey("Абу", true, 4)));
            
            Console.WriteLine();
            DrawBoxedContent("Лог предварительной загрузки", prepopulateLog.ToString(), ConsoleColor.DarkCyan);
            Console.WriteLine("\nНажмите любую клавишу для перехода в главное меню...");
            Console.ReadKey();
        }
        
        // Вспомогательный метод для отрисовки заголовка в рамке.
        public static void DrawBoxedHeader(string title, int width = 60)
        {
            Console.WriteLine("╔" + new string('═', width - 2) + "╗");
            string titleLine = "║" + PadCenter(title, width - 2) + "║";
            // Цветовое выделение самого текста заголовка.
            Console.Write(titleLine.Substring(0, titleLine.IndexOf(title, StringComparison.Ordinal)));
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.Write(title);
            Console.ResetColor();
            Console.WriteLine(titleLine.Substring(titleLine.IndexOf(title, StringComparison.Ordinal) + title.Length));
            Console.WriteLine("╠" + new string('═', width - 2) + "╣");
        }

        // Вспомогательный метод для отрисовки контента внутри рамки с заголовком.
        private static void DrawBoxedContent(string title, string content, ConsoleColor dataColor)
        {
            const int width = 80;
            DrawBoxedHeader(title, width);
            
            // Разделение контента на строки для последующей обработки и переноса.
            var initialLines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.None);
            
            foreach (var initialLine in initialLines)
            {
                if (string.IsNullOrWhiteSpace(initialLine)) continue;
                
                // Определение, является ли строка заголовком таблицы для специальной окраски.
                bool isHeader = (initialLine.Contains("ИН:") && initialLine.Contains("|")) || initialLine.Contains("---|");
                ConsoleColor currentLineColor = isHeader ? ConsoleColor.Cyan : dataColor;

                // Перенос слишком длинных строк.
                var wrappedLines = WrapText(initialLine, width - 4);
                foreach (var line in wrappedLines)
                {
                    Console.Write("║ ");
                    Console.ForegroundColor = currentLineColor;
                    Console.Write(line.PadRight(width - 4));
                    Console.ResetColor();
                    Console.WriteLine(" ║");
                }
            }

            Console.WriteLine("╚" + new string('═', width - 2) + "╝");
        }

        // Утилита для центрирования текста в строке заданной ширины.
        private static string PadCenter(string text, int width)
        {
            if (string.IsNullOrEmpty(text) || text.Length >= width) return text.Substring(0, width);
            int padding = (width - text.Length) / 2;
            return text.PadLeft(text.Length + padding).PadRight(width);
        }
        
        // Комбинированный метод для отрисовки UI и чтения ввода пользователя для одного поля.
        private static string DrawAndReadForField(string prompt, Type itemType, params (string Label, string Value)[] fields)
        {
            const int width = 80;
            Console.Clear();
            DrawBoxedHeader($"Прием нового животного: {itemType.Name}", width);

            // Отображение уже введенных ранее данных.
            foreach (var (label, value) in fields)
            {
                if (!string.IsNullOrEmpty(value))
                {
                    Console.Write("║ ");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write($"{label,-30}: {value}".PadRight(width - 4));
                    Console.ResetColor();
                    Console.WriteLine(" ║");
                }
            }
            
            // Вывод приглашения к вводу.
            Console.Write("║ ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(prompt.PadRight(30) + ": ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            string input = Console.ReadLine() ?? "";
            Console.ResetColor();
            return input;
        }

        // Стандартизированный вывод сообщения об ошибке.
        private static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ОШИБКА] {message}");
            Console.ResetColor();
        }
        
        // Утилита для переноса текста по словам на несколько строк для заданной максимальной ширины.
        private static List<string> WrapText(string text, int maxWidth)
        {
            if (string.IsNullOrWhiteSpace(text)) return new List<string>();

            var lines = new List<string>();
            var words = text.Split(' ');
            var currentLine = new StringBuilder();

            foreach (var word in words)
            {
                // Если добавление следующего слова превысит лимит, текущую строку завершаем.
                if (currentLine.Length > 0 && currentLine.Length + word.Length + 1 > maxWidth)
                {
                    lines.Add(currentLine.ToString());
                    currentLine.Clear();
                }

                // Обработка слов, которые сами по себе длиннее максимальной ширины строки.
                if (word.Length > maxWidth)
                {
                    if (currentLine.Length > 0)
                    {
                        lines.Add(currentLine.ToString());
                        currentLine.Clear();
                    }
                    var tempWord = word;
                    while (tempWord.Length > maxWidth)
                    {
                        lines.Add(tempWord.Substring(0, maxWidth));
                        tempWord = tempWord.Substring(maxWidth);
                    }
                    if (tempWord.Length > 0)
                    {
                        currentLine.Append(tempWord);
                    }
                }
                else
                {
                    // Добавление слова к текущей строке.
                    if (currentLine.Length > 0) currentLine.Append(" ");
                    currentLine.Append(word);
                }
            }

            // Добавление последней собранной строки.
            if (currentLine.Length > 0)
            {
                lines.Add(currentLine.ToString());
            }

            return lines;
        }
        
        #endregion
    }
}