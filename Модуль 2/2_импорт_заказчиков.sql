USE MolkombinatPolesie;
GO

-- путь к файлу поменять на свой
-- колонка utf8 нужна, чтобы не сломались русские буквы
DECLARE @файл TABLE (Текст VARCHAR(MAX) COLLATE Latin1_General_100_CI_AS_SC_UTF8);
INSERT INTO @файл
SELECT BulkColumn
FROM OPENROWSET(BULK N'C:\Temp\Заказчики.json', SINGLE_BLOB) AS Данные;

DECLARE @json NVARCHAR(MAX) = (SELECT Текст FROM @файл);

-- пустой инн записываем как null
INSERT INTO Заказчики (КодЗаказчика, Наименование, ИНН, Адрес, Телефон, Продавец, Покупатель)
SELECT id, name, NULLIF(inn, ''), addres, phone, salesman, buyer
FROM OPENJSON(@json) WITH (
    id CHAR(9),
    name NVARCHAR(200),
    inn VARCHAR(12),
    addres NVARCHAR(300),
    phone VARCHAR(20),
    salesman BIT,
    buyer BIT
);

SELECT * FROM Заказчики;
GO
