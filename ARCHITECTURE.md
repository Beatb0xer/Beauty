# Архитектура системы управления салоном красоты

## Общая структура приложения

```
┌─────────────────────────────────────────────────────────────┐
│                      WPF UI Layer                           │
│  ┌───────────┐  ┌──────────┐  ┌──────────┐  ┌────────────┐ │
│  │  MainWnd  │  │Appointments│ │Clients   │  │ Reports    │ │
│  │           │  │  Window  │  │ Window   │  │ Window     │ │
│  └─────┬─────┘  └────┬─────┘  └────┬────┘  └────┬───────┘ │
└────────┼─────────────┼──────────────┼───────────┼─────────┘
         │             │              │           │
┌────────┼─────────────┼──────────────┼───────────┼─────────┐
│        │   Service Layer (Business Logic)       │           │
│  ┌─────▼─────┐  ┌──────────────┐  ┌─────────┐ │           │
│  │Appointment │  │ Inventory    │  │ Payroll  │ │           │
│  │  Service   │  │   Service    │  │ Service  │ │           │
│  └───────────┘  └──────────────┘  └─────────┘ │           │
│  ┌─────────────┐  ┌──────────────┐             │           │
│  │   Client    │  │   Master     │             │           │
│  │   Service   │  │   Service    │             │           │
│  └─────────────┘  └──────────────┘             │           │
│                    ▲                            │           │
└────────┬───────────┼────────────────────────────┼──────────┘
         │           │                            │
         │    ┌──────▼──────────────────┐         │
         │    │   DatabaseInitializer   │         │
         │    └────────────────────────┘         │
         │                                        │
┌────────▼─────────────────────────────────────────┼─────────┐
│              Data Access Layer                    │         │
│   ┌────────────────────────────────────────────┐ │         │
│   │        BeautyContext (DbContext)           │ │         │
│   │  • DbSet<Client>                            │ │         │
│   │  • DbSet<Master>                            │ │         │
│   │  • DbSet<Service>                           │ │         │
│   │  • DbSet<Appointment>                       │ │         │
│   │  • DbSet<Inventory>                         │ │         │
│   │  • DbSet<MasterPayroll>                     │ │         │
│   │  • ... и другие наборы данных              │ │         │
│   └──────────────────┬──────────────────────────┘ │         │
└────────────────────────┼───────────────────────────┼─────────┘
                         │                           │
         ┌───────────────▼──────────────┐            │
         │   SQLite Database            │            │
         │  (beauty.db)                 │            │
         │  ┌─────────────────────────┐ │            │
         │  │ Clients                 │ │            │
         │  │ Masters                 │ │            │
         │  │ Services                │ │            │
         │  │ Appointments            │ │            │
         │  │ Inventories             │ │            │
         │  │ MasterPayrolls          │ │            │
         │  │ ... (9 таблиц всего)    │ │            │
         │  └─────────────────────────┘ │            │
         └──────────────────────────────┘            │
                                                     │
                    ┌────────────────────────────────┘
                    │
                    ▼
            ┌───────────────────┐
            │  Utilities Layer  │
            │  ┌─────────────┐  │
            │  │   Helpers   │  │
            │  │ (Format,    │  │
            │  │ Calculate)  │  │
            │  └─────────────┘  │
            └───────────────────┘
```

## Слои архитектуры

### 1. Presentation Layer (UI) - WPF
**Отвественность:** Отображение данных и взаимодействие с пользователем

Окна и диалоги:
- `MainWindow.xaml` - главное окно с вкладками
- `AppointmentsWindow.xaml` - управление записями
- `ClientsWindow.xaml` - управление клиентами
- `ReportsWindow.xaml` - отчеты и аналитика
- `NewAppointmentDialog.xaml` - диалог создания записи

### 2. Business Logic Layer (Services)
**Отвественность:** Реализация бизнес-правил

**AppointmentService**
- Проверка доступности мастера
- Создание, отмена записей
- Завершение приёмов с выдачей баллов

