/*
USE Grupo11;
GO

USE MASTER
DROP DATABASE Grupo11
*/
-- Crear la base de datos
CREATE DATABASE Grupo11;
GO

-- Usar la base de datos recién creada
USE Grupo11;
GO

-- Crear la tabla Provincias
CREATE TABLE Provincias (
    idProvincia INT NOT NULL,
    Nombre_provincia VARCHAR(50) NOT NULL,
        Estado BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_idProvincia PRIMARY KEY (idProvincia),
    CONSTRAINT Uk_Nombre_provincia UNIQUE (Nombre_provincia)
);
GO

-- Crear la tabla Localidades
CREATE TABLE Localidades (
    idLocalidad INT NOT NULL,
    Nombre_Localidad VARCHAR(50) NOT NULL,
    idProvincia INT NOT NULL,
        Estado BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_idLocalidad PRIMARY KEY (idLocalidad),
    CONSTRAINT FK_Localidades_Provincias FOREIGN KEY (idProvincia) REFERENCES Provincias(idProvincia),
    CONSTRAINT Uk_Nombre_Localidad UNIQUE (Nombre_Localidad, idProvincia)
);
GO

-- Crear la tabla Especialidades
CREATE TABLE Especialidades (
    idEspecialidad INT IDENTITY(1,1) NOT NULL,
    Descripcion_especialidad VARCHAR(50) NOT NULL,
        Estado BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_idEspecialidad PRIMARY KEY (idEspecialidad),
    CONSTRAINT Uk_Descripcion_especialidad UNIQUE (Descripcion_especialidad)
);
GO

-- Crear la tabla Enfermedades
/*
CREATE TABLE Enfermedades (
        idEnfermedad INT IDENTITY(1,1) NOT NULL,
        NombreEnfermedad VARCHAR(50) NOT NULL,
        Estado BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_idEnfermedad PRIMARY KEY (idEnfermedad)
);
GO
*/

-- Crear la tabla pacientes
CREATE TABLE pacientes (
    dni CHAR(8) NOT NULL,
    nombre VARCHAR(50) NOT NULL,
    apellido VARCHAR(50) NOT NULL,
    sexo CHAR(1) NOT NULL,
    nacionalidad VARCHAR(50) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    direccion VARCHAR(100) NOT NULL,
    idLocalidad INT NOT NULL,
    idProvincia INT NOT NULL,
    correo_electronico VARCHAR(100) NOT NULL,
    telefono VARCHAR(15) NOT NULL,
    usuario VARCHAR(50) NOT NULL,
    contrasena VARCHAR(50) NOT NULL,
        --idEnfermedad INT NOT NULL,
        Estado BIT NOT NULL DEFAULT 1,


    CONSTRAINT PK_dni_pacientes PRIMARY KEY (dni),
    CONSTRAINT FK_pacientes_Localidades FOREIGN KEY (idLocalidad) REFERENCES Localidades(idLocalidad),
    CONSTRAINT FK_pacientes_Provincias FOREIGN KEY (idProvincia) REFERENCES Provincias(idProvincia),
   -- CONSTRAINT FK_pacientes_Enfermedades FOREIGN KEY (idEnfermedad) REFERENCES Enfermedades(idEnfermedad)
);
GO


-- Crear la tabla medicos
CREATE TABLE medicos (
    idMedicos INT IDENTITY(1,1) NOT NULL,
    legajo CHAR(4) NOT NULL,
    dni CHAR(8) NOT NULL UNIQUE,
    nombre VARCHAR(50) NOT NULL,
    apellido VARCHAR(50) NOT NULL,
    sexo CHAR(1) NOT NULL,
    nacionalidad VARCHAR(50) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    direccion VARCHAR(100) NOT NULL,
    idLocalidad INT NOT NULL,
    idProvincia INT NOT NULL,
    correo_electronico VARCHAR(100) NOT NULL,
    telefono VARCHAR(15) NOT NULL,
    idEspecialidad INT NOT NULL,
    dias_atencion VARCHAR(100) NOT NULL,
    horario_inicio INT NOT NULL,
	horario_fin INT NOT NULL,
    usuario VARCHAR(50) NOT NULL,
    contrasena VARCHAR(50) NOT NULL,
    Estado BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_legajo_medicos PRIMARY KEY (legajo),
    CONSTRAINT FK_medicos_Localidades FOREIGN KEY (idLocalidad) REFERENCES Localidades(idLocalidad),
    CONSTRAINT FK_medicos_Provincias FOREIGN KEY (idProvincia) REFERENCES Provincias(idProvincia),
    CONSTRAINT FK_medicos_Especialidades FOREIGN KEY (idEspecialidad) REFERENCES Especialidades(idEspecialidad)
);
GO



--SELECT * FROM medicos

