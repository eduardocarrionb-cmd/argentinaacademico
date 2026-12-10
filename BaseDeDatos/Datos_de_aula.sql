-- Escenario opcional. Ejecutar exclusivamente en una base de aula después de Instalar.sql.
USE ArgentinaAcademico;
GO
SET XACT_ABORT ON;
BEGIN TRAN;
DECLARE @Grupo TABLE(N int primary key, Nombre nvarchar(150),Carrera int,Ciclo int,Turno nvarchar(20),Seccion nvarchar(10));
INSERT @Grupo VALUES
(1,N'Alina Salcedo Calderón',1,1,N'Diurno','A'),
(2,N'Bruno Rivas Calderón',1,1,N'Diurno','B'),
(3,N'Carla León Calderón',1,1,N'Nocturno','A'),
(4,N'Diego Calderón Calderón',1,1,N'Nocturno','B'),
(5,N'Elisa Quispe Calderón',1,2,N'Diurno','A'),
(6,N'Felipe Medina Calderón',1,2,N'Diurno','B'),
(7,N'Gabriela Soto Calderón',1,2,N'Nocturno','A'),
(8,N'Hugo Paredes Quispe',1,2,N'Nocturno','B'),
(9,N'Inés Luna Quispe',1,3,N'Diurno','A'),
(10,N'Julián Chávez Quispe',1,3,N'Diurno','B'),
(11,N'Kiara Díaz Quispe',1,3,N'Nocturno','A'),
(12,N'Luis Vega Quispe',1,3,N'Nocturno','B'),
(13,N'Mara Flores Quispe',1,4,N'Diurno','A'),
(14,N'Nicolás Torres Quispe',1,4,N'Diurno','B'),
(15,N'Olivia Ramos Medina',1,4,N'Nocturno','A'),
(16,N'Pablo Rojas Medina',1,4,N'Nocturno','B'),
(17,N'Raquel Huamán Medina',1,5,N'Diurno','A'),
(18,N'Alina Vera Medina',1,5,N'Diurno','B'),
(19,N'Bruno Reyes Medina',1,5,N'Nocturno','A'),
(20,N'Carla Salcedo Medina',1,5,N'Nocturno','B'),
(21,N'Diego Rivas Medina',1,6,N'Diurno','A'),
(22,N'Elisa León Soto',1,6,N'Diurno','B'),
(23,N'Felipe Calderón Soto',1,6,N'Nocturno','A'),
(24,N'Gabriela Quispe Soto',1,6,N'Nocturno','B'),
(25,N'Hugo Medina Soto',2,1,N'Diurno','A'),
(26,N'Inés Soto Soto',2,1,N'Diurno','B'),
(27,N'Julián Paredes Soto',2,1,N'Nocturno','A'),
(28,N'Kiara Luna Soto',2,1,N'Nocturno','B'),
(29,N'Luis Chávez Paredes',2,2,N'Diurno','A'),
(30,N'Mara Díaz Paredes',2,2,N'Diurno','B'),
(31,N'Nicolás Vega Paredes',2,2,N'Nocturno','A'),
(32,N'Olivia Flores Paredes',2,2,N'Nocturno','B'),
(33,N'Pablo Torres Paredes',2,3,N'Diurno','A'),
(34,N'Raquel Ramos Paredes',2,3,N'Diurno','B'),
(35,N'Alina Rojas Paredes',2,3,N'Nocturno','A'),
(36,N'Bruno Huamán Luna',2,3,N'Nocturno','B'),
(37,N'Carla Vera Luna',2,4,N'Diurno','A'),
(38,N'Diego Reyes Luna',2,4,N'Diurno','B'),
(39,N'Elisa Salcedo Luna',2,4,N'Nocturno','A'),
(40,N'Felipe Rivas Luna',2,4,N'Nocturno','B'),
(41,N'Gabriela León Luna',2,5,N'Diurno','A'),
(42,N'Hugo Calderón Luna',2,5,N'Diurno','B'),
(43,N'Inés Quispe Chávez',2,5,N'Nocturno','A'),
(44,N'Julián Medina Chávez',2,5,N'Nocturno','B'),
(45,N'Kiara Soto Chávez',2,6,N'Diurno','A'),
(46,N'Luis Paredes Chávez',2,6,N'Diurno','B'),
(47,N'Mara Luna Chávez',2,6,N'Nocturno','A'),
(48,N'Nicolás Chávez Chávez',2,6,N'Nocturno','B'),
(49,N'Olivia Díaz Chávez',3,1,N'Diurno','A'),
(50,N'Pablo Vega Díaz',3,1,N'Diurno','B'),
(51,N'Raquel Flores Díaz',3,1,N'Nocturno','A'),
(52,N'Alina Torres Díaz',3,1,N'Nocturno','B'),
(53,N'Bruno Ramos Díaz',3,2,N'Diurno','A'),
(54,N'Carla Rojas Díaz',3,2,N'Diurno','B'),
(55,N'Diego Huamán Díaz',3,2,N'Nocturno','A'),
(56,N'Elisa Vera Díaz',3,2,N'Nocturno','B'),
(57,N'Felipe Reyes Vega',3,3,N'Diurno','A'),
(58,N'Gabriela Salcedo Vega',3,3,N'Diurno','B'),
(59,N'Hugo Rivas Vega',3,3,N'Nocturno','A'),
(60,N'Inés León Vega',3,3,N'Nocturno','B'),
(61,N'Julián Calderón Vega',3,4,N'Diurno','A'),
(62,N'Kiara Quispe Vega',3,4,N'Diurno','B'),
(63,N'Luis Medina Vega',3,4,N'Nocturno','A'),
(64,N'Mara Soto Flores',3,4,N'Nocturno','B'),
(65,N'Nicolás Paredes Flores',3,5,N'Diurno','A'),
(66,N'Olivia Luna Flores',3,5,N'Diurno','B'),
(67,N'Pablo Chávez Flores',3,5,N'Nocturno','A'),
(68,N'Raquel Díaz Flores',3,5,N'Nocturno','B'),
(69,N'Alina Vega Flores',3,6,N'Diurno','A'),
(70,N'Bruno Flores Flores',3,6,N'Diurno','B'),
(71,N'Carla Torres Torres',3,6,N'Nocturno','A'),
(72,N'Diego Ramos Torres',3,6,N'Nocturno','B'),
(73,N'Elisa Rojas Torres',4,1,N'Diurno','A'),
(74,N'Felipe Huamán Torres',4,1,N'Diurno','B'),
(75,N'Gabriela Vera Torres',4,1,N'Nocturno','A'),
(76,N'Hugo Reyes Torres',4,1,N'Nocturno','B'),
(77,N'Inés Salcedo Torres',4,2,N'Diurno','A'),
(78,N'Julián Rivas Ramos',4,2,N'Diurno','B'),
(79,N'Kiara León Ramos',4,2,N'Nocturno','A'),
(80,N'Luis Calderón Ramos',4,2,N'Nocturno','B'),
(81,N'Mara Quispe Ramos',4,3,N'Diurno','A'),
(82,N'Nicolás Medina Ramos',4,3,N'Diurno','B'),
(83,N'Olivia Soto Ramos',4,3,N'Nocturno','A'),
(84,N'Pablo Paredes Ramos',4,3,N'Nocturno','B'),
(85,N'Raquel Luna Rojas',4,4,N'Diurno','A'),
(86,N'Alina Chávez Rojas',4,4,N'Diurno','B'),
(87,N'Bruno Díaz Rojas',4,4,N'Nocturno','A'),
(88,N'Carla Vega Rojas',4,4,N'Nocturno','B'),
(89,N'Diego Flores Rojas',4,5,N'Diurno','A'),
(90,N'Elisa Torres Rojas',4,5,N'Diurno','B'),
(91,N'Felipe Ramos Rojas',4,5,N'Nocturno','A'),
(92,N'Gabriela Rojas Huamán',4,5,N'Nocturno','B'),
(93,N'Hugo Huamán Huamán',4,6,N'Diurno','A'),
(94,N'Inés Vera Huamán',4,6,N'Diurno','B'),
(95,N'Julián Reyes Huamán',4,6,N'Nocturno','A'),
(96,N'Kiara Salcedo Huamán',4,6,N'Nocturno','B');
INSERT Usuarios(Login,Nombre,Rol,Clave,CambiarClave,Activo)
 SELECT CONCAT('demo.grupo.',g.N),g.Nombre,'Alumno',u.Clave,1,1 FROM @Grupo g CROSS JOIN Usuarios u
 WHERE u.Login='alumno' AND NOT EXISTS(SELECT 1 FROM Usuarios WHERE Login=CONCAT('demo.grupo.',g.N));