**ClientService**
- Управление клиентской базой
- Ведение истории визитов
- Управление предпочтениями

**MasterService**
- Управление мастерами
- Установка расписания
- Расчёт производительности

**InventoryService**
- Учёт товаров
- Контроль низких остатков
- История операций

**PayrollService**
- Расчёт заработной платы
- Управление платежами
- История зарплат

**DatabaseInitializer**
- Инициализация БД
- Добавление стартовых данных

### 3. Data Access Layer
**Отвественность:** Взаимодействие с базой данных

**BeautyContext** - Entity Framework Core DbContext
- Конфигурация подключения SQLite
- Определение отношений между таблицами
- Миграции и инициализация

### 4. Models Layer
**Отвественность:** Определение доменных сущностей

```
Client ← has many → Appointment
                       ↑ ↑
                       │ └─ Service
                       └─── Master
```

Модели:
- `Client` - клиент салона
- `Master` - мастер/специалист
- `Service` - услуга (стрижка, окрашивание и т.д.)
- `Appointment` - запись на приём
- `MasterSchedule` - расписание мастера
- `ClientPreference` - предпочтения клиента
- `Inventory` - товары и материалы
- `InventoryTransaction` - операции с товарами
- `MasterPayroll` - зарплата мастера

### 5. Utilities Layer
**Отвественность:** Вспомогательные функции и расширения

`Helpers.cs`:
- `CurrencyHelper` - форматирование цен
- `DateTimeHelper` - работа с датами
- `AppointmentHelper` - логика расписания
- `FinancialHelper` - финансовые расчёты
- `InventoryHelper` - управление товарами
- `ValidationHelper` - валидация данных

## Модель данных (Entity Relationship Diagram)

```
┌────────────────┐
│    Clients     │
├────────────────┤
│ ID (PK)        │
│ FirstName      │
│ LastName       │
│ PhoneNumber    │
│ Email          │
│ RegistrationDate
│ LoyaltyPoints  │
│ Notes          │
└────────────────┘
       │
       │ 1:N
       │
┌──────▼──────────────┐
│   Appointments      │
├─────────────────────┤
│ ID (PK)             │
│ ClientId (FK)       │
│ MasterId (FK)       │
│ ServiceId (FK)      │
│ AppointmentDateTime │
│ DurationMinutes     │
│ Status              │
│ TotalPrice          │
│ CreatedAt           │
└─────────────────────┘
       ▲          ▲
       │ N:1      │ N:1
       │          │
┌──────┴──┐   ┌───┴─────────┐
│ Masters │   │  Services   │
├─────────┤   ├─────────────┤
│ ID (PK) │   │ ID (PK)     │
│ FirstN. │   │ Name        │
│ LastN.  │   │ Description │
│ Phone   │   │ Price       │
│ Email   │   │ Duration    │
│ Spec.   │   │ Category    │
│ Rate    │   │ IsActive    │
│ IsActive│   └─────────────┘
│ HireDate│
└────┬────┘
     │ 1:N
     │
┌────▼──────────────┐
│ MasterSchedules   │
├───────────────────┤
│ ID (PK)           │
│ MasterId (FK)     │
│ DayOfWeek         │
│ StartTime         │
│ EndTime           │
│ IsWorking         │
└───────────────────┘

┌────────────────┐
│  Inventories   │
├────────────────┤
│ ID (PK)        │
│ ProductName    │
│ Category       │
│ QuantityOnHand │
│ MinQuantity    │
│ PricePerUnit   │
│ LastRestockDate│
│ Supplier       │
└────────────┬───┘
             │ 1:N
             │
    ┌────────▼─────────────────┐
    │InventoryTransactions     │
    ├──────────────────────────┤
    │ ID (PK)                  │
    │ InventoryId (FK)         │
    │ Quantity                 │
    │ Type (Restock/Usage/Loss)│
    │ TransactionDate          │
    │ Notes                    │
    └──────────────────────────┘

┌─────────────────┐
│ MasterPayrolls  │
├─────────────────┤
│ ID (PK)         │
│ MasterId (FK)   │
│ PeriodStart     │
│ PeriodEnd       │
│ BaseAmount      │
│ Bonus           │
│ Deductions      │
│ NetAmount       │
│ IsPaid          │
│ PaidDate        │
└─────────────────┘

┌──────────────────┐
│ ClientPreferences│
├──────────────────┤
│ ID (PK)          │
│ ClientId (FK)    │
│ PreferenceKey   │
│ PreferenceValue │
└──────────────────┘
```

