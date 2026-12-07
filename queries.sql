CREATE TABLE groups (
    id    SERIAL PRIMARY KEY,
    name  VARCHAR(50) NOT NULL,
    dean  VARCHAR(100)
);

CREATE TABLE students (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    full_name       VARCHAR(100) NOT NULL,
    email           VARCHAR(100) NOT NULL,
    group_id        INT REFERENCES groups(id),          -- 1:N
    enrollment_year INT NOT NULL,
    is_active       BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE UNIQUE INDEX ix_students_email ON students(email);

CREATE TABLE teachers (
    id        SERIAL PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    email     VARCHAR(100) NOT NULL UNIQUE,
    rating    NUMERIC(3,2)
);

CREATE TABLE subjects (
    id        SERIAL PRIMARY KEY,
    title     VARCHAR(100) NOT NULL,
    credits   NUMERIC(4,1),
    is_active BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE submissions (
    id           UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    student_id   UUID REFERENCES students(id),
    subject_id   INT  REFERENCES subjects(id),          -- N:N через эту таблицу
    submitted_at TIMESTAMP NOT NULL DEFAULT NOW(),
    score        NUMERIC(5,2),
    is_late      BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE TABLE analysis_results (
    id            SERIAL PRIMARY KEY,
    submission_id UUID REFERENCES submissions(id),
    analyzed_at   TIMESTAMP NOT NULL DEFAULT NOW(),
    confidence    NUMERIC(3,2),
    passed        BOOLEAN NOT NULL DEFAULT FALSE
);

INSERT INTO groups (name, dean) VALUES
('ИВТб-2302', 'Иванов И.И.'),
('ИВТб-2301', 'Петров П.П.');

INSERT INTO students (full_name, email, group_id, enrollment_year, is_active) VALUES
('Аня Смирнова',  'anya@vyatsu.ru',  1, 2023, TRUE),
('Боря Козлов',   'borya@vyatsu.ru', 1, 2023, TRUE),
('Вера Волкова',  'vera@vyatsu.ru',  2, 2023, FALSE),
('Глеб Орлов',    'gleb@vyatsu.ru',  2, 2024, TRUE);

INSERT INTO teachers (full_name, email, rating) VALUES
('Сергей Преподавателев', 'sergey@vyatsu.ru', 4.75),
('Ольга Наставникова',    'olga@vyatsu.ru',   4.20);

INSERT INTO subjects (title, credits, is_active) VALUES
('Управление данными',   4.0, TRUE),
('Программирование на C#', 5.5, TRUE),
('Веб-технологии',       3.0, FALSE);

INSERT INTO submissions (student_id, subject_id, submitted_at, score, is_late) VALUES
((SELECT id FROM students WHERE email='anya@vyatsu.ru'),  1, '2026-11-01 10:00', 92.50, FALSE),
((SELECT id FROM students WHERE email='anya@vyatsu.ru'),  2, '2026-11-05 12:30', 85.00, FALSE),
((SELECT id FROM students WHERE email='borya@vyatsu.ru'), 1, '2026-11-02 09:00', 61.00, TRUE),
((SELECT id FROM students WHERE email='vera@vyatsu.ru'),  2, '2026-11-06 18:45', 45.50, TRUE),
((SELECT id FROM students WHERE email='gleb@vyatsu.ru'),  1, '2026-11-03 14:20', 78.00, FALSE);

INSERT INTO analysis_results (submission_id, analyzed_at, confidence, passed) VALUES
((SELECT id FROM submissions WHERE score=92.50), '2026-11-01 11:00', 0.97, TRUE),
((SELECT id FROM submissions WHERE score=61.00), '2026-11-02 10:00', 0.81, TRUE),
((SELECT id FROM submissions WHERE score=45.50), '2026-11-06 19:00', 0.66, FALSE);

-- 1. Выборка с фильтрацией и сортировкой
SELECT full_name, email, enrollment_year
FROM students
WHERE is_active = TRUE AND enrollment_year = 2023
ORDER BY full_name;

-- 2. Изменение данных
UPDATE students
SET is_active = TRUE
WHERE email = 'vera@vyatsu.ru';

-- 3. Удаление данных
DELETE FROM analysis_results
WHERE passed = FALSE;

-- 4. Группировка: число сдач и средний балл по каждому предмету
SELECT sub.title,
       COUNT(s.id)             AS submissions_count,
       ROUND(AVG(s.score), 2)  AS avg_score
FROM submissions s
JOIN subjects sub ON sub.id = s.subject_id
GROUP BY sub.title
ORDER BY avg_score DESC;

-- 5. INNER JOIN (пересечение): только студенты+предметы, где есть сдачи
SELECT st.full_name, sub.title, s.score
FROM submissions s
JOIN students st  ON st.id  = s.student_id
JOIN subjects sub ON sub.id = s.subject_id
ORDER BY st.full_name;

-- 6. LEFT JOIN: ВСЕ предметы, даже без сдач ("Веб-технологии" -> NULL)
SELECT sub.title, s.score
FROM subjects sub
LEFT JOIN submissions s ON s.subject_id = sub.id
ORDER BY sub.title;

-- 7. RIGHT JOIN: зеркало левого (те же строки, таблицы поменяны местами)
SELECT sub.title, s.score
FROM submissions s
RIGHT JOIN subjects sub ON sub.id = s.subject_id
ORDER BY sub.title;
