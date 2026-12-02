INSERT INTO "Categories" ("Name") VALUES 
('Утечка данных'),
('Сбой оборудования');

INSERT INTO "Employees" ("Name", "Username", "PasswordHash", "Role") VALUES 
('Диспетчер', 'dispatcher', '$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy', 'Dispatcher'),
('Инженер', 'engineer', '$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy', 'Engineer'),
('Сидоров Сидор', 'sidorov', '$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy', 'Engineer');

INSERT INTO "Incidents" ("Number", "Title", "Description", "Status", "CategoryId", "CreatedByUserId", "AssigneeUserId") VALUES
('INC-001', 'Утечка базы клиентов', 'Обнаружена утечка через API', 'New', 1, 1, NULL),
('INC-002', 'Упал сервер 1С', 'Сервер не отвечает после обновления', 'InProgress', 2, 1, 2),
('INC-003', 'Фишинговая рассылка', 'Сотрудникам пришли письма от имени директора', 'Closed', 1, 2, 1),
('INC-004', 'Забыли пароль от Wi-Fi', 'Нужно восстановить доступ', 'Cancelled', 2, 3, NULL);