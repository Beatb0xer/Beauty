# Система управления салоном красоты

## Описание проекта

Полнофункциональное WPF приложение для управления деятельностью салона красоты с использованием SQLite базы данных. Система включает автоматизацию записей, управление клиентской базой, контроль товаров, финансовый учет и аналитику.

## Основные функции

### 1. 📅 Автоматизация записей и управления расписанием
- Электронный журнал приёма клиентов
- Просмотр расписания мастеров в реальном времени
- Исключение двойного бронирования
- Отмена и перенос приёмов
- Отслеживание статуса (запланирована, завершена, отменена, клиент не пришёл)

**Используемые классы:**
- `AppointmentService` - управление записями
- `MasterService` - управление расписанием мастеров

### 2. 👥 CRM-система управления клиентами
- Ведение клиентской базы (личные данные, контакты)
- История визитов и услуг
- Предпочтения клиентов
- Программа лояльности (накопление баллов)
- Фильтрация и поиск клиентов

**Используемые классы:**
- `Client` - модель клиента
- `ClientService` - управление клиентами
- `ClientPreference` - предпочтения клиентов

### 3. 💬 Автоматизация коммуникаций (готово к расширению)
Архитектура поддерживает добавление:
- Чат-ботов для первичной консультации
- Автоматических напоминаний через SMS
- Уведомлений через мессенджеры

### 4. 📦 Учет товаров и материалов
- Инвентаризация косметики и расходников
- Отслеживание остатков
- Управление поставщиками
- Контроль низких остатков
- История перемещений товаров

**Используемые классы:**
- `Inventory` - товары
- `InventoryTransaction` - история операций
- `InventoryService` - управление товарами

### 5. 💰 Финансовый учет и аналитика
- Автоматический расчёт заработной платы мастеров
- Отслеживание прибыльности услуг
- Анализ производительности
- История платежей

**Используемые классы:**
- `MasterPayroll` - зарплата мастеров
- `PayrollService` - расчеты

### 6. 📊 Сбор и анализ данных (BI-системы)
- Отчеты по производительности мастеров
- Популярные услуги
- Доход за период
- Анализ сезонности спроса
- Готовность к интеграции с BI-инструментами

## Архитектура проекта

```
Beauty/
├── Models/                          # Доменные модели
│   ├── Client.cs                   # Клиент
│   ├── Master.cs                   # Мастер
│   ├── Service.cs                  # Услуга
│   ├── Appointment.cs              # Запись/приём
│   ├── MasterSchedule.cs           # Расписание мастера
│   ├── ClientPreference.cs         # Предпочтения клиента
│   ├── Inventory.cs                # Товары
│   ├── InventoryTransaction.cs     # История товаров
│   └── MasterPayroll.cs            # Зарплата мастера
│
├── Data/
│   └── BeautyContext.cs            # Entity Framework DbContext
│
├── Services/                        # Бизнес-логика
│   ├── DatabaseInitializer.cs      # Инициализация БД
│   ├── AppointmentService.cs       # Управление записями
│   ├── ClientService.cs            # Управление клиентами
│   ├── MasterService.cs            # Управление мастерами
│   ├── InventoryService.cs         # Управление товарами
│   └── PayrollService.cs           # Расчеты зарплаты
│
├── MainWindow.xaml                  # Главное окно приложения
├── MainWindow.xaml.cs              # Логика главного окна
├── App.xaml                         # Конфигурация приложения
└── App.xaml.cs                      # Инициализация приложения
```

## Технологический стек

- **Framework:** .NET 8.0 (Windows)
- **UI Framework:** Windows Presentation Foundation (WPF)
- **ORM:** Entity Framework Core 8.0
- **Database:** SQLite
- **Language:** C# 12.0

## Установка и запуск

### Требования
- .NET 8.0 SDK или выше
- Windows 10/11

### Инструкции

1. **Клонирование/открытие проекта**
```bash
# Если используется git
git clone <repository-url>
cd Beauty
```

2. **Восстановление зависимостей**
```bash
dotnet restore
```

3. **Запуск миграций базы данных**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

4. **Запуск приложения**
```bash
dotnet run
```

или откройте проект в Visual Studio и нажмите F5.

## База данных

### Местоположение
SQLite база данных хранится по адресу:
```
%APPDATA%\BeautySalon\beauty.db
```

### Таблицы и связи

