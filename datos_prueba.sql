-- Script para agregar datos de prueba a la base de datos
-- Ejecutar en DB Browser SQLite

-- 40 Personas
INSERT INTO Personas (DNI, Nombre, Apellido, Email, Telefono) VALUES
('12345678', 'Juan', 'Pérez', 'juan.perez@email.com', '1134567890'),
('23456789', 'María', 'González', 'maria.gonzalez@email.com', '1145678901'),
('34567890', 'Carlos', 'Rodríguez', 'carlos.rodriguez@email.com', '1156789012'),
('45678901', 'Ana', 'Martínez', 'ana.martinez@email.com', '1167890123'),
('56789012', 'Luis', 'López', 'luis.lopez@email.com', '1178901234'),
('67890123', 'Sofía', 'Fernández', 'sofia.fernandez@email.com', '1189012345'),
('78901234', 'Miguel', 'García', 'miguel.garcia@email.com', '1190123456'),
('89012345', 'Laura', 'Sánchez', 'laura.sanchez@email.com', '1101234567'),
('90123456', 'Diego', 'Ramírez', 'diego.ramirez@email.com', '1112345678'),
('01234567', 'Valentina', 'Torres', 'valentina.torres@email.com', '1123456789'),
('11223344', 'Martín', 'Silva', 'martin.silva@email.com', '1134567891'),
('22334455', 'Camila', 'Vargas', 'camila.vargas@email.com', '1145678902'),
('33445566', 'Javier', 'Castro', 'javier.castro@email.com', '1156789013'),
('44556677', 'Lucía', 'Morales', 'lucia.morales@email.com', '1167890124'),
('55667788', 'Sebastián', 'Rojas', 'sebastian.rojas@email.com', '1178901235'),
('66778899', 'Isabella', 'Méndez', 'isabella.mendez@email.com', '1189012346'),
('77889900', 'Mateo', 'Ortiz', 'mateo.ortiz@email.com', '1190123457'),
('88990011', 'Emma', 'Cruz', 'emma.cruz@email.com', '1101234568'),
('99001122', 'Nicolás', 'Reyes', 'nicolas.reyes@email.com', '1112345679'),
('10111213', 'Renata', 'Flores', 'renata.flores@email.com', '1123456780'),
('20212223', 'Tomás', 'Herrera', 'tomas.herrera@email.com', '1134567892'),
('30313233', 'Abril', 'Navarro', 'abril.navarro@email.com', '1145678903'),
('40414243', 'Santiago', 'Vega', 'santiago.vega@email.com', '1156789014'),
('50515253', 'Catalina', 'Medina', 'catalina.medina@email.com', '1167890125'),
('60616263', 'Joaquín', 'Romero', 'joaquin.romero@email.com', '1178901236'),
('70717273', 'Victoria', 'Aguilar', 'victoria.aguilar@email.com', '1189012347'),
('80818283', 'Felipe', 'Soto', 'felipe.soto@email.com', '1190123458'),
('90919293', 'Mía', 'Guzmán', 'mia.guzman@email.com', '1101234569'),
('10203040', 'Andrés', 'Campos', 'andres.campos@email.com', '1112345670'),
('11213141', 'Alma', 'Peña', 'alma.pena@email.com', '1123456781'),
('12223242', 'Gabriel', 'Cabrera', 'gabriel.cabrera@email.com', '1134567893'),
('13233343', 'Elena', 'Ibáñez', 'elena.ibanez@email.com', '1145678904'),
('14243444', 'Bruno', 'Ramos', 'bruno.ramos@email.com', '1156789015'),
('15253545', 'Paula', 'Núñez', 'paula.nunez@email.com', '1167890126'),
('16263646', 'Lucas', 'Molina', 'lucas.molina@email.com', '1178901237'),
('17273747', 'Julieta', 'Benítez', 'julieta.benitez@email.com', '1189012348'),
('18283848', 'Federico', 'Correa', 'federico.correa@email.com', '1190123459'),
('19293949', 'Bianca', 'Paredes', 'bianca.paredes@email.com', '1101234560'),
('20304050', 'Emiliano', 'Ríos', 'emiliano.rios@email.com', '1112345671'),
('21314151', 'Delfina', 'Acosta', 'delfina.acosta@email.com', '1123456782');


