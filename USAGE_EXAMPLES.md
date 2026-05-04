# Примеры использования системы управления салоном красоты

## 1. Создание новой записи

```csharp
using var context = new BeautyContext();
var appointmentService = new AppointmentService(context);

// Проверяем доступность мастера на нужное время
bool available = await appointmentService.CheckAvailabilityAsync(
    masterId: 1,
    appointmentTime: new DateTime(2024, 1, 15, 14, 0), // 14:00 15 января
    durationMinutes: 60);

if (available)
{
    // Создаём запись
    var appointment = await appointmentService.CreateAppointmentAsync(
        clientId: 1,
        masterId: 1,
        serviceId: 2, // Окрашивание
        appointmentDateTime: new DateTime(2024, 1, 15, 14, 0));
    
    Console.WriteLine($"Запись создана: {appointment.Id}");
}
```

## 2. Управление клиентами

### Добавление клиента
```csharp
using var context = new BeautyContext();
var clientService = new ClientService(context);

var newClient = await clientService.CreateClientAsync(
    firstName: "Мария",
    lastName: "Петрова",
    phoneNumber: "+7-999-123-45-67",
    email: "maria@example.com");

Console.WriteLine($"Клиент добавлен: {newClient.Id}");
```

### Получение истории визитов
```csharp
var client = await clientService.GetClientByIdAsync(1);
var visitHistory = await clientService.GetClientVisitHistoryAsync(1);

foreach (var visit in visitHistory)
{
    Console.WriteLine($"{visit.AppointmentDateTime:dd.MM.yyyy HH:mm} - {visit.Service?.Name} ({visit.TotalPrice} ₽)");
}
```

### Добавление предпочтений клиента
```csharp
// Сохранить предпочтения (например, предпочитаемый мастер)
await clientService.AddPreferenceAsync(clientId: 1, "preferred_master_id", "3");
await clientService.AddPreferenceAsync(clientId: 1, "hair_type", "волнистые");
```

## 3. Управление расписанием мастеров

```csharp
using var context = new BeautyContext();
var masterService = new MasterService(context);

// Установить расписание мастера на неделю
var schedule = new List<(DayOfWeek, TimeSpan, TimeSpan)>
{
    (DayOfWeek.Monday, new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0)),
    (DayOfWeek.Tuesday, new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0)),
    (DayOfWeek.Wednesday, new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0)),
    (DayOfWeek.Thursday, new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0)),
    (DayOfWeek.Friday, new TimeSpan(9, 0, 0), new TimeSpan(20, 0, 0)),
    (DayOfWeek.Saturday, new TimeSpan(10, 0, 0), new TimeSpan(17, 0, 0)),
    // Воскресенье - выходной (не добавляем)
};

await masterService.SetMasterScheduleAsync(masterId: 1, schedule);
```

## 4. Управление товарами и материалами

### Добавление товара
```csharp
using var context = new BeautyContext();
var inventoryService = new InventoryService(context);

var inventory = await inventoryService.AddInventoryAsync(
    productName: "Краска для волос L'Oreal",
    category: "Краски",
    quantity: 50,
    minimumQuantity: 10,
    pricePerUnit: 850m,
    supplier: "ООО Красота-Опт");
```

### Регистрация использования товара
```csharp
// Регистрируем использование при выполнении услуги
await inventoryService.UpdateQuantityAsync(
    inventoryId: 1,
    quantityChange: 2,
    type: TransactionType.Usage,
    notes: "Использовано при окрашивании волос (запись #42)");
```

### Переполнение товара (закупка)
```csharp
await inventoryService.UpdateQuantityAsync(
    inventoryId: 1,
    quantityChange: 30,
    type: TransactionType.Restock,
    notes: "Поступление от ООО Красота-Опт");
```

### Получение товаров с низкими остатками
```csharp
var lowStockItems = await inventoryService.GetLowStockItemsAsync();

foreach (var item in lowStockItems)
{
    Console.WriteLine($"⚠️ {item.ProductName}: {item.QuantityOnHand} шт. (минимум {item.MinimumQuantity})");
}
```

### История операций с товаром
```csharp
var history = await inventoryService.GetTransactionHistoryAsync(inventoryId: 1, days: 30);

foreach (var transaction in history)
{
    Console.WriteLine($"{transaction.TransactionDate:dd.MM.yyyy} - {transaction.Type}: {transaction.Quantity} шт.");
}
```

## 5. Финансовый учет и зарплаты

### Расчёт зарплаты мастера за месяц
```csharp
using var context = new BeautyContext();
var payrollService = new PayrollService(context);

var startDate = new DateTime(2024, 1, 1);
var endDate = new DateTime(2024, 1, 31);

var payroll = await payrollService.CalculatePayrollAsync(
    masterId: 1,
    startDate,
    endDate);

Console.WriteLine($"Базовая сумма (50% от доходов): {payroll.BaseAmount} ₽");
Console.WriteLine($"Бонус: {payroll.Bonus} ₽");
Console.WriteLine($"Вычеты: {payroll.Deductions} ₽");
Console.WriteLine($"К выплате: {payroll.NetAmount} ₽");
```

### Отметить зарплату как выплаченную
```csharp
await payrollService.MarkPayrollAsPaidAsync(payrollId: 1);
```

