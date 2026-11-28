# Система управления рисками и инцидентами информационной безопасности
**Студент:** Хасаншина Лейсан Саматовна  
**Группа:** ТРИС-3-23  
«Проектирование цифровой экосистемы предприятия ПАО „Сибур Холдинг“ и разработка программного обеспечения „Управление рисками и инцидентами информационной безопасности“»

## Документация

- [Архитектура](docs/architecture.md)
- [Модель данных](docs/data-model.md)
- [API-контракт](docs/api-contract.md)
- [Матрица требований](docs/requirements-matrix.md)
- [ТЗ](docs/project-proposal.md)
- [Требования ЛР1](docs/lab-01-requirements.md)
- [Матрица ролей](docs/role-matrix.md)

## Стек технологий
- **Frontend:** Vue 3 + Vite (порт 5173)
- **Backend:** ASP.NET Core (порт 5000)
- **База данных:** PostgreSQL (порт 5432)

---

## Запуск проекта (пошагово)

1. Установите PostgreSQL и создайте пустую базу данных `course_incidents`.

### 2. Настройка бэкенда
В целях безопасности пароли и ключи **не хранятся в репозитории**. 
Для локального запуска вы можете использовать файл `appsettings.Development.json` (он добавлен в `.gitignore` и не попадет в Git). 

В папке `backend` есть шаблон `appsettings.Development.json.example`. Скопируйте его в `appsettings.Development.json` и заполните своими данными:

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=course_incidents;Username=postgres;Password=ВАШ_ПАРОЛЬ"
  },
  "Jwt": {
    "Key": "ВАШ_ДЛИННЫЙ_СЛУЧАЙНЫЙ_КЛЮЧ_ДЛЯ_ПОДПИСИ"
  }
}