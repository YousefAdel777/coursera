SET DEFINE OFF;

CREATE TABLE users (
    id NUMBER PRIMARY KEY,
    username VARCHAR2(255) NOT NULL,
    password VARCHAR2(255) NOT NULL,
    email VARCHAR2(255) UNIQUE NOT NULL,
    role VARCHAR2(15) DEFAULT 'STUDENT' NOT NULL,
    CONSTRAINT check_role_name CHECK (role IN ('STUDENT', 'INSTRUCTOR', 'ADMIN'))
);

CREATE SEQUENCE users_seq START WITH 1 INCREMENT BY 1;

CREATE OR REPLACE TRIGGER users_on_insert
  BEFORE INSERT ON users
  FOR EACH ROW
BEGIN
  IF :new.id IS NULL THEN
    SELECT users_seq.NEXTVAL INTO :new.id FROM dual;
  END IF;
END;
/

CREATE TABLE courses (
    id NUMBER PRIMARY KEY,
    title VARCHAR2(255) NOT NULL,
    description VARCHAR2(1000),
    instructor_id NUMBER NOT NULL,
    created_at DATE DEFAULT SYSDATE NOT NULL,
    price NUMBER(10, 2) DEFAULT 0 NOT NULL,
    CONSTRAINT fk_course_instructor FOREIGN KEY (instructor_id) REFERENCES users(id) ON DELETE CASCADE
);

CREATE SEQUENCE courses_seq START WITH 1 INCREMENT BY 1;

CREATE OR REPLACE TRIGGER courses_on_insert
  BEFORE INSERT ON courses
  FOR EACH ROW
BEGIN
  IF :new.id IS NULL THEN
    SELECT courses_seq.NEXTVAL INTO :new.id FROM dual;
  END IF;
END;
/

CREATE TABLE enrollments (
    user_id NUMBER NOT NULL,
    course_id NUMBER NOT NULL,
    enrollment_date DATE DEFAULT SYSDATE,
    PRIMARY KEY (user_id, course_id),
    CONSTRAINT fk_enroll_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    CONSTRAINT fk_enroll_course FOREIGN KEY (course_id) REFERENCES courses(id) ON DELETE CASCADE
);

