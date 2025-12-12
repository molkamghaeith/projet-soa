INSERT INTO users (username, password, role) VALUES
('admin', '$2a$10$VaX2awqNn84DOBihQbKV7OD.MenGnDeu4c3tUZkezlEn7gtIK8qia', 'ADMIN'),
('user1', '$2a$10$23WLamswhGPuMAnIQVMGj.xbbjPg3JLfRDMlATsX2t5BOdyNHutm', 'USER');
INSERT INTO invoices (student_id, student_name, amount, description, paid) VALUES
('admin', 'Admin User', 5000, 'Frais Licence', FALSE),
('admin', 'Admin User', 7000, 'Frais Master', FALSE),
('user1', 'Student One', 4500, 'Frais Licence', TRUE),
('user1', 'Student One', 6500, 'Frais Master', FALSE),
('user2', 'Student Two', 8000, 'Frais Doctorat', FALSE);
