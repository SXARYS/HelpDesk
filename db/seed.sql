-- Тестовые данные
INSERT INTO employees (full_name, position, department) VALUES
('Иванов Иван Иванович',    'Инженер',    'Цех №1'),
('Петров Пётр Петрович',    'Механик',    'Цех №2'),
('Сидорова Анна Сергеевна', 'Менеджер',   'Отдел ИТ');

INSERT INTO equipment (inventory_number, name, department) VALUES
('INV-001', 'Станок фрезерный',  'Цех №1'),
('INV-002', 'Компьютер Dell',    'Отдел ИТ'),
('INV-003', 'Принтер HP',        'Цех №2');

-- 5 заявок — по одной в каждом статусе
-- New
INSERT INTO tickets (author_id, equipment_id, title, description, priority, status, created_at)
VALUES (1, 1, 'Станок не включается',  'При нажатии кнопки ничего не происходит', 'High',     'New',        now() - interval '1 hour');
-- InProgress
INSERT INTO tickets (author_id, equipment_id, title, description, priority, status, created_at, assignee_id)
VALUES (2, 2, 'Компьютер тормозит',    'Сильно тормозит при работе',              'Normal',   'InProgress', now() - interval '5 hours', 1);
-- Resolved
INSERT INTO tickets (author_id, equipment_id, title, description, priority, status, created_at, assignee_id)
VALUES (3, 3, 'Принтер не печатает',   'Замятие бумаги',                          'Low',      'Resolved',   now() - interval '2 days', 2);
-- Closed
INSERT INTO tickets (author_id, equipment_id, title, description, priority, status, created_at, assignee_id)
VALUES (1, 2, 'Не работает мышь',      'Заменили мышь',                           'Low',      'Closed',     now() - interval '5 days', 3);
-- Cancelled
INSERT INTO tickets (author_id, equipment_id, title, description, priority, status, created_at)
VALUES (2, 1, 'Станок шумит',          'Заявка отменена — не подтвердилось',      'Critical', 'Cancelled',  now() - interval '3 days');

-- Просроченная Critical (для отчёта)
INSERT INTO tickets (author_id, equipment_id, title, description, priority, status, created_at)
VALUES (1, 1, 'Просроченная заявка',   'Critical, создана 5 часов назад',         'Critical', 'New',        now() - interval '5 hours');

-- История статусов для InProgress-заявки (id=2)
INSERT INTO ticket_status_history (ticket_id, from_status, to_status, changed_at, changed_by)
VALUES (2, 'New', 'InProgress', now() - interval '4 hours', 1);