-- Crear la tabla turnos
CREATE TABLE turnos (
    idTurno INT IDENTITY(1,1) NOT NULL,
    especialidad VARCHAR(50) NOT NULL,
    medico_legajo CHAR(4) NOT NULL,
    dia DATE NOT NULL,
    horario INT NOT NULL,
    paciente_dni CHAR(8) NOT NULL,
        Atendido BIT NOT NULL DEFAULT 1,

    CONSTRAINT PK_turnos PRIMARY KEY (idTurno),
    CONSTRAINT FK_turnos_medico_legajo FOREIGN KEY (medico_legajo) REFERENCES medicos(legajo),
    CONSTRAINT FK_turnos_paciente_dni FOREIGN KEY (paciente_dni) REFERENCES pacientes(dni)
);
GO



ALTER TABLE Turnos ADD observacion VARCHAR(500) NULL;
GO

-- Crear la tabla administradores
CREATE TABLE administradores (
    dni VARCHAR(8) NOT NULL,
    nombre VARCHAR(50) NOT NULL,
    apellido VARCHAR(50) NOT NULL,
    sexo CHAR(1) NOT NULL,
    nacionalidad VARCHAR(50) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    direccion VARCHAR(100) NOT NULL,
    idLocalidad INT NOT NULL,
    idProvincia INT NOT NULL,
    correo_electronico VARCHAR(100) NOT NULL,
    telefono VARCHAR(15) NOT NULL,
    usuario VARCHAR(50) NOT NULL,
    contrasena VARCHAR(50) NOT NULL,
    Estado BIT NOT NULL DEFAULT 1,


    CONSTRAINT PK_dni_administradores PRIMARY KEY (dni),
    CONSTRAINT FK_administradores_Localidades FOREIGN KEY (idLocalidad) REFERENCES Localidades(idLocalidad),
    CONSTRAINT FK_administradores_Provincias FOREIGN KEY (idProvincia) REFERENCES Provincias(idProvincia)
);
GO



-- Crear la tabla EspecialidadySusEnfermedades
/*
CREATE TABLE EspecialidadySusEnfermedades (
        idEspecialidadyEnfermedad INT IDENTITY(1,1) NOT NULL,
        idEnfermedad INT NOT NULL,
        idEspecialidad INT NOT NULL,
        idMedicos INT NOT NULL,
        Estado BIT NOT NULL DEFAULT 1,

        CONSTRAINT PK_idEspecialidadyEnfermedad PRIMARY KEY (idEspecialidadyEnfermedad),
    CONSTRAINT FK_EspecialidadyEnfermedad_Enfermedades FOREIGN KEY (idEnfermedad) REFERENCES Enfermedades(idEnfermedad),
    CONSTRAINT FK_EspecialidadyEnfermedad_Especialidades FOREIGN KEY (idEspecialidad) REFERENCES Especialidades(idEspecialidad)
);
GO
*/
/*
ALTER TABLE EspecialidadySusEnfermedades
ADD CONSTRAINT FK_EspecialidadyEnfermedad_Medicos FOREIGN KEY (legajo) REFERENCES medicos(legajo)
*/

-- Crear la tabla Medicamentos
/*
CREATE TABLE Medicamentos (
  idMedicamento INT IDENTITY(1,1) NOT NULL,
  nombre VARCHAR(50) NOT NULL UNIQUE,
  precio FLOAT NOT NULL,
  stock INT NOT NULL,
  estado BIT NOT NULL DEFAULT 1,
  CONSTRAINT PK_idMedicamento PRIMARY KEY (idMedicamento)
);
GO
*/
--SELECT * FROM Medicamentos

-- Insertar datos en la tabla Provincias
INSERT INTO Provincias (idProvincia, Nombre_provincia)
SELECT 1, 'Buenos Aires' UNION
SELECT 2, 'Entre Rios' UNION
SELECT 3, 'Santa Fe' UNION
SELECT 4, 'Córdoba' UNION
SELECT 5, 'Mendoza' UNION
SELECT 6, 'San Juan' UNION
SELECT 7, 'San Luis' UNION
SELECT 8, 'La Pampa' UNION
SELECT 9, 'Neuquén' UNION
SELECT 10, 'Río Negro' UNION
SELECT 11, 'Chubut' UNION
SELECT 12, 'Santa Cruz' UNION
SELECT 13, 'Tierra del Fuego' UNION
SELECT 14, 'Misiones' UNION
SELECT 15, 'Corrientes';
GO

-- Insertar datos en la tabla Localidades
INSERT INTO Localidades (idLocalidad, Nombre_Localidad, idProvincia)
SELECT 1, 'Campana', 1 UNION
SELECT 2, 'Pacheco', 1 UNION
SELECT 3, 'Retiro', 1 UNION
SELECT 4, 'San Isidro', 1 UNION
SELECT 5, 'Colon', 2 UNION
SELECT 6, 'Concordia', 2 UNION
SELECT 7, 'Gualeguay', 2 UNION
SELECT 8, 'Gualeguaychu', 2 UNION
SELECT 9, 'Arocena', 3 UNION
SELECT 10, 'Rafaela', 3 UNION
SELECT 11, 'Rosario', 3 UNION
SELECT 12, 'Tigre', 1 UNION
SELECT 13, 'Vicente López', 1 UNION
SELECT 14, 'Zárate', 1 UNION
SELECT 15, 'Paraná', 2 UNION
SELECT 16, 'Santa Fe', 3;
GO

