# Быстрый старт: Система управления салоном красоты

## 🚀 Установка и первый запуск

### Требования
- .NET 8.0 SDK или выше
- Windows 10/11
- Visual Studio 2022 (или VS Code + CLI)

### Шаги

#### 1. Открыть проект
```bash
cd Beauty
# или откройте Beauty.sln в Visual Studio
```

#### 2. Восстановить зависимости
```bash
dotnet restore
```

#### 3. Запустить приложение
```bash
dotnet run
# или F5 в Visual Studio
```

### Первая инициализация
При первом запуске приложение автоматически:
- ✅ Создаст БД SQLite
- ✅ Создаст таблицы
- ✅ Добавит 5 стартовых услуг

## 📚 Основной рабочий процесс

### Сценарий 1: Добавление нового клиента и создание записи

#### Шаг 1: Добавить клиента в программном коде
```csharp
using var context = new BeautyContext();
var clientService = new ClientService(context);

// Добавляем клиента
var client = await clientService.CreateClientAsync(
    firstName: "Анна",
    lastName: "Сидорова",
    phoneNumber: "+7-999-111-22-33",
    email: "anna@example.com");

Console.WriteLine($"Клиент добавлен с ID: {client.Id}");
```

#### Шаг 2: Создать запись
```csharp
var appointmentService = new AppointmentService(context);

// Проверяем доступность (мастер #1, 15 января в 14:00, на 60 минут)
var available = await appointmentService.CheckAvailabilityAsync(
    masterId: 1,
    appointmentTime: new DateTime(2024, 1, 15, 14, 0),
    durationMinutes: 60);

if (available)
{
    var appointment = await appointmentService.CreateAppointmentAsync(
        clientId: client.Id,
        masterId: 1,
        serviceId: 1, // Стрижка
        appointmentDateTime: new DateTime(2024, 1, 15, 14, 0));
    
    Console.WriteLine($"Запись создана! ID: {appointment.Id}");
}
```

### Сценарий 2: Завершить приём и дать баллы лояльности

```csharp
using var context = new BeautyContext();
var appointmentService = new AppointmentService(context);

// Завершаем приём - автоматически добавляет баллы
await appointmentService.CompleteAppointmentAsync(appointmentId: 1);

// Проверяем баллы
var clientService = new ClientService(context);
var client = await clientService.GetClientByIdAsync(1);
Console.WriteLine($"Баллы клиента: {client.LoyaltyPoints}");
```

### Сценарий 3: Контролировать товары

```csharp
using var context = new BeautyContext();
var inventoryService = new InventoryService(context);

// Добавить товар
var product = await inventoryService.AddInventoryAsync(
    productName: "Лак для волос Taft",
    category: "Стайлинг",
    quantity: 20,
    minimumQuantity: 5,
    pricePerUnit: 250,
    supplier: "ООО БьютиМаркет");

// Зарегистрировать использование при услуге
await inventoryService.UpdateQuantityAsync(
    inventoryId: product.Id,
    quantityChange: 1,
    type: TransactionType.Usage,
    notes: "Использовано при укладке (запись #1)");

// Проверить низкие остатки
var lowStock = await inventoryService.GetLowStockItemsAsync();
foreach (var item in lowStock)
{
    Console.WriteLine($"⚠️ {item.ProductName}: осталось {item.QuantityOnHand}");
}
```

### Сценарий 4: Рассчитать зарплату мастера

```csharp
using var context = new BeautyContext();
var payrollService = new PayrollService(context);

// Рассчитать за январь
var payroll = await payrollService.CalculatePayrollAsync(
    masterId: 1,
    startDate: new DateTime(2024, 1, 1),
    endDate: new DateTime(2024, 1, 31));

Console.WriteLine($"Зарплата за январь:");
Console.WriteLine($"  Базовая: {payroll.BaseAmount} ₽");
Console.WriteLine($"  Бонус: {payroll.Bonus} ₽");
Console.WriteLine($"  К выплате: {payroll.NetAmount} ₽");

// Отметить как выплаченную
await payrollService.MarkPayrollAsPaidAsync(payroll.Id);
```

### Сценарий 5: Просмотреть аналитику

```csharp
using var context = new BeautyContext();
var appointmentService = new AppointmentService(context);
var masterService = new MasterService(context);

// Записи на неделю
var appointments = await appointmentService.GetAppointmentsAsync(
    startDate: DateTime.Now.Date,
    endDate: DateTime.Now.AddDays(7));

Console.WriteLine($"Записей на неделю: {appointments.Count}");

// Производительность мастера
var revenue = await masterService.CalculateMasterPerformanceAsync(
    masterId: 1,
    startDate: new DateTime(2024, 1, 1),
    endDate: new DateTime(2024, 1, 31));

Console.WriteLine($"Доход мастера за январь: {revenue} ₽");
```

## 🎨 Структура проекта

```
Beauty/
├── Models/                 ← Доменные модели
│   ├── Client.cs          ← Клиент
│   ├── Master.cs          ← Мастер
│   ├── Appointment.cs     ← Запись
│   ├── Inventory.cs       ← Товары
│   └── ...
├── Data/
│   └── BeautyContext.cs   ← Entity Framework DbContext
├── Services/              ← Бизнес-логика
│   ├── AppointmentService.cs
│   ├── ClientService.cs
│   ├── InventoryService.cs
│   ├── PayrollService.cs
│   └── ...
├── Views/                 ← WPF Windows
│   ├── AppointmentsWindow.xaml
│   ├── ClientsWindow.xaml
│   ├── ReportsWindow.xaml
│   └── ...
├── Utilities/
│   └── Helpers.cs         ← Вспомогательные функции
├── App.xaml(.cs)
└── MainWindow.xaml(.cs)
```

