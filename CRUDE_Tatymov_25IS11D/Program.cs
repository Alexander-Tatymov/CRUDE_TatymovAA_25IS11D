using System;
using System.Collections.Generic;

namespace StudyMaterialsExchange
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("ПЛАТФОРМА ОБМЕНА УЧЕБНЫМИ МАТЕРИАЛАМИ");
            

            using (var repository = new StudyMaterialRepository())
            {
                // Проверка подключения к БД
                try
                {
                    // Автоматически создаем базу данных, если её нет
                    using (var context = new AppDbContext())
                    {
                        context.Database.EnsureCreated();
                    }
                    Console.WriteLine("✓ Подключение к базе данных успешно установлено\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"✗ Ошибка подключения к БД: {ex.Message}");
                    Console.WriteLine("Проверьте строку подключения в файле AppDbContext.cs");
                    Console.WriteLine("Нажмите любую клавишу для выхода...");
                    Console.ReadKey();
                    return;
                }

                bool exit = false;

                while (!exit)
                {
                    DisplayMenu();
                    Console.Write("\nВыберите действие (1-6): ");

                    string choice = Console.ReadLine();

                    try
                    {
                        switch (choice)
                        {
                            case "1":
                                ViewAllMaterials(repository);
                                break;
                            case "2":
                                ViewMaterialById(repository);
                                break;
                            case "3":
                                CreateNewMaterial(repository);
                                break;
                            case "4":
                                UpdateMaterial(repository);
                                break;
                            case "5":
                                DeleteMaterial(repository);
                                break;
                            case "6":
                                ShowStatistics(repository);
                                break;
                            case "0":
                                exit = true;
                                Console.WriteLine("\nДо свидания!");
                                break;
                            default:
                                Console.WriteLine("\n⚠ Неверный выбор. Попробуйте снова.");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"\n⚠ Произошла ошибка: {ex.Message}");
                        Console.WriteLine("Пожалуйста, попробуйте еще раз.\n");
                    }

                    if (!exit)
                    {
                        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                    }
                }
            }
        }

        static void DisplayMenu()
        {
            Console.Clear();
            
            Console.WriteLine("ГЛАВНОЕ МЕНЮ");
            
            Console.WriteLine("1. Просмотреть все материалы");
            Console.WriteLine("2. Найти материал по ID");
            Console.WriteLine("3. Создать новый материал");
            Console.WriteLine("4. Обновить существующий материал");
            Console.WriteLine("5. Удалить материал");
            Console.WriteLine("6. Статистика платформы");
            Console.WriteLine("0. Выход");
            
        }

        static void ViewAllMaterials(StudyMaterialRepository repository)
        {
            Console.Clear();
            
            Console.WriteLine("ВСЕ УЧЕБНЫЕ МАТЕРИАЛЫ");
            

            var materials = repository.GetAll();

            if (materials.Count == 0)
            {
                Console.WriteLine("📭 Материалы не найдены.");
                return;
            }

            Console.WriteLine($"Найдено материалов: {materials.Count}\n");

            foreach (var material in materials)
            {
                Console.WriteLine($"ID: {material.Id}");
                Console.WriteLine($"Название: {material.Title}");
                Console.WriteLine($"Предмет: {material.Subject}");
                Console.WriteLine($"Автор: {material.Author}");
                Console.WriteLine($"Дата создания: {material.CreatedDate:dd.MM.yyyy}");
                Console.WriteLine($"Загрузок: {material.DownloadsCount}");
                Console.WriteLine($"Тип файла: {material.FileType ?? "Текст"}");
                
            }
        }

        static void ViewMaterialById(StudyMaterialRepository repository)
        {
            Console.Clear();
            
            Console.WriteLine("ПОИСК МАТЕРИАЛА ПО ID");
            

            try
            {
                Console.Write("Введите ID материала: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("\n⚠ Ошибка: ID должен быть числом!");
                    return;
                }

                var material = repository.GetById(id);

                if (material == null)
                {
                    Console.WriteLine($"\n📭 Материал с ID {id} не найден.");
                    return;
                }

               
                Console.WriteLine($"МАТЕРИАЛ #{material.Id}");
               
                Console.WriteLine($"Название: {material.Title}");
                Console.WriteLine($"Предмет: {material.Subject}");
                Console.WriteLine($"Автор: {material.Author}");
                Console.WriteLine($"Дата создания: {material.CreatedDate:dd.MM.yyyy HH:mm}");
                Console.WriteLine($"Дата обновления: {(material.UpdatedDate?.ToString("dd.MM.yyyy HH:mm") ?? "не обновлялся")}");
                Console.WriteLine($"Загрузок: {material.DownloadsCount}");
                Console.WriteLine($"Тип файла: {material.FileType ?? "Текст"}");
               
                Console.WriteLine("СОДЕРЖАНИЕ:");
               
                Console.WriteLine(material.Content.Length > 500 ?
                    material.Content.Substring(0, 500) + "..." :
                    material.Content);
               
            }
            catch (FormatException)
            {
                Console.WriteLine("\n⚠ Ошибка: Неверный формат ID!");
            }
        }

        static void CreateNewMaterial(StudyMaterialRepository repository)
        {
            Console.Clear();
            Console.WriteLine("СОЗДАНИЕ НОВОГО МАТЕРИАЛА");

            try
            {
                var material = new StudyMaterial();

                Console.Write("Название материала: ");
                material.Title = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(material.Title))
                {
                    Console.WriteLine("\n⚠ Ошибка: Название не может быть пустым!");
                    return;
                }

                Console.Write("Предмет: ");
                material.Subject = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(material.Subject))
                {
                    Console.WriteLine("\n⚠ Ошибка: Предмет не может быть пустым!");
                    return;
                }

                Console.Write("Автор: ");
                material.Author = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(material.Author))
                {
                    Console.WriteLine("\n⚠ Ошибка: Автор не может быть пустым!");
                    return;
                }

                Console.WriteLine("Содержание (введите текст, завершите пустой строкой):");
                Console.WriteLine("(Для завершения ввода введите пустую строку)");

                var contentLines = new List<string>();
                string line;
                int lineCount = 0;

                while (true)
                {
                    Console.Write($"{lineCount + 1}: ");
                    line = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(line) && lineCount > 0)
                        break;

                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        contentLines.Add(line);
                        lineCount++;
                    }

                    if (lineCount >= 50) // Ограничение на 50 строк
                    {
                        Console.WriteLine("Достигнут лимит в 50 строк.");
                        break;
                    }
                }

                material.Content = string.Join("\n", contentLines);

                if (string.IsNullOrWhiteSpace(material.Content))
                {
                    Console.WriteLine("\n⚠ Ошибка: Содержание не может быть пустым!");
                    return;
                }

                Console.Write("Тип файла (PDF, DOCX, TXT или оставьте пустым): ");
                material.FileType = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(material.FileType))
                    material.FileType = null;

                var createdMaterial = repository.Create(material);

                Console.WriteLine($"\n✅ Материал успешно создан! ID: {createdMaterial.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n⚠ Ошибка при создании материала: {ex.Message}");
            }
        }

        static void UpdateMaterial(StudyMaterialRepository repository)
        {
            Console.Clear();
            Console.WriteLine("ОБНОВЛЕНИЕ МАТЕРИАЛА");

            try
            {
                Console.Write("Введите ID материала для обновления: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("\n⚠ Ошибка: ID должен быть числом!");
                    return;
                }

                var existingMaterial = repository.GetById(id);

                if (existingMaterial == null)
                {
                    Console.WriteLine($"\n📭 Материал с ID {id} не найден.");
                    return;
                }

                Console.WriteLine("\nТекущая информация:");
                Console.WriteLine($"1. Название: {existingMaterial.Title}");
                Console.WriteLine($"2. Предмет: {existingMaterial.Subject}");
                Console.WriteLine($"3. Автор: {existingMaterial.Author}");
                Console.WriteLine($"4. Содержание: {existingMaterial.Content.Substring(0, Math.Min(50, existingMaterial.Content.Length))}...");
                Console.WriteLine($"5. Тип файла: {existingMaterial.FileType ?? "Не указан"}");

                Console.WriteLine("\nВведите новые данные (оставьте пустым, чтобы не менять):");

                var updatedMaterial = new StudyMaterial { Id = id };

                Console.Write("Новое название: ");
                var newTitle = Console.ReadLine();
                updatedMaterial.Title = string.IsNullOrWhiteSpace(newTitle) ? existingMaterial.Title : newTitle;

                Console.Write("Новый предмет: ");
                var newSubject = Console.ReadLine();
                updatedMaterial.Subject = string.IsNullOrWhiteSpace(newSubject) ? existingMaterial.Subject : newSubject;

                Console.Write("Новый автор: ");
                var newAuthor = Console.ReadLine();
                updatedMaterial.Author = string.IsNullOrWhiteSpace(newAuthor) ? existingMaterial.Author : newAuthor;

                Console.WriteLine("Новое содержание (введите текст, завершите пустой строкой):");
                Console.WriteLine("(Оставьте пустым, чтобы не менять)");
                Console.Write("Введите первую строку или нажмите Enter: ");

                var firstLine = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(firstLine))
                {
                    var contentLines = new List<string> { firstLine };
                    string line;
                    int lineCount = 1;

                    while (true)
                    {
                        Console.Write($"{lineCount + 1}: ");
                        line = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(line))
                            break;

                        contentLines.Add(line);
                        lineCount++;

                        if (lineCount >= 50)
                        {
                            Console.WriteLine("Достигнут лимит в 50 строк.");
                            break;
                        }
                    }

                    updatedMaterial.Content = string.Join("\n", contentLines);
                }
                else
                {
                    updatedMaterial.Content = existingMaterial.Content;
                }

                Console.Write("Новый тип файла (оставьте пустым, чтобы не менять): ");
                var newFileType = Console.ReadLine();
                updatedMaterial.FileType = string.IsNullOrWhiteSpace(newFileType) ? existingMaterial.FileType : newFileType;

                var result = repository.Update(updatedMaterial);

                if (result != null)
                {
                    Console.WriteLine($"\n✅ Материал ID {id} успешно обновлен!");
                }
                else
                {
                    Console.WriteLine($"\n⚠ Не удалось обновить материал ID {id}.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("\n⚠ Ошибка: Неверный формат ID!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n⚠ Ошибка при обновлении: {ex.Message}");
            }
        }

        static void DeleteMaterial(StudyMaterialRepository repository)
        {
            Console.Clear();
            
            Console.WriteLine("УДАЛЕНИЕ МАТЕРИАЛА);
            

            try
            {
                Console.Write("Введите ID материала для удаления: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("\n⚠ Ошибка: ID должен быть числом!");
                    return;
                }

                // Показываем информацию о материале перед удалением
                var material = repository.GetById(id);

                if (material == null)
                {
                    Console.WriteLine($"\n📭 Материал с ID {id} не найден.");
                    return;
                }

                Console.WriteLine($"\nВы собираетесь удалить следующий материал:");
                Console.WriteLine($"Название: {material.Title}");
                Console.WriteLine($"Предмет: {material.Subject}");
                Console.WriteLine($"Автор: {material.Author}");
                Console.WriteLine($"Дата создания: {material.CreatedDate:dd.MM.yyyy}");
                Console.WriteLine($"\nВы уверены? (да/нет): ");

                var confirmation = Console.ReadLine()?.ToLower();

                if (confirmation == "да" || confirmation == "yes" || confirmation == "y")
                {
                    bool success = repository.Delete(id);

                    if (success)
                    {
                        Console.WriteLine($"\n✅ Материал ID {id} успешно удален!");
                    }
                    else
                    {
                        Console.WriteLine($"\n⚠ Не удалось удалить материал ID {id}.");
                    }
                }
                else
                {
                    Console.WriteLine("\n❌ Удаление отменено.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("\n⚠ Ошибка: Неверный формат ID!");
            }
        }

        static void ShowStatistics(StudyMaterialRepository repository)
        {
            Console.Clear();
            Console.WriteLine("СТАТИСТИКА ПЛАТФОРМЫ");

            try
            {
                var (totalMaterials, totalDownloads) = repository.GetStatistics();

                Console.WriteLine($"📚 Всего материалов: {totalMaterials}");
                Console.WriteLine($"⬇️  Всего загрузок: {totalDownloads}");

                if (totalMaterials > 0)
                {
                    Console.WriteLine($"📊 Среднее количество загрузок на материал: {totalDownloads / totalMaterials}");
                }

                // Получаем все материалы для дополнительной статистики
                var materials = repository.GetAll();

                if (materials.Count > 0)
                {
                    Console.WriteLine("\n📈 ТОП-5 самых популярных материалов:");

                    var topMaterials = new List<StudyMaterial>(materials);
                    topMaterials.Sort((a, b) => b.DownloadsCount.CompareTo(a.DownloadsCount));

                    for (int i = 0; i < Math.Min(5, topMaterials.Count); i++)
                    {
                        var material = topMaterials[i];
                        Console.WriteLine($"{i + 1}. {material.Title} - {material.DownloadsCount} загрузок");
                    }

                    // Статистика по предметам
                    Console.WriteLine("\n🏷️  Распределение по предметам:");
                    var subjects = new Dictionary<string, int>();

                    foreach (var material in materials)
                    {
                        if (subjects.ContainsKey(material.Subject))
                            subjects[material.Subject]++;
                        else
                            subjects[material.Subject] = 1;
                    }

                    foreach (var subject in subjects)
                    {
                        Console.WriteLine($"   {subject.Key}: {subject.Value} материалов");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n⚠ Ошибка при получении статистики: {ex.Message}");
            }
        }
    }
}