-- Insertar datos en la tabla Especialidades

INSERT INTO Especialidades (Descripcion_especialidad)
SELECT 'Cardiología' UNION
SELECT 'Dermatología' UNION
SELECT 'Endocrinología' UNION
SELECT 'Gastroenterología' UNION
SELECT 'Geriatría' UNION
SELECT 'Hematología' UNION
SELECT 'Infectología' UNION
SELECT 'Nefrología' UNION
SELECT 'Neurología' UNION
SELECT 'Oncología' UNION
SELECT 'Pediatría' UNION
SELECT 'Psiquiatría' UNION
SELECT 'Reumatología' UNION
SELECT 'Traumatología' UNION
SELECT 'Urología';
GO
/*
-- Insertar datos en la tabla Enfermedades
INSERT INTO Enfermedades (NombreEnfermedad)
VALUES 
('Hipertensión'),
('Diabetes'),
('Asma'),
('Artritis'),
('Cáncer'),
('Insuficiencia renal'),
('Hepatitis'),
('Epilepsia'),
('Migraña'),
('Enfermedad cardíaca'),
('Alergia'),
('Gripe'),
('COVID-19'),
('Obesidad'),
('Anemia');
GO

-- Insertar datos en la tabla EspecialidadySusEnfermedades
INSERT INTO EspecialidadySusEnfermedades (idEnfermedad, idEspecialidad, idmedicos)
VALUES 
(1, 1, 1), -- Hipertensión - Cardiología
(2, 3, 2), -- Diabetes - Endocrinología
(3, 4, 3), -- Asma - Neumología
(4, 12, 3), -- Artritis - Reumatología
(5, 10, 1), -- Cáncer - Oncología
(6, 8, 7), -- Insuficiencia renal - Nefrología
(7, 7, 2), -- Hepatitis - Infectología
(8, 9, 2), -- Epilepsia - Neurología
(9, 13, 7), -- Migraña - Neurología
(10, 1, 3), -- Enfermedad cardíaca - Cardiología
(11, 2, 1), -- Alergia - Alergología
(12, 11, 5), -- Gripe - Medicina General
(13, 7, 2), -- COVID-19 - Infectología
(14, 5, 5), -- Obesidad - Medicina General
(15, 6, 1); -- Anemia - Hematología
GO
*/

