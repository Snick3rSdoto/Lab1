# Система управління бібліотекою

Вебзастосунок для управління бібліотечним фондом. Лабораторна робота з дисципліни "ІНСТРУМЕНТАЛЬНІ СЕРЕДОВИЩА ТА ТЕХНОЛОГІЇ ПРОГРАМУВАННЯ".

---

## Призначення проєкту

Інформаційна система для автоматизації роботи бібліотеки:
- Облік книг, авторів, жанрів
- Управління читачами та видачами книг
- Аналітичний дашборд із графіками
- Експорт / імпорт даних через Excel
- Рольова авторизація (Admin, Librarian, Reader)

---

## Використані технології

| Технологія | Версія |
|---|---|
| .NET | 8.0 |
| ASP.NET Core MVC | 8.0 |
| Entity Framework Core | 8.0 |
| Npgsql.EntityFrameworkCore.PostgreSQL | 8.0.4 |
| ASP.NET Core Identity | 8.0 |
| ClosedXML | 0.102.3 |
| Bootstrap | 5.3 |
| Chart.js | 4.4 |
| PostgreSQL | 14+ |

---

## Встановлення .NET SDK 8

### Ubuntu / Debian
```bash
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0
```

### Arch Linux
```bash
sudo pacman -S dotnet-sdk-8.0
```

### Fedora
```bash
sudo dnf install dotnet-sdk-8.0
```

Перевірка:
```bash
dotnet --version
```

---

## Встановлення PostgreSQL

### Ubuntu / Debian
```bash
sudo apt-get install -y postgresql postgresql-contrib
sudo systemctl start postgresql
sudo systemctl enable postgresql
```

### Arch Linux
```bash
sudo pacman -S postgresql
sudo systemctl start postgresql
sudo systemctl enable postgresql
```

### Fedora
```bash
sudo dnf install postgresql-server postgresql-contrib
sudo postgresql-setup --initdb
sudo systemctl start postgresql
sudo systemctl enable postgresql
```

---

## Створення бази даних

```bash
sudo -u postgres psql
```

У psql виконати:
```sql
CREATE DATABASE "LibraryManagementSystem";
CREATE USER postgres WITH PASSWORD 'postgres';
GRANT ALL PRIVILEGES ON DATABASE "LibraryManagementSystem" TO postgres;
\q
```

---

## Налаштування рядка підключення

Відкрийте файл `appsettings.json` та вкажіть свої параметри підключення:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=LibraryManagementSystem;Username=postgres;Password=postgres"
  }
}
```

---

## Команди для запуску

```bash
# Відновлення пакетів
dotnet restore

# Компіляція проєкту
dotnet build

# Встановлення EF Core Tools (якщо не встановлено)
dotnet tool install --global dotnet-ef --version 8.0.8
export PATH="$PATH:$HOME/.dotnet/tools"

# Створення міграції
dotnet ef migrations add InitialCreate

# Застосування міграцій до бази даних
dotnet ef database update

# Запуск застосунку
dotnet run
```

Застосунок буде доступний за адресою: **http://localhost:5000**

---

## Тестовий акаунт адміністратора

Адміністратор створюється автоматично під час першого запуску.

| Поле | Значення |
|---|---|
| Email | `admin@library.com` |
| Пароль | `Admin123!` |
| Роль | Admin |

---

## Структура проєкту

```
LibraryManagementSystem/
├── Controllers/          # MVC контролери
│   ├── AccountController.cs
│   ├── AuthorsController.cs
│   ├── BooksController.cs
│   ├── GenresController.cs
│   ├── HomeController.cs
│   ├── LoansController.cs
│   └── ReadersController.cs
├── Data/                 # DbContext та ініціалізація БД
│   ├── ApplicationDbContext.cs
│   └── DbInitializer.cs
├── Migrations/           # EF Core міграції
├── Models/               # Domain моделі
│   ├── ApplicationUser.cs
│   ├── Author.cs
│   ├── Book.cs
│   ├── Genre.cs
│   ├── Loan.cs
│   └── Reader.cs
├── Services/             # Сервіси
│   ├── DashboardService.cs
│   ├── ExcelService.cs
│   ├── IDashboardService.cs
│   └── IExcelService.cs
├── ViewModels/           # View моделі
│   ├── BookSearchViewModel.cs
│   ├── DashboardViewModel.cs
│   ├── LoginViewModel.cs
│   └── RegisterViewModel.cs
├── Views/                # Razor Views
│   ├── Account/
│   ├── Authors/
│   ├── Books/
│   ├── Genres/
│   ├── Home/
│   ├── Loans/
│   ├── Readers/
│   └── Shared/
├── wwwroot/              # Статичні файли
├── appsettings.json      # Конфігурація
└── Program.cs            # Точка входу
```

---

## Функціонал

- **Дашборд** — статистичні картки та 4 графіки (Chart.js)
- **CRUD** — повне управління авторами, жанрами, книгами, читачами, видачами
- **Пошук** — пошук книг за назвою/ISBN, фільтрація за жанром та автором, сортування, пагінація
- **Excel** — експорт Books/Readers/Loans, імпорт Books/Readers
- **Авторизація** — ролі Admin, Librarian, Reader
- **Валідація** — DataAnnotations на всіх моделях

---

## Ролі користувачів

| Роль | Права |
|---|---|
| Admin | Повний доступ (CRUD + видалення) |
| Librarian | Перегляд, створення, редагування |
| Reader | Тільки перегляд |
