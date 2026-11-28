-- Добавляем категории
INSERT INTO categories (name) VALUES 
('Утечка данных'),
('Сбой оборудования');
-- Добавляем сотрудников (с логинами и ролями для ЛР11!)
INSERT INTO employees (name, username, password_hash, role) VALUES 
('Диспетчер', 'dispatcher', '$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy', 'Dispatcher'),
('Инженер', 'engineer', '$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy', 'Engineer'),
('Сидоров Сидор', 'sidorov', '$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy', 'Engineer');

-- Добавляем инциденты (все 4 статуса)
INSERT INTO incidents (number, title, description, status, category_id, created_by_user_id, assignee_user_id) VALUES
('INC-001', 'Утечка базы клиентов', 'Обнаружена утечка через API', 'New', 1, 1, NULL),
('INC-002', 'Упал сервер 1С', 'Сервер не отвечает после обновления', 'InProgress', 2, 1, 2),
('INC-003', 'Фишинговая рассылка', 'Сотрудникам пришли письма от имени директора', 'Closed', 1, 2, 1),
('INC-004', 'Забыли пароль от Wi-Fi', 'Нужно восстановить доступ', 'Cancelled', 2, 3, NULL);