```
Clients (Клиенты)
├── 1:N → Appointments (Записи)
└── 1:N → ClientPreferences (Предпочтения)

Masters (Мастера)
├── 1:N → Appointments (Записи)
├── 1:N → MasterSchedules (Расписание)
└── 1:N → MasterPayrolls (Зарплата)

Services (Услуги)
└── 1:N → Appointments

Appointments (Записи)
├── N:1 → Clients
├── N:1 → Masters
└── N:1 → Services

Inventory (Товары)
└── 1:N → InventoryTransactions
```

## Ключевые функции каждого модуля

### AppointmentService
```csharp
// Проверка доступности мастера
await appointmentService.CheckAvailabilityAsync(masterId, dateTime, duration);

// Создание записи
await appointmentService.CreateAppointmentAsync(clientId, masterId, serviceId, dateTime);

// Завершение приёма (добавляет баллы лояльности)
await appointmentService.CompleteAppointmentAsync(appointmentId);
```

### ClientService
```csharp
// Добавление клиента
await clientService.CreateClientAsync(firstName, lastName, phone, email);

// История визитов
await clientService.GetClientVisitHistoryAsync(clientId);

// Предпочтения клиента
await clientService.AddPreferenceAsync(clientId, key, value);
```

### InventoryService
```csharp
// Товары с низкими остатками
await inventoryService.GetLowStockItemsAsync();

// Обновление количества
await inventoryService.UpdateQuantityAsync(inventoryId, quantity, TransactionType.Usage);

// История операций
await inventoryService.GetTransactionHistoryAsync(inventoryId);
```

### PayrollService
```csharp
// Расчёт зарплаты за период
await payrollService.CalculatePayrollAsync(masterId, startDate, endDate);

// Отметить как оплачено
await payrollService.MarkPayrollAsPaidAsync(payrollId);
```

### MasterService
```csharp
// Расписание мастера
await masterService.SetMasterScheduleAsync(masterId, scheduleList);

// Производительность
await masterService.CalculateMasterPerformanceAsync(masterId, startDate, endDate);
```

## Примеры использования

### Создание новой записи
```csharp
using var context = new BeautyContext();
var appointmentService = new AppointmentService(context);

// Проверяем доступность мастера
bool available = await appointmentService.CheckAvailabilityAsync(
    masterId: 1,
    appointmentTime: DateTime.Now.AddDays(1).At(14, 0),
    durationMinutes: 60);

if (available)
{
    var appointment = await appointmentService.CreateAppointmentAsync(
        clientId: 1,
        masterId: 1,
        serviceId: 1,
        appointmentDateTime: DateTime.Now.AddDays(1).At(14, 0));
}
```

### Управление товарами
```csharp
using var context = new BeautyContext();
var inventoryService = new InventoryService(context);

// Добавить товар
var inventory = await inventoryService.AddInventoryAsync(
    productName: "Краска для волос",
    category: "Краски",
    quantity: 50,
    minimumQuantity: 10,
    pricePerUnit: 800,
    supplier: "ООО Красота");

// Регистрация использования
await inventoryService.UpdateQuantityAsync(
    inventoryId: inventory.Id,
    quantityChange: 2,
    type: TransactionType.Usage,
    notes: "Использовано при окрашивании");
```

### Расчёт зарплаты
```csharp
using var context = new BeautyContext();
var payrollService = new PayrollService(context);

var startDate = new DateTime(2024, 1, 1);
var endDate = new DateTime(2024, 1, 31);

var payroll = await payrollService.CalculatePayrollAsync(masterId: 1, startDate, endDate);
// Базовая сумма = 50% от дохода
// Бонус = 5000 если более 50 приёмов
```

## Расширение функциональности

### Добавление новой функции

1. **Создать модель** (если нужна):
```csharp
// Models/NewFeature.cs
public class NewFeature
{
    public int Id { get; set; }
    // ...properties
}
```

2. **Добавить DbSet в контекст**:
```csharp
// Data/BeautyContext.cs
public DbSet<NewFeature> NewFeatures { get; set; }
```

3. **Создать сервис**:
```csharp
// Services/NewFeatureService.cs
public class NewFeatureService
{
    private readonly BeautyContext _context;
    // ...implementation
}
```

4. **Создать миграцию**:
```bash
dotnet ef migrations add AddNewFeature
dotnet ef database update
```

## Интеграция с внешними системами

Архитектура поддерживает интеграцию с:

- **SMS-сервисы:** Twillio, Yandex.SMS для напоминаний
- **Мессенджеры:** Telegram, WhatsApp API для уведомлений
- **BI-инструменты:** Power BI, Tableau для аналитики
- **Email:** для рассылок и отчётов
- **Платёжные системы:** для онлайн-платежей за услуги

## Лицензия

Проект разработан в образовательных целях.

## Поддержка

Для вопросов и багов создавайте issues в репозитории.
