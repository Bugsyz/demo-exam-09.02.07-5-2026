-- создаем базу данных
CREATE DATABASE MolkombinatPolesie COLLATE Cyrillic_General_CI_AS;
GO
USE MolkombinatPolesie;
GO

-- справочники
CREATE TABLE ЕдиницыИзмерения (
    КодЕдиницы INT IDENTITY PRIMARY KEY,
    Наименование NVARCHAR(20) NOT NULL UNIQUE
);

CREATE TABLE Организации (
    КодОрганизации INT IDENTITY PRIMARY KEY,
    Наименование NVARCHAR(200) NOT NULL UNIQUE
);

CREATE TABLE Заказчики (
    КодЗаказчика CHAR(9) PRIMARY KEY,
    Наименование NVARCHAR(200) NOT NULL,
    ИНН VARCHAR(12) NULL,
    Адрес NVARCHAR(300) NOT NULL,
    Телефон VARCHAR(20) NOT NULL,
    Продавец BIT NOT NULL DEFAULT 0,
    Покупатель BIT NOT NULL DEFAULT 0
);

CREATE TABLE Материалы (
    КодМатериала INT IDENTITY PRIMARY KEY,
    Артикул NVARCHAR(20) NULL,
    Наименование NVARCHAR(200) NOT NULL UNIQUE,
    КодЕдиницы INT NOT NULL REFERENCES ЕдиницыИзмерения(КодЕдиницы),
    Цена DECIMAL(10,2) NOT NULL CHECK (Цена >= 0)
);

CREATE TABLE Продукция (
    КодПродукции INT IDENTITY PRIMARY KEY,
    Артикул NVARCHAR(20) NULL,
    Наименование NVARCHAR(200) NOT NULL UNIQUE,
    КодЕдиницы INT NOT NULL REFERENCES ЕдиницыИзмерения(КодЕдиницы),
    Цена DECIMAL(10,2) NOT NULL CHECK (Цена >= 0)
);

-- спецификация: из чего делается продукция (одна на продукцию)
CREATE TABLE Спецификации (
    КодСпецификации INT IDENTITY PRIMARY KEY,
    Наименование NVARCHAR(200) NOT NULL,
    КодПродукции INT NOT NULL UNIQUE REFERENCES Продукция(КодПродукции),
    КодОрганизации INT NOT NULL REFERENCES Организации(КодОрганизации),
    Количество DECIMAL(10,3) NOT NULL CHECK (Количество > 0)
);

CREATE TABLE СоставСпецификации (
    КодСпецификации INT NOT NULL REFERENCES Спецификации(КодСпецификации) ON DELETE CASCADE,
    КодМатериала INT NOT NULL REFERENCES Материалы(КодМатериала),
    НормаРасхода DECIMAL(10,3) NOT NULL CHECK (НормаРасхода > 0),
    PRIMARY KEY (КодСпецификации, КодМатериала)
);

-- заказы покупателей
CREATE TABLE Заказы (
    КодЗаказа INT IDENTITY PRIMARY KEY,
    Номер INT NOT NULL UNIQUE,
    Дата DATE NOT NULL,
    КодЗаказчика CHAR(9) NOT NULL REFERENCES Заказчики(КодЗаказчика),
    КодОрганизации INT NOT NULL REFERENCES Организации(КодОрганизации)
);

-- цена хранится в заказе, т.к. в прайсе она может измениться
CREATE TABLE СоставЗаказа (
    КодЗаказа INT NOT NULL REFERENCES Заказы(КодЗаказа) ON DELETE CASCADE,
    КодПродукции INT NOT NULL REFERENCES Продукция(КодПродукции),
    Количество DECIMAL(10,3) NOT NULL CHECK (Количество > 0),
    Цена DECIMAL(10,2) NOT NULL CHECK (Цена >= 0),
    PRIMARY KEY (КодЗаказа, КодПродукции)
);

-- производство
CREATE TABLE Производство (
    КодПроизводства INT IDENTITY PRIMARY KEY,
    Номер INT NOT NULL UNIQUE,
    Дата DATE NOT NULL
);

CREATE TABLE ПроизводствоПродукция (
    КодПроизводства INT NOT NULL REFERENCES Производство(КодПроизводства) ON DELETE CASCADE,
    КодПродукции INT NOT NULL REFERENCES Продукция(КодПродукции),
    Количество DECIMAL(10,3) NOT NULL CHECK (Количество > 0),
    PRIMARY KEY (КодПроизводства, КодПродукции)
);

CREATE TABLE ПроизводствоМатериалы (
    КодПроизводства INT NOT NULL REFERENCES Производство(КодПроизводства) ON DELETE CASCADE,
    КодМатериала INT NOT NULL REFERENCES Материалы(КодМатериала),
    Количество DECIMAL(10,3) NOT NULL CHECK (Количество > 0),
    PRIMARY KEY (КодПроизводства, КодМатериала)
);

-- пользователи приложения
CREATE TABLE Роли (
    КодРоли INT IDENTITY PRIMARY KEY,
    Наименование NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Пользователи (
    КодПользователя INT IDENTITY PRIMARY KEY,
    Логин NVARCHAR(50) NOT NULL UNIQUE,
    Пароль VARBINARY(32) NOT NULL, -- хеш пароля
    КодРоли INT NOT NULL REFERENCES Роли(КодРоли),
    Заблокирован BIT NOT NULL DEFAULT 0,
    НеудачныеПопытки INT NOT NULL DEFAULT 0
);
GO