## 🔧 Основные классы и методы

### AppointmentService
```csharp
// Проверка доступности
bool available = await appointmentService.CheckAvailabilityAsync(
    masterId, appointmentTime, durationMinutes);

// Создание записи
var apt = await appointmentService.CreateAppointmentAsync(
    clientId, masterId, serviceId, dateTime);

// Отмена
await appointmentService.CancelAppointmentAsync(appointmentId);

// Завершение (выдаёт баллы)
await appointmentService.CompleteAppointmentAsync(appointmentId);
```

### ClientService
```csharp
// Добавить клиента
var client = await clientService.CreateClientAsync(
    firstName, lastName, phoneNumber, email);

// Получить историю визитов
var visits = await clientService.GetClientVisitHistoryAsync(clientId);

// Добавить предпочтение
await clientService.AddPreferenceAsync(
    clientId, preferenceKey, preferenceValue);
```

### InventoryService
```csharp
// Добавить товар
var inventory = await inventoryService.AddInventoryAsync(
    productName, category, quantity, minimumQuantity, pricePerUnit, supplier);

// Обновить количество
await inventoryService.UpdateQuantityAsync(
    inventoryId, quantityChange, type, notes);

// Получить товары с низкими остатками
var lowStock = await inventoryService.GetLowStockItemsAsync();

// История операций
var history = await inventoryService.GetTransactionHistoryAsync(
    inventoryId, days: 30);
```

### PayrollService
```csharp
// Рассчитать зарплату
var payroll = await payrollService.CalculatePayrollAsync(
    masterId, startDate, endDate);

// Отметить как выплаченную
await payrollService.MarkPayrollAsPaidAsync(payrollId);

// История зарплат
var history = await payrollService.GetMasterPayrollHistoryAsync(masterId);
```

## 📝 Примеры использования вспомогательных функций

```csharp
using Beauty.Utilities;

// Форматирование
string price = CurrencyHelper.FormatPrice(1500.50m);  // "1 500,50 ₽"
string time = DateTimeHelper.FormatTime(new TimeSpan(14, 30, 0));  // "14:30"

// Генерация слотов времени
var slots = AppointmentHelper.GenerateAvailableTimeSlots(
    new TimeSpan(9, 0, 0),
    new TimeSpan(18, 0, 0),
    slotDurationMinutes: 30);

// Финансовые расчёты
decimal commission = FinancialHelper.CalculateCommission(10000, 50);  // 5000
decimal bonus = FinancialHelper.CalculateBonus(completedAppointments: 55);  // 5000

// Валидация
bool valid = ValidationHelper.IsValidPhoneNumber("+7-999-123-45-67");
bool valid = ValidationHelper.IsValidEmail("user@example.com");
```

## 🗄️ База данных

### Расположение
```
%APPDATA%\BeautySalon\beauty.db
```

На Windows это обычно:
```
C:\Users\YourUsername\AppData\Roaming\BeautySalon\beauty.db
```

### Стартовые данные
При инициализации БД добавляются услуги:
- Стрижка - 500 ₽ (30 мин)
- Окрашивание - 1500 ₽ (90 мин)
- Маникюр - 600 ₽ (60 мин)
- Педикюр - 800 ₽ (60 мин)
- Укладка волос - 400 ₽ (45 мин)

## 🧪 Тестирование в коде

Вы можете быстро протестировать функциональность прямо в Program.cs или создав консольное приложение:

```csharp
using Beauty.Data;
using Beauty.Services;

// Инициализация
await DatabaseInitializer.InitializeAsync();

using var context = new BeautyContext();

// Тестирование
var clientService = new ClientService(context);
var clients = await clientService.GetAllClientsAsync();
Console.WriteLine($"Всего клиентов: {clients.Count}");
```

## 📖 Документация

- **README.md** - Основная документация проекта
- **ARCHITECTURE.md** - Архитектура системы
- **USAGE_EXAMPLES.md** - Примеры использования API

## 🐛 Решение проблем

### БД не инициализируется
**Проблема:** При первом запуске не создаётся БД
**Решение:** Убедитесь, что папка `%APPDATA%\BeautySalon` создана и имеет права на запись

### Ошибка "InitializeComponent not found"
**Проблема:** XAML файлы не компилируются
**Решение:** Пересоберите проект (Ctrl+Shift+B)

### Конфликты версий Entity Framework
**Проблема:** Ошибки при работе с БД
**Решение:** Обновите пакеты:
```bash
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
```

## ✅ Контрольный список для первого запуска

- [ ] .NET 8.0 SDK установлен
- [ ] Проект открыт в VS или VS Code
- [ ] `dotnet restore` выполнен
- [ ] Приложение запущено (dotnet run или F5)
- [ ] БД создана в `%APPDATA%\BeautySalon\beauty.db`
- [ ] MainWindow отображается с вкладками
- [ ] Нет ошибок компиляции

## 🎯 Следующие шаги

1. **Добавить реальные мастеров** через код или UI
2. **Добавить клиентов** используя ClientService
3. **Создать записи** через AppointmentService
4. **Настроить расписание** для мастеров
5. **Отслеживать товары** через InventoryService
6. **Рассчитать зарплату** через PayrollService

## 📞 Поддержка

Для вопросов и проблем:
1. Проверьте ARCHITECTURE.md и USAGE_EXAMPLES.md
2. Убедитесь, что используется .NET 8.0
3. Пересоберите проект (Clean + Build)
4. Удалите папку `bin` и `obj` и пересоберите

---

**Готово начинать! Удачи в разработке системы управления салоном красоты! 🚀**