-- Insertar datos en la tabla pacientes
INSERT INTO pacientes (dni, nombre, apellido, sexo, nacionalidad, fecha_nacimiento, direccion, idLocalidad, idProvincia, correo_electronico, telefono, usuario, contrasena)
SELECT '01123456', 'Juan', 'Pérez', 'M', 'Argentina', '1980-05-21', 'Calle Falsa 123', 1, 1, 'juan.perez@example.com', '123456789', 'juan.perez', 'pass001'  UNION
SELECT '02234567', 'María', 'Gómez', 'F', 'Argentina', '1985-07-15', 'Av. Siempreviva 742', 2, 1, 'maria.gomez@example.com', '987654321', 'maria.gomez', 'pass002'  UNION
SELECT '03345678', 'Carlos', 'Lopez', 'M', 'Argentina', '1992-01-30', 'Calle Falsa 3', 3, 1, 'carlos.lopez@example.com', '234567890', 'carlos.lopez', 'pass003'  UNION
SELECT '04456789', 'Laura', 'Fernandez', 'F', 'Argentina', '1988-06-12', 'Calle Falsa 4', 4, 2, 'laura.fernandez@example.com', '345678901', 'laura.fernandez', 'pass004' UNION
SELECT '05567890', 'Pedro', 'Martinez', 'M', 'Argentina', '1990-08-18', 'Calle Falsa 5', 5, 3, 'pedro.martinez@example.com', '456789012', 'pedro.martinez', 'pass005' UNION
SELECT '06678901', 'Sofía', 'Ramirez', 'F', 'Argentina', '1985-11-21', 'Calle Falsa 6', 6, 3, 'sofia.ramirez@example.com', '567890123', 'sofia.ramirez', 'pass006' UNION
SELECT '07789012', 'Gustavo', 'Gonzalez', 'M', 'Argentina', '1978-03-14', 'Calle Falsa 7', 7, 4, 'gustavo.gonzalez@example.com', '678901234', 'gustavo.gonzalez', 'pass007' UNION
SELECT '08890123', 'Valeria', 'Pérez', 'F', 'Argentina', '1994-12-10', 'Calle Falsa 8', 8, 4, 'valeria.perez@example.com', '789012345', 'valeria.perez', 'pass008' UNION
SELECT '09901234', 'Diego', 'Molina', 'M', 'Argentina', '1982-02-05', 'Calle Falsa 9', 9, 5, 'diego.molina@example.com', '890123456', 'diego.molina', 'pass009' UNION
SELECT '10012345', 'Natalia', 'Castro', 'F', 'Argentina', '1990-05-30', 'Calle Falsa 10', 10, 5, 'natalia.castro@example.com', '901234567', 'natalia.castro', 'pass010' UNION
SELECT '11123456', 'Luis', 'Salazar', 'M', 'Argentina', '1981-09-20', 'Calle Falsa 11', 11, 6, 'luis.salazar@example.com', '123123123', 'luis.salazar', 'pass011'  UNION
SELECT '12234567', 'Claudia', 'Hernandez', 'F', 'Argentina', '1993-07-14', 'Calle Falsa 12', 12, 6, 'claudia.hernandez@example.com', '234234234', 'claudia.hernandez', 'pass012' UNION
SELECT '13345678', 'Ricardo', 'Sánchez', 'M', 'Argentina', '1987-04-25', 'Calle Falsa 13', 13, 7, 'ricardo.sanchez@example.com', '345345345', 'ricardo.sanchez', 'pass013' UNION
SELECT '14456789', 'Gabriela', 'Romero', 'F', 'Argentina', '1989-10-11', 'Calle Falsa 14', 14, 7, 'gabriela.romero@example.com', '456456456', 'gabriela.romero', 'pass014' UNION
SELECT '15567890', 'Fernando', 'Ortiz', 'M', 'Argentina', '1986-06-18', 'Calle Falsa 15', 15, 8, 'fernando.ortiz@example.com', '567567567', 'fernando.ortiz', 'pass015';
GO
-- Insertar datos en la tabla medicos
INSERT INTO medicos (legajo, dni, nombre, apellido, sexo, nacionalidad, fecha_nacimiento, direccion, idLocalidad, idProvincia, correo_electronico, telefono, idEspecialidad, dias_atencion, horario_inicio , horario_fin, usuario, contrasena)
SELECT '0001', '01876543', 'Mario', 'Ponce', 'M', 'Argentina', '1975-03-15', 'Calle San José 101', 1, 1, 'mario.ponce@example.com', '123789456', 1, 'Lunes,Martes,Miercoles,Jueves,Viernes',8 , 14 , 'mario.ponce', 'pass123' UNION
SELECT '0002', '02876543', 'Ana', 'Suárez', 'F', 'Argentina', '1980-04-11', 'Calle Los Sauces 202', 2, 1, 'ana.suarez@example.com', '321456789', 2, 'Lunes,Martes,Miercoles,Jueves,Viernes',10, 16, 'ana.suarez', 'pass456' UNION
SELECT '0003', '03876543', 'Luis', 'Mendoza', 'M', 'Argentina', '1985-08-01', 'Calle Libertad 303', 3, 1, 'luis.mendoza@example.com', '456789321', 1, 'Lunes,Martes,Miercoles,Jueves', 9, 17, 'luis.mendoza', 'pass789' UNION
SELECT '0004', '04876543', 'Juliana', 'Moreno', 'F', 'Argentina', '1987-02-22', 'Calle Independencia 404', 4, 2, 'juliana.moreno@example.com', '321654987', 3, 'Martes,Miercoles,Jueves,Viernes,Sabado', 8,16 , 'juliana.moreno', 'pass321' UNION
SELECT '0005', '05876543', 'Diego', 'Hernandez', 'M', 'Argentina', '1990-11-12', 'Calle Tucumán 505', 5, 3, 'diego.hernandez@example.com', '654789123', 2, 'Lunes,Martes,Miercoles,Jueves,Viernes',9,15, 'diego.hernandez', 'pass654' UNION
SELECT '0006', '06876543', 'Sofía', 'Rojas', 'F', 'Argentina', '1982-03-04', 'Calle Salta 606', 6, 3, 'sofia.rojas@example.com', '789321456', 1, 'Lunes,Martes,Miercoles,Jueves,Viernes',8,14, 'sofia.rojas', 'pass987' UNION
SELECT '0007', '07876543', 'Ricardo', 'Díaz', 'M', 'Argentina', '1979-05-20', 'Calle Córdoba 707', 7, 4, 'ricardo.diaz@example.com', '123987456', 3, 'Martes,Miercoles,Jueves,Viernes,Sabado',10,16, 'ricardo.diaz', 'pass321' UNION
SELECT '0008', '08876543', 'Natalia', 'Gonzalez', 'F', 'Argentina', '1993-09-14', 'Calle Jujuy 808', 8, 4, 'natalia.gonzalez@example.com', '321789654', 2, 'Lunes,Martes,Miercoles,Jueves,Viernes',9,15, 'natalia.gonzalez', 'pass654' UNION
SELECT '0009', '09876543', 'Fernando', 'Cruz', 'M', 'Argentina', '1986-01-11', 'Calle Chaco 909', 9, 5, 'fernando.cruz@example.com', '654321987', 1, 'Lunes,Martes,Miercoles,Jueves',8,16, 'fernando.cruz', 'pass654' UNION
SELECT '0010', '10876543', 'Claudia', 'Lopez', 'F', 'Argentina', '1991-12-15', 'Calle Misiones 1001', 10, 5, 'claudia.lopez@example.com', '789456123', 3, 'Lunes,Martes,Miercoles,Jueves,Viernes',10,17, 'claudia.lopez', 'pass987' UNION
SELECT '0011', '11876543', 'Gustavo', 'Salazar', 'M', 'Argentina', '1978-04-02', 'Calle San Juan 1002', 11, 6, 'gustavo.salazar@example.com', '987654321', 2, 'Lunes,Miercoles,Jueves,Viernes',9,15, 'gustavo.salazar', 'pass321' UNION
SELECT '0012', '12876543', 'Laura', 'Castro', 'F', 'Argentina', '1983-08-19', 'Calle San Luis 1003', 12, 6, 'laura.castro@example.com', '123654789', 1, 'Martes,Miercoles,Viernes',10,16, 'laura.castro', 'pass654' UNION
SELECT '0013', '13876543', 'Pedro', 'Ramirez', 'M', 'Argentina', '1995-02-08', 'Calle Santiago 1004', 13, 7, 'pedro.ramirez@example.com', '456123789', 3, 'Lunes,Martes,Miercoles,Jueves',8,14, 'pedro.ramirez', 'pass987' UNION
SELECT '0014', '14876543', 'Gabriela', 'Gonzalez', 'F', 'Argentina', '1990-09-05', 'Calle Santa Fe 1005', 14, 7, 'gabriela.gonzalez@example.com', '789123654', 2, 'Martes,Miercoles,Jueves,Viernes',9,17, 'gabriela.gonzalez', 'pass321' UNION
SELECT '0015', '15876543', 'Ricardo', 'Martinez', 'M', 'Argentina', '1988-06-10', 'Calle Neuquén 1006', 15, 8, 'ricardo.martinez@example.com', '123987654', 1, 'Lunes,Martes,Miercoles,Jueves,Viernes',10,16, 'ricardo.martinez', 'pass654';
GO



