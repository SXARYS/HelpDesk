-- Схема БД HelpDesk
DROP TABLE IF EXISTS comments CASCADE;
DROP TABLE IF EXISTS ticket_status_history CASCADE;
DROP TABLE IF EXISTS tickets CASCADE;
DROP TABLE IF EXISTS employees CASCADE;
DROP TABLE IF EXISTS equipment CASCADE;

CREATE TABLE equipment (
    id               SERIAL PRIMARY KEY,
    inventory_number VARCHAR(50)  NOT NULL UNIQUE,
    name             VARCHAR(200) NOT NULL,
    department       VARCHAR(100) NOT NULL,
    is_deleted       BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE TABLE employees (
    id         SERIAL PRIMARY KEY,
    full_name  VARCHAR(200) NOT NULL,
    position   VARCHAR(100) NOT NULL,
    department VARCHAR(100) NOT NULL,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE TABLE tickets (
    id           SERIAL PRIMARY KEY,
    author_id    INT NOT NULL REFERENCES employees(id),
    equipment_id INT NOT NULL REFERENCES equipment(id),
    title        VARCHAR(200) NOT NULL CHECK (title <> ''),
    description  TEXT NOT NULL CHECK (length(description) <= 2000),
    priority     VARCHAR(10) NOT NULL
                 CHECK (priority IN ('Low','Normal','High','Critical')),
    status       VARCHAR(15) NOT NULL DEFAULT 'New'
                 CHECK (status IN ('New','InProgress','Resolved','Closed','Cancelled')),
    created_at   TIMESTAMPTZ NOT NULL DEFAULT now(),
    assignee_id  INT NULL REFERENCES employees(id)
);

CREATE INDEX idx_tickets_status      ON tickets(status);
CREATE INDEX idx_tickets_priority    ON tickets(priority);
CREATE INDEX idx_tickets_created_at  ON tickets(created_at);
CREATE INDEX idx_tickets_assignee_id ON tickets(assignee_id);

CREATE TABLE ticket_status_history (
    id          SERIAL PRIMARY KEY,
    ticket_id   INT NOT NULL REFERENCES tickets(id) ON DELETE CASCADE,
    from_status VARCHAR(15) NOT NULL,
    to_status   VARCHAR(15) NOT NULL,
    changed_at  TIMESTAMPTZ NOT NULL DEFAULT now(),
    changed_by  INT NOT NULL REFERENCES employees(id)
);

CREATE TABLE comments (
    id         SERIAL PRIMARY KEY,
    ticket_id  INT NOT NULL REFERENCES tickets(id) ON DELETE CASCADE,
    author_id  INT NOT NULL REFERENCES employees(id),
    text       TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now()
);