### История зарплат мастера
```csharp
var payrollHistory = await payrollService.GetMasterPayrollHistoryAsync(masterId: 1);

foreach (var record in payrollHistory)
{
    Console.WriteLine($"{record.PaymentPeriodStart:MM.yyyy} - {record.NetAmount} ₽ " +
                      $"({(record.IsPaid ? "Выплачено" : "Не выплачено")})");
}
```

## 6. Аналитика и производительность

### Производительность мастера
```csharp
using var context = new BeautyContext();
var masterService = new MasterService(context);

var startDate = new DateTime(2024, 1, 1);
var endDate = new DateTime(2024, 1, 31);

var revenue = await masterService.CalculateMasterPerformanceAsync(
    masterId: 1,
    startDate,
    endDate);

Console.WriteLine($"Доход мастера за январь: {revenue} ₽");
```

## 7. Получение списков данных

### Все мастера
```csharp
using var context = new BeautyContext();
var masterService = new MasterService(context);

var masters = await masterService.GetAllMastersAsync();

foreach (var master in masters)
{
    Console.WriteLine($"{master.FirstName} {master.LastName} - {master.Specialization}");
}
```

### Все клиенты
```csharp
using var context = new BeautyContext();
var clientService = new ClientService(context);

var clients = await clientService.GetAllClientsAsync();

foreach (var client in clients)
{
    Console.WriteLine($"{client.FirstName} {client.LastName} - {client.PhoneNumber} (баллы: {client.LoyaltyPoints})");
}
```

### Записи на период
```csharp
using var context = new BeautyContext();
var appointmentService = new AppointmentService(context);

var startDate = new DateTime(2024, 1, 1);
var endDate = new DateTime(2024, 1, 31);

var appointments = await appointmentService.GetAppointmentsAsync(startDate, endDate);

foreach (var apt in appointments)
{
    Console.WriteLine($"{apt.AppointmentDateTime:dd.MM.yyyy HH:mm} - {apt.Client?.LastName} у {apt.Master?.LastName}");
}
```

## 8. Завершение приёма и выдача баллов лояльности

```csharp
using var context = new BeautyContext();
var appointmentService = new AppointmentService(context);

// Завершить приём - автоматически добавляет баллы лояльности (1 балл на 100 рублей)
await appointmentService.CompleteAppointmentAsync(appointmentId: 1);

// Затем проверить баллы клиента
var clientService = new ClientService(context);
var client = await clientService.GetClientByIdAsync(1);
Console.WriteLine($"Баллы лояльности: {client.LoyaltyPoints}");
```

## 9. Отмена записи

```csharp
using var context = new BeautyContext();
var appointmentService = new AppointmentService(context);

bool cancelled = await appointmentService.CancelAppointmentAsync(appointmentId: 1);

if (cancelled)
{
    Console.WriteLine("Запись отменена");
}
```

## 10. Используемые вспомогательные функции

```csharp
using Beauty.Utilities;

// Форматирование цены
string price = CurrencyHelper.FormatPrice(1500.50m); // "1 500,50 ₽"

// Название дня недели
string dayName = DateTimeHelper.GetDayName(DayOfWeek.Monday); // "Понедельник"

// Форматирование времени
string time = DateTimeHelper.FormatTime(new TimeSpan(14, 30, 0)); // "14:30"

// Проверка рабочего дня
bool isWorking = DateTimeHelper.IsWorkingDay(DayOfWeek.Saturday); // true

// Генерация доступных временных слотов
var slots = AppointmentHelper.GenerateAvailableTimeSlots(
    startTime: new TimeSpan(9, 0, 0),
    endTime: new TimeSpan(18, 0, 0),
    slotDurationMinutes: 30);
// Результат: [09:00, 09:30, 10:00, 10:30, ..., 17:30]

// Финансовые расчёты
decimal commission = FinancialHelper.CalculateCommission(revenue: 10000, commissionPercent: 50); // 5000
decimal bonus = FinancialHelper.CalculateBonus(completedAppointments: 55); // 5000 (если >= 50)

// Управление товарами
bool lowStock = InventoryHelper.IsLowStock(currentQuantity: 8, minimumQuantity: 10); // true
decimal value = InventoryHelper.CalculateInventoryValue(quantity: 50, pricePerUnit: 1000); // 50000

// Валидация
bool validPhone = ValidationHelper.IsValidPhoneNumber("+7-999-123-45-67"); // true
bool validEmail = ValidationHelper.IsValidEmail("user@example.com"); // true
```

## Особенности архитектуры

### Entity Framework Core отношения
- **Cascade Delete** для связанных данных клиента (удаление клиента удаляет его записи и предпочтения)
- **Restrict Delete** для мастеров и услуг (предотвращает удаление используемых сущностей)

### Автоматическое начисление баллов лояльности
- При завершении приёма автоматически добавляются баллы лояльности
- 1 балл за каждые 100 рублей дохода

### Расчёт зарплаты
- **Базовая сумма**: 50% от доходов мастера
- **Бонус**: 5000 рублей при выполнении более 50 приёмов в месяц
- Поддержка учёта вычетов

### Отслеживание товаров
- Автоматическое уведомление о низких остатках
- История всех операций с товарами (переполнение, использование, потери)
- Расчёт стоимости запасов

## Интеграция с базой данных

База данных инициализируется автоматически при первом запуске приложения:
```csharp
// В App.xaml.cs
protected override async void OnStartup(StartupEventArgs e)
{
    base.OnStartup(e);
    await DatabaseInitializer.InitializeAsync(); // Создаёт БД и добавляет начальные услуги
}
```