-- Insertar datos en la tabla turnos
INSERT INTO turnos (especialidad, medico_legajo, dia, horario, paciente_dni)
SELECT 'Cardiología', '0001', '2023-11-01',9, '01123456' UNION
SELECT 'Dermatología', '0002', '2023-11-02',10, '02234567' UNION
SELECT 'Pediatría', '0003', '2023-11-03',11, '03345678' UNION
SELECT 'Ginecología', '0004', '2023-11-04',12, '04456789' UNION
SELECT 'Oftalmología', '0005', '2023-11-05',13, '05567890' UNION
SELECT 'Traumatología', '0006', '2023-11-06',14, '06678901' UNION
SELECT 'Neurología', '0007', '2023-11-07',15, '07789012' UNION
SELECT 'Psicología', '0008', '2023-11-08',16, '08890123' UNION
SELECT 'Endocrinología', '0009', '2023-11-09',17, '09901234' UNION
SELECT 'Oncología', '0010', '2023-11-10',18, '10012345' UNION
SELECT 'Urología', '0011', '2023-11-11',9, '11123456' UNION
SELECT 'Otorrinolaringología', '0012', '2023-11-12',10, '12234567' UNION
SELECT 'Infectología', '0013', '2023-11-13',11, '13345678' UNION
SELECT 'Gastroenterología', '0014', '2023-11-14',12, '14456789' UNION
SELECT 'Neumonología', '0015', '2023-11-15',13, '15567890';
GO

-- Insertar datos en la tabla administradores
INSERT INTO administradores (dni, nombre, apellido, sexo, nacionalidad, fecha_nacimiento, direccion, idLocalidad, idProvincia, correo_electronico, telefono, usuario, contrasena)
SELECT '01123456', 'Carlos', 'Martínez', 'M', 'Argentina', '1980-01-01', 'Calle Falsa 1', 1, 1, 'carlos.martinez@example.com', '123456789', 'carlos.martinez', 'pass011' UNION
SELECT '02234567', 'Laura', 'García', 'F', 'Argentina', '1985-02-14', 'Calle Falsa 2', 2, 1, 'laura.garcia@example.com', '987654321', 'laura.garcia', 'pass012' UNION
SELECT '03345678', 'Fernando', 'López', 'M', 'Argentina', '1990-03-21', 'Calle Falsa 3', 3, 2, 'fernando.lopez@example.com', '456789123', 'fernando.lopez', 'pass013' UNION
SELECT '04456789', 'Ana', 'Rodríguez', 'F', 'Argentina', '1982-04-10', 'Calle Falsa 4', 4, 2, 'ana.rodriguez@example.com', '321654987', 'ana.rodriguez', 'pass014' UNION
SELECT '05567890', 'Javier', 'Fernández', 'M', 'Argentina', '1978-05-15', 'Calle Falsa 5', 5, 3, 'javier.fernandez@example.com', '789456123', 'javier.fernandez', 'pass015' UNION
SELECT '06678901', 'Lucía', 'Hernández', 'F', 'Argentina', '1987-06-25', 'Calle Falsa 6', 6, 3, 'lucia.hernandez@example.com', '159753468', 'lucia.hernandez', 'pass016' UNION
SELECT '07789012', 'Diego', 'González', 'M', 'Argentina', '1983-07-30', 'Calle Falsa 7', 7, 4, 'diego.gonzalez@example.com', '753159486', 'diego.gonzalez', 'pass017' UNION
SELECT '08890123', 'Sofía', 'Ramírez', 'F', 'Argentina', '1986-08-18', 'Calle Falsa 8', 8, 4, 'sofia.ramirez@example.com', '951753258', 'sofia.ramirez', 'pass018' UNION
SELECT '09901234', 'Martín', 'Díaz', 'M', 'Argentina', '1991-09-05', 'Calle Falsa 9', 9, 5, 'martin.diaz@example.com', '258963147', 'martin.diaz', 'pass019' UNION
SELECT '10012345', 'Paula', 'Molina', 'F', 'Argentina', '1984-10-12', 'Calle Falsa 10', 10, 5, 'paula.molina@example.com', '369258147', 'paula.molina', 'pass020' UNION
SELECT '11123456', 'Roberto', 'Castro', 'M', 'Argentina', '1975-11-15', 'Calle Falsa 11', 11, 6, 'roberto.castro@example.com', '147258369', 'roberto.castro', 'pass021' UNION
SELECT '12234567', 'Mariana', 'Salazar', 'F', 'Argentina', '1992-12-20', 'Calle Falsa 12', 12, 6, 'mariana.salazar@example.com', '369147258', 'mariana.salazar', 'pass022' UNION
SELECT '13345678', 'Gustavo', 'Morales', 'M', 'Argentina', '1981-01-09', 'Calle Falsa 13', 13, 7, 'gustavo.morales@example.com', '852963741', 'gustavo.morales', 'pass023' UNION
SELECT '14456789', 'Claudia', 'Pérez', 'F', 'Argentina', '1989-02-14', 'Calle Falsa 14', 14, 7, 'claudia.perez@example.com', '741258963', 'claudia.perez', 'pass024' UNION
SELECT '15567890', 'Ricardo', 'Sánchez', 'M', 'Argentina', '1977-03-19', 'Calle Falsa 15', 15, 8, 'ricardo.sanchez@example.com', '159456789', 'ricardo.sanchez', 'pass025';
GO