CREATE OR REPLACE PROCEDURE get_all_enrollments (
    cursor OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN cursor FOR
    SELECT e.user_id, u.username, c.title, e.enrollment_date
    FROM enrollments e
    JOIN users u ON e.user_id = u.id
    JOIN courses c ON e.course_id = c.id;
END;
/

CREATE OR REPLACE PROCEDURE get_all_students (
    cursor OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN cursor FOR
    SELECT id, username FROM users WHERE role = 'STUDENT';
END;
/

CREATE OR REPLACE PROCEDURE get_all_courses (
    cursor OUT SYS_REFCURSOR
) AS
BEGIN
    OPEN cursor FOR
    SELECT id, title FROM courses;
END;
/

CREATE OR REPLACE PROCEDURE get_popular_course (
    out_id OUT NUMBER,
    out_title OUT VARCHAR2,
    out_enrollment_count OUT NUMBER
) AS
BEGIN
    SELECT id, title, enrollment_count
    INTO out_id, out_title, out_enrollment_count
    FROM (
        SELECT c.id, c.title, COUNT(e.user_id) AS enrollment_count
        FROM courses c
        JOIN enrollments e ON c.id = e.course_id
        GROUP BY c.id, c.title
        ORDER BY COUNT(e.user_id) DESC
    )
    WHERE ROWNUM = 1;
END;
/

CREATE OR REPLACE PROCEDURE get_most_enrolled_student (
    out_id OUT NUMBER,
    out_username OUT VARCHAR2,
    out_enroll_count OUT NUMBER
) AS
BEGIN
    SELECT id, username, enroll_count
    INTO out_id, out_username, out_enroll_count
    FROM (
        SELECT u.id, u.username, COUNT(e.course_id) AS enroll_count
        FROM users u
        JOIN enrollments e ON u.id = e.user_id
        GROUP BY u.id, u.username
        ORDER BY COUNT(e.course_id) DESC
    )
    WHERE ROWNUM = 1;
END;
/

INSERT INTO users (id, username, password, email, role) VALUES (1, 'admin', 'admin123', 'admin@platform.com', 'ADMIN');
INSERT INTO users (id, username, password, email, role) VALUES (2, 'Andrew Ng', 'pass1234', 'andrew.ng@email.com', 'INSTRUCTOR');
INSERT INTO users (id, username, password, email, role) VALUES (3, 'Andrej Karpathy', 'pass1234', 'andrej.karpathy@email.com', 'INSTRUCTOR');
INSERT INTO users (id, username, password, email, role) VALUES (4, 'Moustafa Saad', 'pass1234', 'moustafa.saad@email.com', 'INSTRUCTOR');
INSERT INTO users (id, username, password, email, role) VALUES (5, 'Youssef Adel', 'pass1234', 'youssef.adel@email.com', 'STUDENT');
INSERT INTO users (id, username, password, email, role) VALUES (6, 'Hossam Elaraby', 'pass1234', 'hossam.elaraby@email.com', 'STUDENT');
INSERT INTO users (id, username, password, email, role) VALUES (7, 'Yusuf Ahmed', 'pass1234', 'yusuf.ahmed@email.com', 'STUDENT');
INSERT INTO users (id, username, password, email, role) VALUES (8, 'Mohamed Ramadan', 'pass1234', 'mohamed.ramadan@email.com', 'STUDENT');
INSERT INTO users (id, username, password, email, role) VALUES (9, 'Ibrahim Yasser', 'pass1234', 'ibrahim.yasser@email.com', 'STUDENT');
INSERT INTO users (id, username, password, email, role) VALUES (10, 'Ali Abdelhady', 'pass1234', 'ali.abdelhady@email.com', 'STUDENT');

COMMIT;

INSERT INTO courses (id, title, description, instructor_id, created_at, price) VALUES (1, 'Introduction to Python', 'Learn Python programming from scratch. Covers variables, loops, functions, and OOP.', 2, TO_DATE('2023-09-01', 'YYYY-MM-DD'), 0);
INSERT INTO courses (id, title, description, instructor_id, created_at, price) VALUES (2, 'Web Development with HTML & CSS', 'Build modern responsive websites using HTML5 and CSS3.', 2, TO_DATE('2023-10-15', 'YYYY-MM-DD'), 49.99);
INSERT INTO courses (id, title, description, instructor_id, created_at, price) VALUES (3, 'Data Science Fundamentals', 'An introduction to data analysis, visualization, and machine learning basics.', 3, TO_DATE('2023-11-01', 'YYYY-MM-DD'), 79.99);
INSERT INTO courses (id, title, description, instructor_id, created_at, price) VALUES (4, 'JavaScript for Beginners', 'Master the basics of JavaScript including DOM manipulation and ES6 features.', 3, TO_DATE('2023-12-01', 'YYYY-MM-DD'), 29.99);
INSERT INTO courses (id, title, description, instructor_id, created_at, price) VALUES (5, 'Database Design with SQL', 'Learn relational database concepts and write powerful SQL queries.', 4, TO_DATE('2024-01-05', 'YYYY-MM-DD'), 0);
INSERT INTO courses (id, title, description, instructor_id, created_at, price) VALUES (6, 'Machine Learning with Python', 'Explore supervised and unsupervised learning algorithms using scikit-learn.', 4, TO_DATE('2024-02-10', 'YYYY-MM-DD'), 99.99);

COMMIT;

INSERT INTO enrollments (user_id, course_id, enrollment_date) VALUES (5, 1, TO_DATE('2024-01-10', 'YYYY-MM-DD'));
INSERT INTO enrollments (user_id, course_id, enrollment_date) VALUES (5, 2, TO_DATE('2024-01-15', 'YYYY-MM-DD'));
INSERT INTO enrollments (user_id, course_id, enrollment_date) VALUES (6, 1, TO_DATE('2024-01-12', 'YYYY-MM-DD'));
INSERT INTO enrollments (user_id, course_id, enrollment_date) VALUES (6, 3, TO_DATE('2024-02-01', 'YYYY-MM-DD'));
INSERT INTO enrollments (user_id, course_id, enrollment_date) VALUES (7, 4, TO_DATE('2024-02-05', 'YYYY-MM-DD'));
INSERT INTO enrollments (user_id, course_id, enrollment_date) VALUES (7, 5, TO_DATE('2024-02-10', 'YYYY-MM-DD'));
INSERT INTO enrollments (user_id, course_id, enrollment_date) VALUES (8, 3, TO_DATE('2024-02-20', 'YYYY-MM-DD'));
INSERT INTO enrollments (user_id, course_id, enrollment_date) VALUES (8, 6, TO_DATE('2024-03-01', 'YYYY-MM-DD'));
INSERT INTO enrollments (user_id, course_id, enrollment_date) VALUES (9, 2, TO_DATE('2024-03-05', 'YYYY-MM-DD'));
INSERT INTO enrollments (user_id, course_id, enrollment_date) VALUES (9, 5, TO_DATE('2024-03-10', 'YYYY-MM-DD'));
INSERT INTO enrollments (user_id, course_id, enrollment_date) VALUES (10, 4, TO_DATE('2024-03-15', 'YYYY-MM-DD'));
INSERT INTO enrollments (user_id, course_id, enrollment_date) VALUES (10, 6, TO_DATE('2024-03-20', 'YYYY-MM-DD'));

COMMIT;