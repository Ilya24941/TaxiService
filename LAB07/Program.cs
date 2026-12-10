    using System;
    using System.Globalization;
    using System.Text;

    namespace TaxiService
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.OutputEncoding = Encoding.UTF8;

                const int Capacity = 100;
                double[] values = new double[Capacity];

                int count = 0;

                // Поїздки: паралельні масиви, одна поїздка = один індекс у всіх
                const int TripCapacity = 100;
                int[] tripIds = new int[TripCapacity];
                string[] drivers = new string[TripCapacity];
                DateTime[] tripTimes = new DateTime[TripCapacity];
                string[] pickups = new string[TripCapacity];
                string[] destinations = new string[TripCapacity];
                double[] distances = new double[TripCapacity];
                double[] tariffs = new double[TripCapacity];
                int[] paymentCodes = new int[TripCapacity];
                int tripCount = 0; // скільки поїздок зберігається
                int nextTripId = 1; // наступний номер поїздки                   

                bool running = true;
                while (running)
                {
                    ShowMenu();
                    string choice = Console.ReadLine();
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            ShowAbout();
                            Pause();
                            break;
                        case "2":
                            ShowCostTable();
                            Pause();
                            break;
                        case "3":
                            ShowRevenueTable();
                            Pause();
                            break;
                        case "4":
                            AddValue(values, ref count,
                                ReadDouble("Вартість поїздки, грн (від 0 до 10000): ", 0, 10000), Capacity);
                            Pause();
                            break;
                        case "5":
                            PrintValues(values, count);
                            Pause();
                            break;
                        case "6":
                            RemoveAt(values, ref count, ReadInt("Номер для видалення: ", 1, Capacity) - 1);
                            Pause();
                            break;
                        case "7":
                            ShowStatistics(values, count);
                            Pause();
                            break;
                        case "8":
                            ShowPassingDemo();
                            Pause();
                            break;
                        case "9":
                            PrintTrips(tripIds, drivers, tripTimes, pickups, destinations, distances, tariffs,
                                paymentCodes, tripCount);
                            Pause();
                            break;
                        case "11":
                            SeedTrips(tripIds, drivers, tripTimes, pickups, destinations, distances, tariffs,
                                paymentCodes,
                                ref tripCount, ref nextTripId, TripCapacity);
                            Pause();
                            break;
                        case "10":
                            AddTrip(tripIds, drivers, tripTimes, pickups, destinations, distances, tariffs,
                                paymentCodes,
                                ref tripCount, ref nextTripId, TripCapacity);
                            Pause();
                            break;
                        case "0":
                            running = false;
                            Console.WriteLine("До побачення.");
                            break;
                        default:
                            Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                            Pause();
                            break;
                    }
                }
            }

            // Виводить головне меню
            static void ShowMenu()
            {
                Console.WriteLine("=== Служба таксі ===");
                Console.WriteLine("1 — довідка про програму");
                Console.WriteLine("2 — вартість поїздки залежно від відстані");
                Console.WriteLine("3 — виторг водіїв по днях");
                Console.WriteLine("4 — додати вартість поїздки");
                Console.WriteLine("5 — показати всі значення");
                Console.WriteLine("6 — видалити за номером");
                Console.WriteLine("7 — статистика");
                Console.WriteLine("8 — дослід: значимі й посилальні типи");
                Console.WriteLine("9 — показати всі поїздки");
                Console.WriteLine("10 — додати поїздку");
                Console.WriteLine("11 — заповнити тестовими поїздками");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");
            }

            // Пауза й очищення екрана після кожної дії
            static void Pause()
            {
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey(true);
                Console.Clear();
            }

            // Довідка: тема, сутність, поля з типами
            static void ShowAbout()
            {
                Console.WriteLine("Тема: Служба таксі (№13).");
                Console.WriteLine("Головна сутність: Поїздка. Полів: 8.");
                Console.WriteLine("Довідник: Спосіб оплати.");
                Console.WriteLine();
                Console.WriteLine("Поля сутності «Поїздка»:");
                Console.WriteLine("  int      — номер (призначає програма)");
                Console.WriteLine("  string   — водій");
                Console.WriteLine("  DateTime — дата й час");
                Console.WriteLine("  string   — адреса подачі");
                Console.WriteLine("  string   — адреса призначення");
                Console.WriteLine("  double   — відстань, км");
                Console.WriteLine("  double   — тариф за км");
                Console.WriteLine("  int      — код способу оплати (з довідника)");
                Console.WriteLine();
                Console.WriteLine("Підсумкова величина: виторг по кожному водію за зміну.");
            }

            // Табулювання: вартість поїздки залежно від відстані
            // Вартість поїздки вдень: посадка + тариф за км
            static double CalculateTripCost(double distanceKm, double boarding, double tariff)
            {
                return boarding + tariff * distanceKm;
            }

            // Вартість уночі: денна вартість із коефіцієнтом
            static double CalculateNightCost(double dayCost, double nightRate)
            {
                return dayCost * nightRate;
            }


            // Питає межі й крок, потім виводить таблицю
            static void ShowCostTable()
            {
                Console.WriteLine("Вартість поїздки залежно від відстані");
                double from = ReadDouble("Початок, км (від 0 до 100): ", 0, 100);
                double to = ReadDouble($"Кінець, км (від {from} до 100): ", from, 100);
                double step = ReadDouble("Крок, км (від 0,5 до 50): ", 0.5, 50);
                Console.WriteLine();

                PrintCostTable(from, to, step);
            }

            // Табулювання: початок, кінець і крок приходять параметрами
            static void PrintCostTable(double from, double to, double step)
            {
                double boarding = 50.0;
                double tariff = 18.0;
                double nightRate = 1.25;

                Console.WriteLine($"{"Км",8}{"День, грн",14}{"Ніч, грн",14}");
                Console.WriteLine(new string('-', 36));


                for (double x = from; x <= to + 1e-9; x += step)
                {
                    double day = CalculateTripCost(x, boarding, tariff);
                    double night = CalculateNightCost(day, nightRate);
                    Console.WriteLine($"{x,8:F2}{day,14:F2}{night,14:F2}");
                }
            }

            // Читає додатне ціле в діапазоні 1..max; false — якщо ввід неправильний
            // Читає ціле число в межах [min; max], питає знову, доки ввід не підійде
            static int ReadInt(string prompt, int min, int max)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string text = Console.ReadLine();

                    int value;
                    if (!int.TryParse(text, out value))
                    {
                        Console.WriteLine("Помилка: це не ціле число. Спробуйте ще раз.");
                    }
                    else if (value < min || value > max)
                    {
                        Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    }
                    else
                    {
                        return value;
                    }
                }
            }

            // Читає дробове число в межах [min; max], питає знову, доки ввід не підійде
            static double ReadDouble(string prompt, double min, double max)
            {
                // Приймаємо і крапку, і кому, незалежно від налаштувань Windows
                string separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

                while (true)
                {
                    Console.Write(prompt);
                    string text = Console.ReadLine();
                    if (text != null)
                    {
                        text = text.Trim().Replace(".", separator).Replace(",", separator);
                    }

                    double value;
                    if (!double.TryParse(text, out value) || double.IsNaN(value) || double.IsInfinity(value))
                    {
                        Console.WriteLine("Помилка: це не число. Спробуйте ще раз.");
                    }
                    else if (value < min || value > max)
                    {
                        Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    }
                    else
                    {
                        return value;
                    }
                }
            }

            // Таблиця на два входи: рядки — водії, стовпці — дні, підсумки по краях
            // Виторг водія за день (поки що умовна формула, даних ще немає)
            static int CalculateRevenue(int driver, int day)
            {
                return (driver * 3 + day * 2) * 10;
            }

            // Питає розміри таблиці, потім виводить її
            static void ShowRevenueTable()
            {
                int rows = ReadInt("Кількість водіїв (рядків), від 1 до 20: ", 1, 20);
                int cols = ReadInt("Кількість днів (стовпців), від 1 до 10: ", 1, 10);
                Console.WriteLine();

                PrintRevenueTable(rows, cols);
            }

            // Шапка таблиці виторгу
            static void PrintRevenueHeader(int cols)
            {
                Console.Write($"{"",10}");
                for (int col = 1; col <= cols; col++)
                {
                    Console.Write($"{"День " + col,8}");
                }

                Console.WriteLine($"{"Разом",10}");
            }

            // Таблиця на два входи: рядки — водії, стовпці — дні, підсумки по краях
            static void PrintRevenueTable(int rows, int cols)
            {
                int[] colSums = new int[cols]; // суми по стовпцях
                int grandTotal = 0;

                Console.WriteLine("Виторг водіїв по днях, грн");
                PrintRevenueHeader(cols);

                for (int row = 1; row <= rows; row++)
                {
                    Console.Write($"{"Водій " + row,-10}");
                    int rowSum = 0; // обнуляємо для кожного нового рядка

                    for (int col = 1; col <= cols; col++)
                    {
                        int value = CalculateRevenue(row, col);
                        Console.Write($"{value,8}");
                        rowSum += value;
                        colSums[col - 1] += value;
                    }

                    Console.WriteLine($"{rowSum,10}");
                    grandTotal += rowSum;
                }

                // Рядок підсумків тієї самої ширини, що й таблиця
                Console.Write($"{"Разом",-10}");
                for (int col = 0; col < cols; col++)
                {
                    Console.Write($"{colSums[col],8}");
                }

                Console.WriteLine($"{grandTotal,10}");
            }

            // ===================== Робота з масивом (лаба 9) =====================

            // Додає значення в масив. Масив іде без ref (він посилальний),
            // а лічильник — з ref, щоб зміна була видна в Main
            static void AddValue(double[] values, ref int count, double newValue, int capacity)
            {
                if (count == capacity)
                {
                    Console.WriteLine("Місця більше немає.");
                    return;
                }

                values[count] = newValue;
                count++;
                Console.WriteLine("Додано.");
            }

            // Виводить значення таблицею з номерами; масив тільки читається
            static void PrintValues(double[] values, int count)
            {
                if (count == 0)
                {
                    Console.WriteLine("Масив порожній.");
                    return;
                }

                Console.WriteLine($"{"№",4}{"Вартість, грн",16}");
                Console.WriteLine(new string('-', 20));
                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine($"{i + 1,4}{values[i],16:F2}");
                }

                Console.WriteLine($"Записів: {count}");
            }

            // Повертає через out найбільше значення та його номер (з 1).
            // Результат bool: false, якщо набір порожній
            static bool FindMax(double[] values, int count, out double max, out int number)
            {
                max = 0;
                number = 0;

                if (count == 0)
                {
                    return false;
                }

                max = values[0];
                number = 1;
                for (int i = 1; i < count; i++)
                {
                    if (values[i] > max)
                    {
                        max = values[i];
                        number = i + 1;
                    }
                }

                return true;
            }

            // Повертає через out суму та середнє
            static void Statistics(double[] values, int count, out double sum, out double average)
            {
                sum = 0;
                for (int i = 0; i < count; i++)
                {
                    sum += values[i];
                }

                // без перевірки count > 0 порожній набір дав би NaN
                average = count > 0 ? sum / count : 0;
            }

            // Виводить статистику; порожній набір обробляється окремо
            static void ShowStatistics(double[] values, int count)
            {
                if (count == 0)
                {
                    Console.WriteLine("Масив порожній, статистики немає.");
                    return;
                }

                Statistics(values, count, out double sum, out double average);
                Console.WriteLine($"Записів: {count}");
                Console.WriteLine($"Сума: {sum:F2} грн");
                Console.WriteLine($"Середня вартість: {average:F2} грн");

                if (FindMax(values, count, out double max, out int number))
                {
                    Console.WriteLine($"Найдорожча поїздка: №{number}, {max:F2} грн");
                }
            }
            // ===================== Дослід: значиме проти посилального =====================

            // Змінює копію: у Main нічого не зміниться
            static void TryChangeInt(int value)
            {
                value = value + 100;
            }

            // Змінює елемент того самого масиву: зміна буде видна в Main
            static void ChangeFirstElement(double[] array)
            {
                array[0] = array[0] + 100;
            }

            // Показує різницю до й після виклику обох методів
            static void ShowPassingDemo()
            {
                int price = 50;
                double[] prices = { 50, 70, 90 };

                Console.WriteLine("До виклику:");
                Console.WriteLine($"  int price = {price}");
                Console.WriteLine($"  prices[0] = {prices[0]}");

                TryChangeInt(price);
                ChangeFirstElement(prices);

                Console.WriteLine("Після виклику:");
                Console.WriteLine($"  int price = {price}");
                Console.WriteLine($"  prices[0] = {prices[0]}");
                Console.WriteLine();
                Console.WriteLine("int передався копією, тому price не змінився.");
                Console.WriteLine("Масив передався за посиланням, тому prices[0] змінився.");
            }

            // Видаляє елемент за індексом (з 0): зсуває хвіст ліворуч.
            // Масив без ref (посилальний), лічильник з ref, бо зменшується
            static void RemoveAt(double[] values, ref int count, int index)
            {
                if (index < 0 || index >= count)
                {
                    Console.WriteLine("Помилка: немає запису з таким номером.");
                    return;
                }

                for (int i = index; i < count - 1; i++)
                {
                    values[i] = values[i + 1];
                }

                count--;
                values[count] = 0; // очищаємо звільнену клітинку
                Console.WriteLine("Запис видалено.");
            }
            // ===================== Поїздки (лаба 10) =====================

            // Читає непорожній рядок (після Trim)
            static string ReadText(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string text = Console.ReadLine();
                    if (text != null && text.Trim().Length > 0)
                    {
                        return text.Trim();
                    }

                    Console.WriteLine("Помилка: рядок не може бути порожнім.");
                }
            }

            // Читає дату й час у форматі дд.мм.рррр гг:хх
            static DateTime ReadDateTime(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string text = Console.ReadLine();
                    if (DateTime.TryParseExact(text?.Trim(), "dd.MM.yyyy HH:mm",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                    {
                        return result;
                    }

                    Console.WriteLine("Помилка: потрібен формат дд.мм.рррр гг:хх, наприклад 15.12.2026 14:30.");
                }
            }

            // Єдине місце, де заповнюються ВСІ масиви: щоб індекси не розсинхронізувалися
            static void SaveTrip(int[] ids, string[] drivers, DateTime[] times, string[] pickups,
                string[] destinations, double[] distances, double[] tariffs, int[] paymentCodes,
                ref int count, ref int nextId,
                string driver, DateTime time, string pickup, string destination,
                double distance, double tariff, int paymentCode)
            {
                ids[count] = nextId;
                drivers[count] = driver;
                times[count] = time;
                pickups[count] = pickup;
                destinations[count] = destination;
                distances[count] = distance;
                tariffs[count] = tariff;
                paymentCodes[count] = paymentCode;

                count++; // лічильники збільшуємо ПІСЛЯ присвоєнь
                nextId++;
            }

            // Збирає поля з перевіркою й додає поїздку; номер призначає програма
            static void AddTrip(int[] ids, string[] drivers, DateTime[] times, string[] pickups,
                string[] destinations, double[] distances, double[] tariffs, int[] paymentCodes,
                ref int count, ref int nextId, int capacity)
            {
                // перевірка на заповненість — ДО введення
                if (count == capacity)
                {
                    Console.WriteLine("Сховище заповнене, додати поїздку неможливо.");
                    return;
                }

                // спершу збираємо все в локальні змінні, і лише потім пишемо в масиви
                string driver = ReadText("Водій: ");
                DateTime time = ReadDateTime("Дата й час (дд.мм.рррр гг:хх): ");
                string pickup = ReadText("Адреса подачі: ");
                string destination = ReadText("Адреса призначення: ");
                double distance = ReadDouble("Відстань, км (від 0,1 до 1000): ", 0.1, 1000);
                double tariff = ReadDouble("Тариф за км, грн (від 1 до 500): ", 1, 500);
                int paymentCode = ReadInt("Код способу оплати (1–3): ", 1, 3);

                SaveTrip(ids, drivers, times, pickups, destinations, distances, tariffs, paymentCodes,
                    ref count, ref nextId, driver, time, pickup, destination, distance, tariff, paymentCode);

                // count уже збільшено, тому останній запис — count - 1
                Console.WriteLine($"Додано поїздку №{ids[count - 1]}.");
            }

            // Виводить усі поїздки таблицею; масиви лише читаються
            static void PrintTrips(int[] ids, string[] drivers, DateTime[] times, string[] pickups,
                string[] destinations, double[] distances, double[] tariffs,
                int[] paymentCodes, int count)
            {
                if (count == 0)
                {
                    Console.WriteLine("Поїздок поки немає.");
                    return;
                }

                Console.WriteLine(
                    $"{"№",4}{"Водій",-14}{"Дата й час",-18}{"Подача",-20}{"Призначення",-20}{"Км",8}{"Тариф",8}{"Оплата",8}");
                Console.WriteLine(new string('-', 100));

                // перебираємо до count, а не до ids.Length
                for (int i = 0; i < count; i++)
                {
                    string when = times[i].ToString("dd.MM.yyyy HH:mm");
                    Console.WriteLine(
                        $"{ids[i],4}{drivers[i],-14}{when,-18}{pickups[i],-20}{destinations[i],-20}{distances[i],8:F1}{tariffs[i],8:F2}{paymentCodes[i],8}");
                }
                Console.WriteLine($"\nЗаписів: {count}.");

                Console.WriteLine("\nВиторг по кожному водію (відстань × тариф):");
                for (int i = 0; i < count; i++)
                {
                    bool seen = false; // чи вже виводили цього водія
                    for (int j = 0; j < i; j++)
                    {
                        if (drivers[j] == drivers[i])
                        {
                            seen = true;
                            break;
                        }
                    }

                    if (!seen)
                    {
                        Console.WriteLine($"  {drivers[i],-14}{DriverRevenue(drivers, distances, tariffs, count, drivers[i]),10:F2} грн");
                    }
                }
            }

            // Виторг одного водія: сума відстань × тариф по його поїздках
            static double DriverRevenue(string[] drivers, double[] distances, double[] tariffs, int count, string driver)
            {
                double sum = 0;
                for (int i = 0; i < count; i++)
                {
                    if (drivers[i] == driver)
                    {
                        sum += distances[i] * tariffs[i];
                    }
                }

                return sum;
            }
            // Додає 6 готових поїздок без запитань; усе записується через SaveTrip
            static void SeedTrips(int[] ids, string[] drivers, DateTime[] times, string[] pickups,
                string[] destinations, double[] distances, double[] tariffs, int[] paymentCodes,
                ref int count, ref int nextId, int capacity)
            {
                const int SeedCount = 6;

                if (count + SeedCount > capacity)
                {
                    Console.WriteLine("Не вистачає місця для тестових даних.");
                    return;
                }

                SaveTrip(ids, drivers, times, pickups, destinations, distances, tariffs, paymentCodes, ref count,
                    ref nextId,
                    "Іваненко", new DateTime(2026, 12, 10, 8, 15, 0), "вул. Корзо 5", "вул. Загорська 12", 7.5, 18, 1);
                SaveTrip(ids, drivers, times, pickups, destinations, distances, tariffs, paymentCodes, ref count,
                    ref nextId,
                    "Петренко", new DateTime(2026, 12, 10, 9, 40, 0), "пл. Театральна", "вокзал", 4.2, 20, 2);
                SaveTrip(ids, drivers, times, pickups, destinations, distances, tariffs, paymentCodes, ref count,
                    ref nextId,
                    "Іваненко", new DateTime(2026, 12, 10, 11, 5, 0), "вул. Минайська 3", "аеропорт", 12.8, 18, 1);
                SaveTrip(ids, drivers, times, pickups, destinations, distances, tariffs, paymentCodes, ref count,
                    ref nextId,
                    "Ковальчук", new DateTime(2026, 12, 10, 13, 30, 0), "вул. Капушанська", "пл. Народна", 3.1, 22, 3);
                SaveTrip(ids, drivers, times, pickups, destinations, distances, tariffs, paymentCodes, ref count,
                    ref nextId,
                    "Петренко", new DateTime(2026, 12, 10, 15, 20, 0), "вокзал", "вул. Собранецька 7", 5.6, 20, 1);
                SaveTrip(ids, drivers, times, pickups, destinations, distances, tariffs, paymentCodes, ref count,
                    ref nextId,
                    "Іваненко", new DateTime(2026, 12, 10, 18, 45, 0), "аеропорт", "вул. Корзо 5", 12.5, 25, 2);

                Console.WriteLine($"Додано {SeedCount} тестових поїздок.");


            }
        }

    }   