/*
-- Insertar datos en la tabla Medicamentos utilizando SELECT y UNION
INSERT INTO Medicamentos (nombre, precio, stock)
SELECT 'Paracetamol', 5.50, 50 UNION
SELECT 'Ibuprofeno', 7.20, 50 UNION
SELECT 'Amoxicilina', 12.00, 50 UNION
SELECT 'Loratadina', 8.30, 50 UNION
SELECT 'Omeprazol', 10.50, 50 UNION
SELECT 'Metformina', 15.00, 50 UNION
SELECT 'Aspirina', 6.00, 50 UNION
SELECT 'Simvastatina', 20.00, 50 UNION
SELECT 'Losartan', 18.50, 50 UNION
SELECT 'Atorvastatina', 22.00, 50 UNION
SELECT 'Clopidogrel', 25.00, 50 UNION
SELECT 'Levotiroxina', 9.50, 50 UNION
SELECT 'Metoprolol', 14.00, 50 UNION
SELECT 'Furosemida', 11.00, 50 UNION
SELECT 'Captopril', 13.50, 50;
GO
*/

CREATE OR ALTER PROCEDURE[dbo].[spEliminarAdministrador]
(
@dni CHAR(8)
)
AS
DELETE administradores WHERE dni = @dni
RETURN
GO


GO
CREATE OR ALTER PROCEDURE[dbo].[spAgregarAdministrador]
(
@dni CHAR(8),
@nombre VARCHAR(50),
@apellido VARCHAR(50),
@sexo CHAR(1),
@nacionalidad VARCHAR(50),
@fecha_nacimiento DATE,
@direccion VARCHAR(100),
@idLocalidad INT,
@idProvincia INT,
@correo_electronico VARCHAR(100),
@telefono VARCHAR(15),
@usuario VARCHAR(50),
@contrasena VARCHAR(50)
)
AS
INSERT INTO administradores(dni,nombre,apellido,sexo,nacionalidad,fecha_nacimiento,direccion,idLocalidad,idProvincia,correo_electronico,telefono,usuario,contrasena) VALUES(@dni,@nombre,@apellido,@sexo,@nacionalidad,@fecha_nacimiento,@direccion,@idLocalidad,@idProvincia,@correo_electronico,@telefono,@usuario,@contrasena)
RETURN
GO



GO
CREATE OR ALTER PROCEDURE [dbo].[spEliminarPacientes]
(
    @dni CHAR(8) --cambie de DNI a VARCHAR
)
AS
DELETE FROM pacientes WHERE dni = @dni
RETURN
GO


GO
CREATE OR ALTER PROCEDURE [dbo].[spEliminarMedicos]
(
    @dni CHAR(8) --cambie de DNI a VARCHAR
)
AS
DELETE FROM medicos WHERE dni = @dni
RETURN
GO