## Поток данных

### Создание новой записи
```
User (MainWindow) 
    ↓
Click "Новая запись"
    ↓
NewAppointmentDialog (выбор клиента, мастера, услуги, время)
    ↓
AppointmentService.CreateAppointmentAsync()
    ↓
CheckAvailabilityAsync() → проверка занятости мастера
    ↓
BeautyContext.Appointments.Add()
    ↓
SaveChangesAsync()
    ↓
SQLite Database
```

### Завершение приёма и выдача баллов
```
User (Appointments Window)
    ↓
Click "Завершить приём"
    ↓
AppointmentService.CompleteAppointmentAsync()
    ↓
Update Appointment Status = Completed
    ↓
ClientService.Update LoyaltyPoints += (TotalPrice / 100)
    ↓
SaveChangesAsync()
    ↓
SQLite Database
```

### Расчёт зарплаты
```
User (Payroll Window)
    ↓
Click "Рассчитать зарплату"
    ↓
PayrollService.CalculatePayrollAsync(masterId, period)
    ↓
Get all Completed Appointments for Master in Period
    ↓
Calculate: BaseAmount = Revenue * 50%
           Bonus = if (count > 50) then 5000 else 0
           NetAmount = BaseAmount + Bonus - Deductions
    ↓
Create MasterPayroll record
    ↓
SaveChangesAsync()
    ↓
SQLite Database
```

## Основные особенности

### ✅ Реализовано

1. **Управление записями**
   - Проверка доступности мастера
   - Исключение двойного бронирования
   - Статусы приёмов
   - Отмена и перенос

2. **CRM система**
   - Ведение клиентской базы
   - История визитов
   - Предпочтения клиентов
   - Программа лояльности

3. **Управление расписанием**
   - Установка расписания мастеров
   - Контроль рабочих часов
   - Ежедневное расписание

4. **Управление товарами**
   - Инвентаризация
   - Контроль низких остатков
   - История операций
   - Учёт использования

5. **Финансовый учет**
   - Автоматический расчёт зарплаты
   - История платежей
   - Система бонусов
   - Отслеживание доходов

### 🔌 Готово к интеграции

1. **SMS напоминания** - добавить сервис уведомлений
2. **Email рассылки** - интегрировать SMTP
3. **Telegram/WhatsApp** - подключить Telegram Bot API
4. **Платёжные системы** - интегрировать Stripe/Yandex.Kassa
5. **BI Отчёты** - подключить Power BI / Tableau

## Особенности реализации

### Безопасность данных
- Каскадное удаление для зависимых данных
- Ограничение на удаление используемых сущностей
- SQLite с файловым хранилищем

### Производительность
- Entity Framework Core с ленивой загрузкой
- Индексы на часто используемые поля
- Асинхронные операции для UI

### Масштабируемость
- Слоистая архитектура
- Отделение логики от UI
- Сервисные слои для расширения

## Развёртывание

### Первый запуск
1. Компилируется проект
2. Инициализируется БД (App.xaml.cs)
3. Добавляются стартовые услуги
4. Создаётся файл `%APPDATA%\BeautySalon\beauty.db`

### Обновление БД
```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

## Будущие улучшения

- [ ] Онлайн бронирование через веб-сайт
- [ ] Мобильное приложение для клиентов
- [ ] Интеграция с облачными сервисами
- [ ] Расширенная аналитика и BI
- [ ] Система управления правами доступа
- [ ] Резервное копирование данных
- [ ] Учёт нескольких салонов
- [ ] Синхронизация между филиалами
