using LogHub.Core; // <--- ДЛЯ AppConfig
using LogHub.Importers;
using LogHub.Parsers;
using LogHub.Sinks;
using LogHub.Sources;
using Microsoft.Extensions.DependencyInjection; // <--- ДЛЯ BuildServiceProvider
using System;
using System.IO;
using System.Linq;

// 1. Создаем тестовую директорию и файлы для проверки Итератора
string testDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "test_logs");
Directory.CreateDirectory(testDir);
File.WriteAllText(Path.Combine(testDir, "app.log"), 
    "2026-11-27T10:00:00.123Z stdout F Запуск приложения\n" +
    "2026-11-27T10:00:01.456Z stderr E Ошибка БД");
File.WriteAllText(Path.Combine(testDir, "worker.log"), 
    "2026-11-27T10:01:00.000Z stdout F Воркер работает");

// 2. Инициализация Синглтона конфигурации
var config = AppConfig.GetInstance("output.txt", "INFO");

// 3. Настройка DI-контейнера
var services = new ServiceCollection();

services.AddTransient<ILogParser, DockerLogParser>();
services.AddSingleton<ILogSink, FileSink>(provider => new FileSink(config.OutputFilePath));
services.AddSingleton<ILogSink, InMemorySink>();

// Регистрируем Импортер
services.AddTransient<DockerLogImporter>();

var serviceProvider = services.BuildServiceProvider();

// 4. Получаем импортер и источник
var importer = serviceProvider.GetRequiredService<DockerLogImporter>();
var source = new DirectoryLogSource(testDir); // Читаем всю папку

// 5. Запуск
Console.WriteLine("--- Запуск LogHub (LR6: Import & Iterator) ---");
int processed = importer.Import(source);
Console.WriteLine($"Обработано логов: {processed}");

// Проверка
var memorySink = serviceProvider.GetServices<ILogSink>().OfType<InMemorySink>().First();
Console.WriteLine($"Логов в памяти: {memorySink.Entries.Count}");

// Уборка (удаляем тестовую папку)
Directory.Delete(testDir, true);