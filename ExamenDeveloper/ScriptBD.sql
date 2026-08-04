CREATE TABLE Producto (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(150) NOT NULL,
    Precio DECIMAL(18,2) NOT NULL,
    Stock INT NOT NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT(GETDATE())
);
GO

CREATE PROCEDURE sp_Producto_Create
    @Nombre NVARCHAR(150),
    @Precio DECIMAL(18,2),
    @Stock INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Producto (Nombre, Precio, Stock, FechaRegistro)
    VALUES (@Nombre, @Precio, @Stock, GETDATE());

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO

CREATE PROCEDURE sp_Producto_Update
    @Id INT,
    @Nombre NVARCHAR(150),
    @Precio DECIMAL(18,2),
    @Stock INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Producto
    SET Nombre = @Nombre,
        Precio = @Precio,
        Stock = @Stock
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS RowsAffected;
END
GO

CREATE PROCEDURE sp_Producto_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, Precio, Stock, FechaRegistro
    FROM Producto
    ORDER BY Id DESC;
END
GO

CREATE PROCEDURE sp_Producto_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, Precio, Stock, FechaRegistro
    FROM Producto
    WHERE Id = @Id;
END
GO

CREATE PROCEDURE sp_Producto_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Producto
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS RowsAffected;
END
GO