-- 3 Eventos Deportivos (ResponsableId debe existir en Personas)
INSERT INTO Eventos (Nombre, CupoMaximo, ResponsableId, FechaHoraInicio, DuracionHoras, Descripcion) VALUES
('Fútbol 5', 20, 1, '2026-01-15 18:00:00', 2.0, 'Partido de fútbol 5 en cancha sintética'),
('Básquet', 15, 5, '2026-01-16 19:00:00', 1.5, 'Entrenamiento de básquetbol'),
('Natación', 18, 10, '2026-01-18 16:00:00', 1.0, 'Clase de natación nivel intermedio');

-- 38 Reservas (PersonaId debe existir en Personas, EventoDeportivoId en Eventos)
-- Estado: 0=Pendiente, 1=Confirmada, 2=Ausente
INSERT INTO Reservas (PersonaId, EventoDeportivoId, FechaAltaReserva, Estado) VALUES
(1, 1, '2026-01-10 10:00:00', 1),
(2, 1, '2026-01-10 10:15:00', 1),
(3, 1, '2026-01-10 10:30:00', 1),
(4, 1, '2026-01-10 10:45:00', 0),
(5, 1, '2026-01-10 11:00:00', 1),
(6, 1, '2026-01-10 11:15:00', 1),
(7, 1, '2026-01-10 11:30:00', 1),
(8, 1, '2026-01-10 11:45:00', 0),
(9, 1, '2026-01-10 12:00:00', 1),
(10, 1, '2026-01-10 12:15:00', 1),
(11, 1, '2026-01-10 12:30:00', 1),
(12, 1, '2026-01-10 12:45:00', 1),
(13, 2, '2026-01-11 08:00:00', 1),
(14, 2, '2026-01-11 08:15:00', 1),
(15, 2, '2026-01-11 08:30:00', 0),
(16, 2, '2026-01-11 08:45:00', 1),
(17, 2, '2026-01-11 09:00:00', 1),
(18, 2, '2026-01-11 09:15:00', 1),
(19, 2, '2026-01-11 09:30:00', 1),
(20, 2, '2026-01-11 09:45:00', 0),
(21, 2, '2026-01-11 10:00:00', 1),
(22, 2, '2026-01-11 10:15:00', 1),
(23, 2, '2026-01-11 10:30:00', 1),
(24, 2, '2026-01-11 10:45:00', 1),
(25, 2, '2026-01-11 11:00:00', 2),
(26, 3, '2026-01-12 07:00:00', 1),
(27, 3, '2026-01-12 07:15:00', 1),
(28, 3, '2026-01-12 07:30:00', 1),
(29, 3, '2026-01-12 07:45:00', 0),
(30, 3, '2026-01-12 08:00:00', 1),
(31, 3, '2026-01-12 08:15:00', 1),
(32, 3, '2026-01-12 08:30:00', 1),
(33, 3, '2026-01-12 08:45:00', 1),
(34, 3, '2026-01-12 09:00:00', 2),
(35, 3, '2026-01-12 09:15:00', 1),
(36, 3, '2026-01-12 09:30:00', 1),
(37, 3, '2026-01-12 09:45:00', 0),
(38, 3, '2026-01-12 10:00:00', 1);

-- Permisos para usuarios (si necesitas configurar permisos)
-- INSERT INTO UsuarioPermisos (UsuarioId, Permiso) VALUES
-- (1, 'UsuarioAlta'),
-- (1, 'UsuarioBaja'),
-- (1, 'UsuarioModificacion');