CREATE OR ALTER PROCEDURE [dbo].[spmodificarMedico]
(
    @idMedicos INT,
    @legajo CHAR(4),
    @dni CHAR(8),
    @nombre VARCHAR(50),
    @apellido VARCHAR(50),
    @sexo CHAR(1),
    @nacionalidad VARCHAR(50),
    @fecha_nacimiento DATE,
    @direccion VARCHAR(100),
    @idLocalidad INT,
    @idProvincia INT,
    @correo_electronico VARCHAR(100),
    @telefono VARCHAR(15),
    @idEspecialidad INT,
    @dias_atencion VARCHAR(100),
    @horario_inicio INT,
	@horario_fin INT,
    @usuario VARCHAR(50),
    @contrasena VARCHAR(50),
    @estado BIT
)
AS
BEGIN
    UPDATE medicos
    SET legajo = @legajo,
        dni = @dni,
        nombre = @nombre,
        apellido = @apellido,
        sexo = @sexo,
        nacionalidad = @nacionalidad,
        fecha_nacimiento = @fecha_nacimiento,
        direccion = @direccion,
        idLocalidad = @idLocalidad,
        idProvincia = @idProvincia,
        correo_electronico = @correo_electronico,
        telefono = @telefono,
        idEspecialidad = @idEspecialidad,
        dias_atencion = @dias_atencion,
        horario_inicio = @horario_inicio,
		horario_fin = @horario_fin,
        usuario = @usuario,
        contrasena = @contrasena,
        estado = @estado
    WHERE idMedicos = @idMedicos;
END
GO

GO
CREATE OR ALTER PROCEDURE [dbo].[spAgregarPacientes]
(
    @dni CHAR(8),
    @nombre VARCHAR(50),
    @apellido VARCHAR(50),
    @sexo CHAR(1),
    @nacionalidad VARCHAR(50),
    @fecha_nacimiento DATE,
    @direccion VARCHAR(100),
    @idLocalidad INT,
    @idProvincia INT,
    @correo_electronico VARCHAR(100),
    @telefono VARCHAR(15),
	@usuario VARCHAR(50),
	@contrasena VARCHAR(50)
)
AS
INSERT INTO pacientes(dni, nombre, apellido, sexo, nacionalidad, fecha_nacimiento, direccion, idLocalidad, idProvincia, correo_electronico, telefono, usuario, contrasena) 
VALUES(@dni, @nombre, @apellido, @sexo, @nacionalidad, @fecha_nacimiento, @direccion, @idLocalidad, @idProvincia, @correo_electronico, @telefono, @usuario, @contrasena)
RETURN
GO

CREATE OR ALTER PROCEDURE [dbo].[spmodificarPaciente]
(
	@dni CHAR(8),
    @nombre VARCHAR(50),
    @apellido VARCHAR(50)  ,
    @sexo CHAR(1)  ,
    @nacionalidad VARCHAR(50)  ,
    @fecha_nacimiento DATE  ,
    @direccion VARCHAR(100)  ,
    @idLocalidad INT  ,
    @idProvincia INT  ,
    @correo_electronico VARCHAR(100)  ,
    @telefono VARCHAR(15)  ,
    @usuario VARCHAR(50),
    @contrasena VARCHAR(50)  ,
    @Estado BIT
)
AS
BEGIN
    UPDATE pacientes
    SET dni = @dni,
        nombre = @nombre,
        apellido = @apellido,
        sexo = @sexo,
        nacionalidad = @nacionalidad,
        fecha_nacimiento = @fecha_nacimiento,
        direccion = @direccion,
        idLocalidad = @idLocalidad,
        idProvincia = @idProvincia,
        correo_electronico = @correo_electronico,
        telefono = @telefono,
        usuario = @usuario,
        contrasena = @contrasena,
        estado = @estado
    WHERE dni = @dni;
END
GO

GO
CREATE OR ALTER PROCEDURE [dbo].[spAgregarMedicos]
(
    @dni CHAR(8),
    @nombre VARCHAR(50),
    @apellido VARCHAR(50),
    @sexo CHAR(1),
    @nacionalidad VARCHAR(50),
    @fecha_nacimiento DATE,
    @direccion VARCHAR(100),
    @idLocalidad INT,
    @idProvincia INT,
    @correo_electronico VARCHAR(100),
    @telefono VARCHAR(15),
    @idEspecialidad INT,
    @dias_atencion VARCHAR(50),
    @horario_inicio INT,
	@horario_fin INT,
	@legajo CHAR(4),
	@usuario VARCHAR(50),
	@contrasena VARCHAR(50)
)
AS
INSERT INTO medicos(dni, nombre, apellido, sexo, nacionalidad, fecha_nacimiento, direccion, idLocalidad, idProvincia, correo_electronico, telefono, idEspecialidad, dias_atencion, horario_inicio,horario_fin,legajo, usuario, contrasena) 
VALUES(@dni, @nombre, @apellido, @sexo, @nacionalidad, @fecha_nacimiento, @direccion, @idLocalidad, @idProvincia, @correo_electronico, @telefono, @idEspecialidad, @dias_atencion, @horario_inicio, @horario_fin,@legajo, @usuario, @contrasena)
RETURN
GO



CREATE OR ALTER PROCEDURE [dbo].[spPedirTurno]
(
@paciente_dni VARCHAR(8),
@dia DATE,
@descripcion_especialidad VARCHAR(50),
@legajo CHAR(4) NULL,
@horario INT NULL,
@atendido bit = 0,
@observacion VARCHAR (500)
)