INSERT Estudiantes(UsuarioId,Dni,CarreraId,Ciclo,Seccion,Turno,Ingresante)
 SELECT u.Id,CONVERT(char(8),99000000+g.N),g.Carrera,g.Ciclo,g.Seccion,g.Turno,
 CASE WHEN g.Ciclo=1 AND g.Carrera<>4 THEN 1 ELSE 0 END FROM @Grupo g JOIN Usuarios u ON u.Login=CONCAT('demo.grupo.',g.N)
 WHERE NOT EXISTS(SELECT 1 FROM Estudiantes e WHERE e.UsuarioId=u.Id);
INSERT Periodos(Nombre,Inicio,Fin,Activo,Tarifa)
 SELECT p.Nombre,p.Inicio,p.Fin,0,200 FROM (VALUES(N'Aula 2024-II',CONVERT(date,'20240801'),CONVERT(date,'20241220')),
 (N'Aula 2025-II',CONVERT(date,'20250801'),CONVERT(date,'20251220')))p(Nombre,Inicio,Fin)
 WHERE NOT EXISTS(SELECT 1 FROM Periodos x WHERE x.Nombre=p.Nombre);
INSERT Expedientes(EstudianteId,PeriodoId,CarreraId,Ciclo,Seccion,Turno,Tipo,Estado,Monto,PagoValidado,AcademicaCompleta,Referencia,Confirmado,Creado)
 SELECT e.Id,p.Id,g.Carrera,CASE WHEN g.Ciclo>=3 AND YEAR(p.Inicio)=2024 THEN g.Ciclo-2 ELSE g.Ciclo END,g.Seccion,g.Turno,
 N'Ratificación',N'Matriculado',200,1,1,CONCAT('AULA-',YEAR(p.Inicio),'-',g.N),DATEADD(day,1,p.Inicio),p.Inicio
 FROM @Grupo g JOIN Usuarios u ON u.Login=CONCAT('demo.grupo.',g.N) JOIN Estudiantes e ON e.UsuarioId=u.Id
 CROSS JOIN Periodos p WHERE p.Nombre IN (N'Aula 2024-II',N'Aula 2025-II') AND g.Ciclo>=3
 AND NOT EXISTS(SELECT 1 FROM Expedientes x WHERE x.EstudianteId=e.Id AND x.PeriodoId=p.Id);
INSERT Selecciones(ExpedienteId,UnidadId,Nombre,Creditos)
 SELECT x.Id,ud.Id,ud.Nombre,ud.Creditos FROM Expedientes x JOIN Periodos p ON p.Id=x.PeriodoId JOIN Unidades ud ON ud.CarreraId=x.CarreraId AND ud.Ciclo=x.Ciclo
 WHERE p.Nombre IN (N'Aula 2024-II',N'Aula 2025-II') AND x.Referencia LIKE 'AULA-%' AND NOT EXISTS(SELECT 1 FROM Selecciones s WHERE s.ExpedienteId=x.Id AND s.UnidadId=ud.Id);
COMMIT;
SELECT p.Nombre,COUNT(x.Id) Expedientes FROM Periodos p LEFT JOIN Expedientes x ON x.PeriodoId=p.Id GROUP BY p.Nombre;
GO
