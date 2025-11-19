-- Crear la base de datos
CREATE DATABASE Matricula;
GO

-- Usar la base de datos
USE Matricula;
GO

-- Crear la tabla Carrera
CREATE TABLE Carrera (
    codCarrera CHAR(10) PRIMARY KEY,
    nomCarrera VARCHAR(20)
);
GO

-- Crear la tabla Alumno
CREATE TABLE Alumno (
    codAlumno INT PRIMARY KEY,
    nomAlumno VARCHAR(20)
);
GO

-- Crear la tabla Curso
CREATE TABLE Curso (
    CodCurso CHAR(10) PRIMARY KEY,
    nomCurso VARCHAR(10)
);
GO

-- Crear la tabla Ficha
CREATE TABLE Ficha (
    NroFicha SMALLINT PRIMARY KEY,
    codCarrera CHAR(10),
    codAlumno INT,
    Fecha DATETIME,
    Modulo VARCHAR(20),
    Observaciones CHAR(18),
    FOREIGN KEY (codCarrera) REFERENCES Carrera(codCarrera),
    FOREIGN KEY (codAlumno) REFERENCES Alumno(codAlumno)
);
GO

-- Crear la tabla Detalle_Ficha
CREATE TABLE Detalle_Ficha (
    CodCurso CHAR(10),
    NroFicha SMALLINT,
    mesAcademico VARCHAR(20),
    PRIMARY KEY (CodCurso, NroFicha), -- Clave primaria compuesta
    FOREIGN KEY (CodCurso) REFERENCES Curso(CodCurso),
    FOREIGN KEY (NroFicha) REFERENCES Ficha(NroFicha)
);
GO
