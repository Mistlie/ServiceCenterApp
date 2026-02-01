CREATE DATABASE ServiceCenter;
GO

USE ServiceCenter;
GO

CREATE TABLE Потребитель (
    ID_Потребителя INT PRIMARY KEY IDENTITY,
	Логин VARCHAR(50) UNIQUE,
    ФИО VARCHAR(100) NOT NULL CHECK (ФИО NOT LIKE '%[^A-Za-zА-Яа-я- ]%'),
    Электронная_почта VARCHAR(100) NOT NULL UNIQUE CHECK (Электронная_почта LIKE '%@%.%'),
    Номер_телефона VARCHAR(11) CHECK (Номер_телефона NOT LIKE '%[^0-9]%')
);

CREATE TABLE Устройство (
    ID_Устройства INT PRIMARY KEY IDENTITY,
    Тип_устройства VARCHAR(100) NOT NULL,
    Тип_поломки VARCHAR(200) NOT NULL,
    Срок_эксплуатации INT NOT NULL CHECK (Срок_эксплуатации >= 0),
    Условия_гарантии VARCHAR(200)
);

CREATE TABLE Заявка (
    ID_Заявки INT PRIMARY KEY IDENTITY,
    ID_Потребителя INT NOT NULL,
    ID_Устройства INT NOT NULL,
    Статус VARCHAR(50) NOT NULL,
    FOREIGN KEY (ID_Потребителя) REFERENCES Потребитель(ID_Потребителя),
    FOREIGN KEY (ID_Устройства) REFERENCES Устройство(ID_Устройства)
);

CREATE TABLE Сотрудник (
    ID_Сотрудника INT PRIMARY KEY IDENTITY,
	Логин VARCHAR(50) UNIQUE,
    ФИО VARCHAR(100) NOT NULL CHECK (ФИО NOT LIKE '%[^A-Za-zА-Яа-я- ]%'),
    Должность VARCHAR(100) NOT NULL,
    Серия_паспорта VARCHAR(4) NOT NULL,
    Номер_паспорта VARCHAR(6) NOT NULL CHECK (Номер_паспорта NOT LIKE '%[^0-9]%'),
    Номер_телефона VARCHAR(11) NOT NULL CHECK (Номер_телефона NOT LIKE '%[^0-9]%'),
    UNIQUE (Серия_паспорта, Номер_паспорта)
);

CREATE TABLE Отчёт (
    ID_Отчёта INT PRIMARY KEY IDENTITY,
    ID_Заявки INT NOT NULL,
    ID_Сотрудника INT NOT NULL,
    Вид_ремонта VARCHAR(100) NOT NULL,
    Стоимость_ремонта INT NOT NULL CHECK (Стоимость_ремонта >= 0),
    Проделанная_работа VARCHAR(500) NOT NULL,
    FOREIGN KEY (ID_Заявки) REFERENCES Заявка(ID_Заявки),
    FOREIGN KEY (ID_Сотрудника) REFERENCES Сотрудник(ID_Сотрудника)
);