AS
SET LANGUAGE Spanish;
DECLARE @fechas varchar(50) = DATENAME(WEEKDAY, @dia)

BEGIN
IF EXISTS (SELECT * FROM Medicos WHERE dias_atencion LIKE '%'+@fechas+'%' AND (@horario BETWEEN horario_inicio AND horario_fin) AND legajo = @legajo)
	IF NOT EXISTS (SELECT * FROM Turnos WHERE dia = @dia AND horario = @horario and medico_legajo = @legajo and Atendido = 1)  
		IF NOT EXISTS (SELECT * FROM Turnos)

	INSERT INTO turnos (paciente_dni ,especialidad ,medico_legajo,dia,horario,atendido,observacion)
    VALUES (@paciente_dni ,(SELECT Descripcion_especialidad FROM Especialidades Where idEspecialidad = @descripcion_especialidad ),@legajo,@dia,@horario,1,@observacion);

	ELSE
		insert into Turnos (paciente_dni ,especialidad ,medico_legajo,dia,horario,atendido,observacion)
			values (@paciente_dni ,(SELECT Descripcion_especialidad FROM Especialidades Where idEspecialidad = @descripcion_especialidad ) ,@legajo,@dia,@horario,1,@observacion)
ELSE

RETURN

END
GO



SELECT * FROM Medicos AS M
INNER JOIN ESPECIALIDADES AS E ON E.IDESPECIALIDAD = M.idEspecialidad Where M.Estado=1 AND E.Descripcion_Especialidad = 'Cardiología'
GO


/* para probar si funciona correctamente
SELECT * FROM turnos
*/

CREATE OR ALTER PROCEDURE [dbo].[spDarBajaLogica_Turnos]
(
        @idTurno INT
)
AS
BEGIN
    UPDATE turnos
    SET Atendido = 0
    WHERE idTurno = @idTurno;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[spmodificarTurnoPacienteDiayHorario]
(
    @idTurno INT,
        @dia DATE,
    @horario INT
)
AS
BEGIN
    UPDATE turnos
    SET dia = @dia,
        horario = @horario
    WHERE idTurno = @idTurno;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[spDarAltaLogica_Turnos]
(
    @idTurno INT
)
AS
BEGIN
    UPDATE turnos
    SET Atendido = 1
    WHERE idTurno = @idTurno;
END
GO
/*
CREATE OR ALTER PROCEDURE [dbo].[spDarAltaLogica_Medicamento]
(
@idMedicamento INT
)
AS
BEGIN
    UPDATE Medicamentos
    SET Estado = 'true'
    WHERE idMedicamento = @idMedicamento
END
GO

/* para probar si funciona correctamente
EXEC spDarAltaLogica_Medicamento @idMedicamento = 1
*/

CREATE OR ALTER PROCEDURE [dbo].[spmodificarMedicamentos]
(
    @idMedicamento INT,
	@nombre VARCHAR(50),
	@precio FLOAT,
	@stock INT
)
AS
BEGIN
    UPDATE Medicamentos
    SET nombre = @nombre,
        precio = @precio,
        stock = @stock
    WHERE idMedicamento = @idMedicamento;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[spDarBajaLogica_Medicamento]
(
@idMedicamento INT
)
AS
BEGIN
    UPDATE Medicamentos
    SET Estado = 'false'
    WHERE idMedicamento = @idMedicamento
END
GO

--EXEC spDarBajaLogica_Medicamento @idMedicamento = 1


CREATE OR ALTER PROCEDURE [dbo].[spAgregarMedicamentos]
(
 @nombre VARCHAR(50),
 @precio FLOAT,
 @stock INT
)
AS
BEGIN
    -- Verificar si el nombre ya existe
    IF NOT EXISTS (SELECT 1 FROM Medicamentos WHERE nombre = @nombre)
    BEGIN
        -- Insertar el nuevo medicamento si no existe
        INSERT INTO Medicamentos(nombre, precio, stock) 
        VALUES(@nombre, @precio, @stock)
    END
    ELSE
    BEGIN
        -- Seleccionar un mensaje indicando que el nombre ya existe
        SELECT 'El nombre ya existe en la tabla Medicamentos' AS [Mensaje de Error]
    END
END
GO

--EXEC spAgregarMedicamentos @nombre = 'pepe1s1',@precio = 10,@stock = 11

CREATE OR ALTER PROCEDURE spCargarStockMedicamentos
(
    @idMedicamento INT,
    @cantidad INT
)
AS
BEGIN
    -- Verificar si el medicamento existe
    IF EXISTS (SELECT 1 FROM Medicamentos WHERE idMedicamento = @idMedicamento)
    BEGIN
        -- Actualizar el stock del medicamento
        UPDATE Medicamentos
        SET stock = stock + @cantidad
        WHERE idMedicamento = @idMedicamento;
    END
    ELSE
    BEGIN
        -- Si el medicamento no existe, se puede manejar el error aquí
        PRINT 'El medicamento con el ID especificado no existe.';
    END
END;
GO

/*
