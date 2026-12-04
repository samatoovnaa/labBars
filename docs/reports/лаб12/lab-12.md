# Отчёт · ЛР12. Сквозная сборка 
<table><tr><td>Поле</td><td>Значение</td></tr><tr><td>Дисциплина</td><td>Б1.В.ДЭ.01.02.02 · РИС и Web</td></tr><tr><td>Студент</td><td>Хасаншина Лейсан</td></tr><tr><td>Группа</td><td>ТРИС-3-23</td></tr></table>

## тема проекта 
«СИБУР · Управление рисками и инцидентами ИБ»

## 1. Цель 
Стенд работает целиком: Vue 3 на :5173, ASP.NET Core на :5000, PostgreSQL на :5432. Один и тот же номер инцидента виден на экране, в Network и в таблице базы. Три критерия из ТЗ проходят без ручных правок в базе.

## 2. Что сделали 
1. Клиент переведён с mock на настоящий API: `VITE_USE_MOCK=false` в `frontend/.env`, адрес берётся из `VITE_API_BASE_URL`. Все запросы идут через единый `api/client.js`.
2. Для авторизации используется JWT: токен сохраняется в `localStorage` и передаётся в заголовке `Authorization: Bearer`.
3. CORS на сервере разрешает один источник — `http://localhost:5173` — с помощью политики `AllowVue`.
4. В таблице появились действия по роли: диспетчер может назначить исполнителя (через модальное окно) и отменить заявку; инженер переводит свои заявки «Взять в работу» и «Закрыть».
5. В таблице инцидентов выводятся человекочитаемые названия категорий и исполнителей вместо ID. Добавлен фильтр по статусу.
6. Бэкенд защищён от невалидных переходов статусов (матрица переходов) и запрещает назначать исполнителя на закрытые/отменённые заявки.
7. Добавлены `docs/acceptance-check.md` (прогон трёх критериев) и `docs/known-defects.md` (ограничения). README переписан как инструкция поставки.

## 3. Порты и режимы 
<table>
<tr><td>Узел</td><td>Адрес</td><td>Как запускается</td></tr>
<tr><td>Vue + Vite</td><td>http://localhost:5173</td><td>npm run dev</td></tr>
<tr><td>ASP.NET Core</td><td>http://localhost:5000</td><td>dotnet run</td></tr>
<tr><td>PostgreSQL</td><td>localhost:5432</td><td>служба ОС</td></tr>
</table>
Мок (`USE_MOCK=true`) полностью удалён из рабочего кода. Все данные приходят с бэкенда.

## 4. Доказательство успеха — один id в трёх местах 
Прогон на стенде: **id = 8 · number = INC-F74DF752**

<table>
<tr><td>Где</td><td>Что показать</td><td>Факт</td></tr>
<tr><td>UI</td><td>строка заявки со статусом</td><td>«Попытка несанкционированного доступа к БД», категория «Утечка данных», статус «InProgress», исполнитель «Инженер».</td></tr>
<tr><td>Network</td><td>POST /api/incidents → 201, id в Response</td><td>201 Created, Location: http://localhost:5000/api/incidents/8, в теле ответа `"id": 8`.</td></tr>
<tr><td>SQL</td><td>SELECT * FROM "Incidents" WHERE "Id" = 8;</td><td>8 · INC-F74DF752 · Попытка несанк... · InProgress · category_id 1 · assignee_user_id 2</td></tr>
<tr><td>после рестарта API</td><td>GET /api/incidents → 200</td><td>200, те же number, title и status; данные пережили перезапуск процесса (Ctrl+C и dotnet run).</td></tr>
</table>

>  Вкладка Network с запросом POST и его Response
> ![alt text](Network1.png)
![alt text](Network2.png)

> Список инцидентов в UI до и после рестарта
> ![alt text](restart1.png)
![alt text](restart2.png)
> Окно pgAdmin с результатом SQL-запроса
![alt text](sql_select.png)

Последовательность запросов, снятая в браузере во время прогона:
- автор (диспетчер): `POST /api/auth/login` → 200
- автор (диспетчер): `POST /api/incidents` → 201
- диспетчер: `GET /api/employees` → 200 (для выпадающего списка)
- диспетчер: `PATCH /api/incidents/8/assignee` → 200
- инженер: `POST /api/auth/login` → 200
- инженер: `PATCH /api/incidents/8/status` → 200

## 5. Доказательство отказа 
<table>
<tr><td>Что сделали</td><td>Ожидание</td><td>Факт</td></tr>
<tr><td>инженер пытается создать инцидент</td><td>403 Forbidden</td><td>403 (сработала роль `[Authorize(Roles = "Dispatcher")]`)</td></tr>
<tr><td>инженер берет в работу заявку, назначенную на другого</td><td>403 Forbidden</td><td>403 (сработала проверка `UnauthorizedAccessException`)</td></tr>
<tr><td>перевод из Closed обратно в InProgress</td><td>409 Conflict</td><td>409 (сработала матрица `AllowedTransitions`)</td></tr>
<tr><td>попытка назначить исполнителя на Closed/Cancelled</td><td>409 Conflict</td><td>409 (сработал `catch (InvalidOperationException)` в контроллере)</td></tr>
<tr><td>остановленный API</td><td>клиент показывает ошибку</td><td>Всплывает alert «Сервер не отвечает»</td></tr>
</table>

## 6. Признаки CORS-проблемы (на случай повторения)
* запрос виден в Network, но приложение не получает ответ;
* Swagger на :5000 при этом работает;
* в консоли сообщение про CORS;
* это не обычный 500.
Лечение: в `Program.cs` политика `AllowVue` должна содержать точный origin `http://localhost:5173`, а клиент — отправлять заголовок `Authorization` (мы используем JWT, а не cookie).

## 7. Что осталось на следующую работу 
1. Прогон предзащиты по `docs/predefense-check.md` и демо (ЛР13).
2. Закрыть оставшиеся дефекты из `docs/known-defects.md` по приоритету 
3. Пояснительная записка курсовой работы.