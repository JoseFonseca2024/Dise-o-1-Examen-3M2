--Creación del login y user de la API
USE master;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.server_principals
    WHERE name = 'api_SistemaComercialContable'
)
   CREATE LOGIN api_SistemaComercialContable 
        WITH PASSWORD = 'SistemaComercialContable2026';
GO

USE SistemaComercialContable
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.database_principals
    WHERE name = 'api_SistemaComercialContable_user'
)
    CREATE USER api_SistemaComercialContable_user
        FOR LOGIN api_SistemaComercialContable;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.database_principals
    WHERE name = 'rol_capturista'
)
    CREATE ROLE rol_capturista;
GO

ALTER ROLE rol_capturista
ADD MEMBER api_SistemaComercialContable_user;
GO

-- Creación de roles
INSERT INTO Roles VALUES ('Administrador', 'Control Pleno'), ('Cajero', 'Gestion de registro'), ('Contador', 'Gestion contable')
SELECT * FROM Roles
GO

--Creación de tipo de cuentas
INSERT INTO TipoCuenta VALUES ('Activo'), ('Pasivo'), ('Capital'), ('Ingreso'), ('Costos y Gastos')
select * from TipoCuenta
GO
-- Procedimiento Almacenado para registro incial
CREATE OR ALTER PROCEDURE sp_RegistrarInicial
(
    @NombreEmpresa VARCHAR(100), @RUC VARCHAR(20), @DireccionEmpresa VARCHAR(150) = NULL, @TelefonoEmpresa VARCHAR(20) = NULL,
    @NombreUsuario VARCHAR(50), @Email VARCHAR(100), @Clave NVARCHAR(256), -- Recibe texto plano
    @PrimerNombre VARCHAR(50), @SegundoNombre VARCHAR(50) = NULL, @PrimerApellido VARCHAR(50), @SegundoApellido VARCHAR(50) = NULL,
    @Cedula VARCHAR(25) = NULL, @TelefonoPerfil VARCHAR(20) = NULL, @DireccionPerfil VARCHAR(150) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Variables de control
    DECLARE @RolAdminID INT, @PadreID INT;
    DECLARE @TipoActivo INT, @TipoPasivo INT, @TipoCapital INT, @TipoIngreso INT, @TipoEgreso INT;

    -- 2. Generar Hash y Salt internamente
    DECLARE @SaltText VARCHAR(64) = CONCAT('SALT_', CAST(NEWID() AS VARCHAR(36)));
    DECLARE @Hash VARBINARY(256) = HASHBYTES('SHA2_256', @Clave + @SaltText);
    DECLARE @SaltBin VARBINARY(64) = CAST(@SaltText AS VARBINARY(64));

    -- 3. Obtener IDs dinámicamente
    SELECT @RolAdminID = RolID FROM Roles WHERE NombreRol = 'Administrador';
    
    SELECT @TipoActivo = TipoCuentaID FROM TipoCuenta WHERE NombreTipo LIKE '%Activo%';
    SELECT @TipoPasivo = TipoCuentaID FROM TipoCuenta WHERE NombreTipo LIKE '%Pasivo%';
    SELECT @TipoCapital = TipoCuentaID FROM TipoCuenta WHERE NombreTipo LIKE '%Capital%';
    SELECT @TipoIngreso = TipoCuentaID FROM TipoCuenta WHERE NombreTipo LIKE '%Ingreso%';
    SELECT @TipoEgreso = TipoCuentaID FROM TipoCuenta WHERE NombreTipo LIKE '%Costo%' OR NombreTipo LIKE '%Gasto%';

    -- Validación de semilla de datos
    IF @RolAdminID IS NULL OR @TipoActivo IS NULL
    BEGIN
        RAISERROR('Error: No se encontraron los Roles o Tipos de Cuenta base.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 4. Validar duplicidad de Empresa
        IF EXISTS (SELECT 1 FROM Empresas WHERE RUC = @RUC)
        BEGIN
            RAISERROR('El RUC ya existe.', 16, 1);
            ROLLBACK TRANSACTION; RETURN;
        END
		-- 4.1 Validar duplicidad de Usuario
		IF EXISTS (SELECT 1 FROM Usuarios WHERE NombreUsuario = @NombreUsuario)
        BEGIN
            RAISERROR('El nombre de usuario ya está en uso. Por favor elija otro.', 16, 1);
        END

        -- Validar Email 
        IF EXISTS (SELECT 1 FROM Usuarios WHERE Email = @Email)
        BEGIN
            RAISERROR('El correo electrónico ya está registrado con otra cuenta.', 16, 1);
        END

        -- 5. Insertar Empresa
        INSERT INTO Empresas (NombreEmpresa, RUC, Direccion, Telefono)
        VALUES (@NombreEmpresa, @RUC, @DireccionEmpresa, @TelefonoEmpresa);
        DECLARE @EmpresaID INT = SCOPE_IDENTITY();

        -- 6. Insertar Usuario (USANDO @Hash y @SaltBin corregidos)
        INSERT INTO Usuarios (EmpresaID, RolID, NombreUsuario, Email, Clave, Salt)
        VALUES (@EmpresaID, @RolAdminID, @NombreUsuario, @Email, @Hash, @SaltBin);
        DECLARE @UsuarioID INT = SCOPE_IDENTITY();

        -- 7. Insertar Perfil
        INSERT INTO Perfiles (UsuarioID, PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido, Cedula, Telefono, Direccion)
        VALUES (@UsuarioID, @PrimerNombre, @SegundoNombre, @PrimerApellido, @SegundoApellido, @Cedula, @TelefonoPerfil, @DireccionPerfil);

        -- 8. Generar Catálogo Base (Niveles 1 y 2)
        -- ACTIVOS
        INSERT INTO CatalogoCuentas (EmpresaID, CodigoCuenta, NombreCuenta, TipoCuentaID, CuentaPadreID, NivelCuenta, PermiteMovimiento)
        VALUES (@EmpresaID, '1', 'ACTIVOS', @TipoActivo, NULL, 1, 0);
        SET @PadreID = SCOPE_IDENTITY();
            INSERT INTO CatalogoCuentas (EmpresaID, CodigoCuenta, NombreCuenta, TipoCuentaID, CuentaPadreID, NivelCuenta, PermiteMovimiento)
            VALUES (@EmpresaID, '1.1', 'ACTIVOS CORRIENTES', @TipoActivo, @PadreID, 2, 0),
                   (@EmpresaID, '1.2', 'ACTIVOS FIJOS', @TipoActivo, @PadreID, 2, 0);

        -- PASIVOS
        INSERT INTO CatalogoCuentas (EmpresaID, CodigoCuenta, NombreCuenta, TipoCuentaID, CuentaPadreID, NivelCuenta, PermiteMovimiento)
        VALUES (@EmpresaID, '2', 'PASIVOS', @TipoPasivo, NULL, 1, 0);
        SET @PadreID = SCOPE_IDENTITY();
            INSERT INTO CatalogoCuentas (EmpresaID, CodigoCuenta, NombreCuenta, TipoCuentaID, CuentaPadreID, NivelCuenta, PermiteMovimiento)
            VALUES (@EmpresaID, '2.1', 'PASIVOS CORRIENTES', @TipoPasivo, @PadreID, 2, 0),
                   (@EmpresaID, '2.2', 'PASIVOS FIJOS', @TipoPasivo, @PadreID, 2, 0);

        -- CAPITAL
        INSERT INTO CatalogoCuentas (EmpresaID, CodigoCuenta, NombreCuenta, TipoCuentaID, CuentaPadreID, NivelCuenta, PermiteMovimiento)
        VALUES (@EmpresaID, '3', 'CAPITAL', @TipoCapital, NULL, 1, 0);

        -- INGRESOS
        INSERT INTO CatalogoCuentas (EmpresaID, CodigoCuenta, NombreCuenta, TipoCuentaID, CuentaPadreID, NivelCuenta, PermiteMovimiento)
        VALUES (@EmpresaID, '4', 'INGRESOS', @TipoIngreso, NULL, 1, 0);
        SET @PadreID = SCOPE_IDENTITY();
            INSERT INTO CatalogoCuentas (EmpresaID, CodigoCuenta, NombreCuenta, TipoCuentaID, CuentaPadreID, NivelCuenta, PermiteMovimiento)
            VALUES (@EmpresaID, '4.1', 'INGRESOS POR VENTA', @TipoIngreso, @PadreID, 2, 1);

        -- COSTOS Y GASTOS
        INSERT INTO CatalogoCuentas (EmpresaID, CodigoCuenta, NombreCuenta, TipoCuentaID, CuentaPadreID, NivelCuenta, PermiteMovimiento)
        VALUES (@EmpresaID, '5', 'COSTOS Y GASTOS', @TipoEgreso, NULL, 1, 0);
        SET @PadreID = SCOPE_IDENTITY();
            INSERT INTO CatalogoCuentas (EmpresaID, CodigoCuenta, NombreCuenta, TipoCuentaID, CuentaPadreID, NivelCuenta, PermiteMovimiento)
            VALUES (@EmpresaID, '5.1', 'COSTO DE LOS PRODUCTOS VENDIDOS', @TipoEgreso, @PadreID, 2, 1),
                   (@EmpresaID, '5.2', 'GASTOS DE VENTA', @TipoEgreso, @PadreID, 2, 1),
                   (@EmpresaID, '5.3', 'GASTOS ADMINISTRATIVOS', @TipoEgreso, @PadreID, 2, 1),
                   (@EmpresaID, '5.4', 'GASTOS FINANCIEROS', @TipoEgreso, @PadreID, 2, 1);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END;
GO

GRANT EXECUTE ON dbo.sp_RegistrarInicial TO api_SistemaComercialContable_user;
GO

--Procedimiento de login
CREATE OR ALTER PROCEDURE sp_LoginUsuario
(
    @User NVARCHAR(100), -- Puede ser Email o NombreUsuario
    @Pass NVARCHAR(256)
)
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Buscamos los datos del usuario
    DECLARE @UsuarioID INT, @SaltBin VARBINARY(64), @HashGuardado VARBINARY(256), @Estado BIT;

    SELECT 
        @UsuarioID = U.UsuarioID,
        @HashGuardado = U.Clave,
        @SaltBin = U.Salt,
        @Estado = U.Estado
    FROM Usuarios U
    WHERE U.Email = @User OR U.NombreUsuario = @User;

    -- 2. Validaciones básicas
    IF @UsuarioID IS NULL
    BEGIN
        RAISERROR('Usuario no encontrado.', 16, 1);
        RETURN;
    END

    IF @Estado = 0
    BEGIN
        RAISERROR('El usuario se encuentra inactivo.', 16, 1);
        RETURN;
    END

    -- 3. Convertimos el Salt binario de vuelta a texto para concatenar (como se hizo en el registro)
    DECLARE @SaltText VARCHAR(64) = CAST(@SaltBin AS VARCHAR(64));
    DECLARE @HashIntento VARBINARY(256) = HASHBYTES('SHA2_256', @Pass + @SaltText);

    -- 4. Comparamos
    IF @HashIntento = @HashGuardado
    BEGIN
        -- Si coincide, devolvemos los datos necesarios para el DTO y el Token
        SELECT 
            U.UsuarioID,
            U.NombreUsuario,
            R.NombreRol AS Rol,
            U.EmpresaID,
            U.Estado
        FROM Usuarios U
        INNER JOIN Roles R ON U.RolID = R.RolID
        WHERE U.UsuarioID = @UsuarioID;
    END
    ELSE
    BEGIN
        RAISERROR('Contraseña incorrecta.', 16, 1);
    END
END;
GO

GRANT EXECUTE ON dbo.sp_LoginUsuario TO api_SistemaComercialContable_user;
GO

-- Vista para obetner el perfil del usuario que inicio cesion

CREATE OR ALTER VIEW vw_Perfil_Del_Usuario
AS
SELECT PerfilID, UsuarioID, PrimerNombre, SegundoNombre,
       PrimerApellido, SegundoApellido, Cedula, Telefono, Direccion
FROM Perfiles;
GO 

GRANT SELECT ON vw_Perfil_Del_Usuario TO api_SistemaComercialContable_user;
GO

--Actualizar Perfil

CREATE PROCEDURE sp_ActualizarPerfilUsuario
    @UsuarioId INT,
    @PN VARCHAR(50),
    @SN VARCHAR(50),
    @PA VARCHAR(50),
    @SA VARCHAR(50),
    @Ced VARCHAR(20),
    @Tel VARCHAR(20),
    @Dir VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Perfiles
    SET PrimerNombre   = @PN,
        SegundoNombre  = @SN,
        PrimerApellido = @PA,
        SegundoApellido= @SA,
        Cedula         = @Ced,
        Telefono       = @Tel,
        Direccion      = @Dir
    WHERE UsuarioID    = @UsuarioId;
END;
GO

GRANT EXECUTE ON dbo.sp_ActualizarPerfilUsuario TO api_SistemaComercialContable_user;
GO

--Vista para obtener la empresa del que inicio sesion

CREATE OR ALTER VIEW vw_Datos_Empresa
AS
SELECT EmpresaID, NombreEmpresa, RUC, Direccion, Telefono, FechaCreacion
FROM Empresas;
GO

GRANT SELECT ON vw_Datos_Empresa TO api_SistemaComercialContable_user;
GO

-- Para actualizar datos de la empresa

CREATE OR ALTER PROCEDURE sp_ActualizarEmpresa
    @EmpresaId INT,
    @Nombre VARCHAR(100),
    @RUC VARCHAR(20),
    @Dir VARCHAR(150),
    @Tel VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Validar si el nuevo RUC ya lo tiene OTRA empresa
    IF EXISTS (SELECT 1 FROM Empresas WHERE RUC = @RUC AND EmpresaID <> @EmpresaId)
    BEGIN
        RAISERROR('El RUC ingresado ya pertenece a otra empresa registrada.', 16, 1);
        RETURN;
    END

    -- 2. Validar si el nuevo Nombre ya lo tiene OTRA empresa
    IF EXISTS (SELECT 1 FROM Empresas WHERE NombreEmpresa = @Nombre AND EmpresaID <> @EmpresaId)
    BEGIN
        RAISERROR('El nombre de empresa ya está en uso por otra entidad.', 16, 1);
        RETURN;
    END

    -- 3. Si pasa las validaciones, actualizar
    UPDATE Empresas
    SET NombreEmpresa = @Nombre,
        RUC = @RUC,
        Direccion = @Dir,
        Telefono = @Tel
    WHERE EmpresaID = @EmpresaId;

    -- Retornar filas afectadas para que el DAO sepa si tuvo éxito
    SELECT @@ROWCOUNT; 
END;
GO

GRANT EXECUTE ON dbo.sp_ActualizarEmpresa TO api_SistemaComercialContable_user;
GO

--  Vista para listar sucursales
CREATE OR ALTER VIEW vw_Sucursales_Activas
AS
SELECT SucursalID, EmpresaID, NombreSucursal, Direccion, Telefono, Estado
FROM Sucursales;
GO

GRANT SELECT ON vw_Sucursales_Activas TO api_SistemaComercialContable_user;
GO

-- SP para Insertar
CREATE OR ALTER PROCEDURE sp_InsertarSucursal
    @EmpresaId INT,
    @Nombre VARCHAR(100),
    @Dir VARCHAR(150),
    @Tel VARCHAR(20)
AS
BEGIN

    -- Validar si ya existe una sucursal con el mismo nombre en la empresa
    IF EXISTS (
        SELECT 1
        FROM Sucursales
        WHERE EmpresaID = @EmpresaId
          AND NombreSucursal = @Nombre
          AND Estado = 1
    )
    BEGIN
        RAISERROR('Ya existe una sucursal con ese nombre en la empresa.', 16, 1);
        RETURN;
    END;

    -- Validar si ya existe un registro idéntico (nombre, dirección y teléfono)
    IF EXISTS (
        SELECT 1
        FROM Sucursales
        WHERE EmpresaID = @EmpresaId
          AND NombreSucursal = @Nombre
          AND Direccion = @Dir
          AND Telefono = @Tel
          AND Estado = 1
    )
    BEGIN
        RAISERROR('El registro de sucursal ya existe con los mismos datos.', 16, 1);
        RETURN;
    END;

    -- Insertar nueva sucursal
    INSERT INTO Sucursales (EmpresaID, NombreSucursal, Direccion, Telefono, Estado)
    VALUES (@EmpresaId, @Nombre, @Dir, @Tel, 1);
END;
GO

GRANT EXECUTE ON dbo.sp_InsertarSucursal TO api_SistemaComercialContable_user;
GO

--SP para actualizar
CREATE OR ALTER PROCEDURE sp_ActualizarSucursal
    @SucursalId INT,
    @EmpresaId INT, -- Validar que pertenezca a la empresa
    @Nombre VARCHAR(100),
    @Dir VARCHAR(150),
    @Tel VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    -- Validar que la sucursal exista y pertenezca a la empresa
    IF NOT EXISTS (
        SELECT 1
        FROM Sucursales
        WHERE SucursalID = @SucursalId
          AND EmpresaID = @EmpresaId
          AND Estado = 1
    )
    BEGIN
        RAISERROR('La sucursal no existe o no pertenece a la empresa.', 16, 1);
        RETURN;
    END;

    -- Validar si ya existe otra sucursal con el mismo nombre en la empresa
    IF EXISTS (
        SELECT 1
        FROM Sucursales
        WHERE EmpresaID = @EmpresaId
          AND NombreSucursal = @Nombre
          AND Estado = 1
          AND SucursalID <> @SucursalId
    )
    BEGIN
        RAISERROR('Ya existe otra sucursal con ese nombre en la empresa.', 16, 1);
        RETURN;
    END;

    -- Validar si ya existe un registro idéntico (nombre, dirección y teléfono)
    IF EXISTS (
        SELECT 1
        FROM Sucursales
        WHERE EmpresaID = @EmpresaId
          AND NombreSucursal = @Nombre
          AND Direccion = @Dir
          AND Telefono = @Tel
          AND Estado = 1
          AND SucursalID <> @SucursalId
    )
    BEGIN
        RAISERROR('Ya existe otra sucursal con los mismos datos.', 16, 1);
        RETURN;
    END;

    -- Actualizar sucursal
    UPDATE Sucursales
    SET NombreSucursal = @Nombre,
        Direccion      = @Dir,
        Telefono       = @Tel
    WHERE SucursalID = @SucursalId
      AND EmpresaID  = @EmpresaId;
END;
GO

GRANT EXECUTE ON dbo.sp_ActualizarSucursal TO api_SistemaComercialContable_user;
GO

--SP para "Eliminar" Sucursal
CREATE OR ALTER PROCEDURE sp_CambiarEstadoSucursal
    @SucursalId INT,
    @EmpresaId INT,
    @NuevoEstado BIT
AS
BEGIN
    UPDATE Sucursales
    SET Estado = @NuevoEstado
    WHERE SucursalID = @SucursalId AND EmpresaID = @EmpresaId;
END;
GO

GRANT EXECUTE ON dbo.sp_CambiarEstadoSucursal TO api_SistemaComercialContable_user;
GO

--Vista para ver los productos pro emrpesa
CREATE OR ALTER VIEW vw_ProductosPorEmpresa
AS
SELECT p.*, c.EmpresaID
FROM Productos p
INNER JOIN Categorias c ON p.CategoriaID = c.CategoriaID
WHERE p.Estado = 1;
GO

GRANT SELECT ON vw_ProductosPorEmpresa TO api_SistemaComercialContable_user;
GO

--Registrar producto
CREATE OR ALTER PROCEDURE sp_InsertarProducto
    @CategoriaId INT,
    @EmpresaId INT,
    @Codigo VARCHAR(20),
    @Nombre VARCHAR(100),
    @Precio DECIMAL(10,2),
    @Imagen VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @CuentaInventarioID INT;
    DECLARE @CuentaActivoCorrienteID INT;
    DECLARE @NuevaCuentaProductoID INT;
    DECLARE @CodigoPadre VARCHAR(20);
    DECLARE @NuevoCodigoProducto VARCHAR(20);

    BEGIN TRANSACTION;
    BEGIN TRY
        -- 1. Validar duplicado de producto
        IF EXISTS (SELECT 1 FROM Productos WHERE CodigoProducto = @Codigo)
        BEGIN
            RAISERROR('El código de producto [%s] ya existe.', 16, 1, @Codigo);
            ROLLBACK; RETURN;
        END

        -- 2. BUSCAR LA CUENTA "INVENTARIOS" PARA ESTA EMPRESA
        SELECT @CuentaInventarioID = CuentaID, @CodigoPadre = CodigoCuenta 
        FROM CatalogoCuentas 
        WHERE NombreCuenta = 'INVENTARIOS' AND EmpresaID = @EmpresaId;

        -- 3. SI NO EXISTE "INVENTARIOS", DEBEMOS CREARLA BAJO "ACTIVOS CORRIENTES"
        IF @CuentaInventarioID IS NULL
        BEGIN
            -- Buscar el padre: "ACTIVOS CORRIENTES"
            SELECT @CuentaActivoCorrienteID = CuentaID 
            FROM CatalogoCuentas 
            WHERE NombreCuenta = 'ACTIVOS CORRIENTES' AND EmpresaID = @EmpresaId;

            IF @CuentaActivoCorrienteID IS NULL
            BEGIN
                RAISERROR('No se encontró la cuenta base "ACTIVOS CORRIENTES" para generar el inventario.', 16, 1);
                ROLLBACK; RETURN;
            END

            -- Crear la cuenta "INVENTARIOS" (Nivel 3)
            -- Asumimos código 1.1.01 o similar basado en el 1.1 de Activos Corrientes
            INSERT INTO CatalogoCuentas (EmpresaID, CodigoCuenta, NombreCuenta, TipoCuentaID, CuentaPadreID, NivelCuenta, PermiteMovimiento, Estado)
            SELECT @EmpresaId, '1.1.01', 'INVENTARIOS', TipoCuentaID, @CuentaActivoCorrienteID, 3, 0, 1
            FROM CatalogoCuentas WHERE CuentaID = @CuentaActivoCorrienteID;

            SET @CuentaInventarioID = SCOPE_IDENTITY();
            SET @CodigoPadre = '1.1.01';
        END

        -- 4. GENERAR CÓDIGO PARA LA SUBCUENTA DEL PRODUCTO (Nivel 4)
        DECLARE @Correlativo INT;
        SELECT @Correlativo = COUNT(*) + 1 FROM CatalogoCuentas WHERE CuentaPadreID = @CuentaInventarioID;
        
        SET @NuevoCodigoProducto = @CodigoPadre + '.' + RIGHT('000' + CAST(@Correlativo AS VARCHAR), 3);

        -- 5. CREAR LA SUBCUENTA CONTABLE DEL PRODUCTO
        INSERT INTO CatalogoCuentas (
            EmpresaID, CodigoCuenta, NombreCuenta, TipoCuentaID, 
            CuentaPadreID, NivelCuenta, PermiteMovimiento, Estado
        )
        SELECT 
            @EmpresaId, @NuevoCodigoProducto, @Nombre, TipoCuentaID,
            @CuentaInventarioID, 4, 1, 1
        FROM CatalogoCuentas WHERE CuentaID = @CuentaInventarioID;

        SET @NuevaCuentaProductoID = SCOPE_IDENTITY();

        -- 6. INSERTAR EL PRODUCTO FINAL
        INSERT INTO Productos (CategoriaID, CuentaID, CodigoProducto, NombreProducto, Precio, Estado, ImagenProducto)
        VALUES (@CategoriaId, @NuevaCuentaProductoID, @Codigo, @Nombre, @Precio, 1, @Imagen);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        DECLARE @Msg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@Msg, 16, 1);
    END CATCH
END;
GO

GRANT EXECUTE ON dbo.sp_InsertarProducto TO api_SistemaComercialContable_user;
GO

--Actualizar Producto
CREATE OR ALTER PROCEDURE sp_ActualizarProducto
    @ProductoId INT,
    @CategoriaId INT,
    @Codigo VARCHAR(20),
    @Nombre VARCHAR(100),
    @Precio DECIMAL(10,2),
    @Imagen VARCHAR(255) = NULL
AS
BEGIN

    UPDATE Productos 
    SET CategoriaID = @CategoriaId,
        CodigoProducto = @Codigo,
        NombreProducto = @Nombre,
        Precio = @Precio,
        ImagenProducto = @Imagen
    WHERE ProductoID = @ProductoId;
END
GO

GRANT EXECUTE ON dbo.sp_ActualizarProducto TO api_SistemaComercialContable_user;
GO

--vISTA DE CATEOGRIA POR EMPRESA
CREATE OR ALTER VIEW vw_CategoriasPorEmpresa
AS
SELECT CategoriaID, EmpresaID, NombreCategoria, Descripcion
FROM Categorias;
GO

GRANT SELECT ON vw_CategoriasPorEmpresa TO api_SistemaComercialContable_user;
GO

--Insertar categoria
CREATE OR ALTER PROCEDURE sp_InsertarCategoria
    @EmpresaId INT,
    @Nombre VARCHAR(80),
    @Descripcion VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT OFF;

    -- Validar duplicados por Empresa
    IF EXISTS (SELECT 1 FROM Categorias WHERE NombreCategoria = @Nombre AND EmpresaID = @EmpresaId)
    BEGIN
        RAISERROR('Ya existe una categoría con el nombre [%s] en esta empresa.', 16, 1, @Nombre);
        RETURN;
    END

    INSERT INTO Categorias (EmpresaID, NombreCategoria, Descripcion)
    VALUES (@EmpresaId, @Nombre, @Descripcion);
END;
GO

GRANT EXEC ON dbo.sp_InsertarCategoria TO api_SistemaComercialContable_user;
go
--Actualizar Categoria
CREATE OR ALTER PROCEDURE sp_ActualizarCategoria
    @CategoriaId INT,
    @Nombre VARCHAR(80),
    @Descripcion VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT OFF;

    -- Validar que el nombre no exista en la MISMA empresa (excepto para esta misma categoría)
    DECLARE @EmpresaId INT = (SELECT EmpresaId FROM Categorias WHERE CategoriaID = @CategoriaId);

    IF EXISTS (SELECT 1 FROM Categorias 
               WHERE NombreCategoria = @Nombre 
               AND EmpresaID = @EmpresaId 
               AND CategoriaID <> @CategoriaId)
    BEGIN
        RAISERROR('Ya existe otra categoría con ese nombre.', 16, 1);
        RETURN;
    END

    UPDATE Categorias
    SET NombreCategoria = @Nombre,
        Descripcion = @Descripcion
    WHERE CategoriaID = @CategoriaId;
END;
GO

GRANT EXEC ON dbo.sp_ActualizarCategoria TO api_SistemaComercialContable_user;
go

CREATE OR ALTER VIEW vw_CatalogoCuentasActivas
AS
SELECT CuentaID,
       EmpresaID,
       CodigoCuenta,
       NombreCuenta,
       TipoCuentaID,
       CuentaPadreID,
       NivelCuenta,
       PermiteMovimiento,
       Estado
FROM CatalogoCuentas
WHERE Estado = 1;
GO

GRANT SELECT ON vw_CatalogoCuentasActivas TO api_SistemaComercialContable_user;
go

--Crear cuenta

CREATE OR ALTER PROCEDURE sp_InsertarCatalogoCuenta
    @empId INT,
    @nom VARCHAR(100),
    @tipo INT,
    @padre INT = NULL,
    @mov BIT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NuevoCodigo VARCHAR(20);
    DECLARE @NuevoNivel INT;
    DECLARE @CodigoPadre VARCHAR(20);

    BEGIN TRY
        IF @padre IS NULL
        BEGIN
            -- Si es una cuenta raíz (Nivel 1), buscamos el siguiente número entero
            SELECT @NuevoCodigo = CAST(ISNULL(MAX(CAST(CodigoCuenta AS INT)), 0) + 1 AS VARCHAR)
            FROM CatalogoCuentas WHERE EmpresaID = @empId AND CuentaPadreID IS NULL;
            
            SET @NuevoNivel = 1;
        END
        ELSE
        BEGIN
            -- Obtener datos del padre
            SELECT @CodigoPadre = CodigoCuenta, @NuevoNivel = NivelCuenta + 1 
            FROM CatalogoCuentas WHERE CuentaID = @padre;

            -- Generar correlativo basado en el padre (ej. 1.01, 1.02...)
            -- Ajustamos el formato según tu preferencia (aquí usa 2 dígitos después del punto)
            SELECT @NuevoCodigo = @CodigoPadre + '.' + 
                   RIGHT('00' + CAST(ISNULL(COUNT(*), 0) + 1 AS VARCHAR), 2)
            FROM CatalogoCuentas WHERE CuentaPadreID = @padre;
        END

        -- Insertar con los datos calculados
        INSERT INTO CatalogoCuentas (EmpresaID, CodigoCuenta, NombreCuenta, TipoCuentaID, CuentaPadreID, NivelCuenta, PermiteMovimiento, Estado)
        VALUES (@empId, @NuevoCodigo, @nom, @tipo, @padre, @NuevoNivel, @mov, 1);

        SELECT SCOPE_IDENTITY() AS CuentaID;
    END TRY
    BEGIN CATCH
        THROW; -- Lanza el error para que C# lo capture
    END CATCH
END;

GRANT EXEC ON dbo.sp_InsertarCatalogoCuenta TO api_SistemaComercialContable_user;
go


GRANT EXEC ON dbo.sp_InsertarCatalogoCuenta TO api_SistemaComercialContable_user;
GO

--Actualizar cuenta
CREATE OR ALTER PROCEDURE sp_ActualizarNombreCuenta
    @cuentaId INT,
    @nom VARCHAR(100)
AS
BEGIN

    BEGIN TRY

        -- Verificar existencia
        IF NOT EXISTS (
            SELECT 1
            FROM CatalogoCuentas
            WHERE CuentaID = @cuentaId
              AND Estado = 1
        )
        BEGIN
            RAISERROR('La cuenta no existe.', 16, 1);
            RETURN;
        END

        -- Actualizar
        UPDATE CatalogoCuentas
        SET NombreCuenta = @nom
        WHERE CuentaID = @cuentaId;

    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

GRANT EXEC ON dbo.sp_ActualizarNombreCuenta TO api_SistemaComercialContable_user;
GO

--Trigger de Auditoria de Cuentas
CREATE OR ALTER TRIGGER trg_AuditoriaCatalogoCuentas_Insert
ON CatalogoCuentas
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    ---------------------------------------------------
    -- Auditoría
    ---------------------------------------------------
    INSERT INTO AuditoriaCatalogoCuentas
    (
        CuentaID,
        Accion,
        NombreNuevo
    )
    SELECT
        i.CuentaID,
        'INSERT',
        i.NombreCuenta
    FROM inserted i;

    ---------------------------------------------------
    -- Correo
    ---------------------------------------------------
    BEGIN TRY

        DECLARE @CuentaID INT;
        DECLARE @Codigo VARCHAR(20);
        DECLARE @Nombre VARCHAR(100);
        DECLARE @CuerpoMail NVARCHAR(MAX);

        SELECT TOP 1
            @CuentaID = CuentaID,
            @Codigo = CodigoCuenta,
            @Nombre = NombreCuenta
        FROM inserted;

        SET @CuerpoMail =
            'Se creó una nueva cuenta contable.' + CHAR(13) + CHAR(10) +
            'ID: ' + CAST(@CuentaID AS VARCHAR(10)) + CHAR(13) + CHAR(10) +
            'Código: ' + @Codigo + CHAR(13) + CHAR(10) +
            'Nombre: ' + @Nombre;

        EXEC msdb.dbo.sp_send_dbmail
            @profile_name = 'NotificacionesSistemaContableComercial',
            @recipients = 'josegabrielfonsecacortez@gmail.com',
            @subject = 'Nueva Cuenta Contable',
            @body = @CuerpoMail;

    END TRY
    BEGIN CATCH

        PRINT ERROR_MESSAGE();

    END CATCH
END;
GO

CREATE OR ALTER TRIGGER trg_AuditoriaCatalogoCuentas_Update
ON CatalogoCuentas
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    ---------------------------------------------------
    -- Auditoría
    ---------------------------------------------------
    INSERT INTO AuditoriaCatalogoCuentas
    (
        CuentaID,
        Accion,
        NombreAnterior,
        NombreNuevo
    )
    SELECT
        i.CuentaID,
        'UPDATE',
        d.NombreCuenta,
        i.NombreCuenta
    FROM inserted i
    INNER JOIN deleted d
        ON i.CuentaID = d.CuentaID
    WHERE i.NombreCuenta <> d.NombreCuenta;

    ---------------------------------------------------
    -- Correo
    ---------------------------------------------------
    BEGIN TRY

        DECLARE @CuentaID INT;
        DECLARE @Codigo VARCHAR(20);
        DECLARE @Anterior VARCHAR(100);
        DECLARE @Nuevo VARCHAR(100);
        DECLARE @CuerpoMail NVARCHAR(MAX);

        SELECT TOP 1
            @CuentaID = i.CuentaID,
            @Codigo = i.CodigoCuenta,
            @Anterior = d.NombreCuenta,
            @Nuevo = i.NombreCuenta
        FROM inserted i
        INNER JOIN deleted d
            ON i.CuentaID = d.CuentaID
        WHERE i.NombreCuenta <> d.NombreCuenta;

        IF @CuentaID IS NOT NULL
        BEGIN

            SET @CuerpoMail =
                'Se actualizó una cuenta contable.' + CHAR(13) + CHAR(10) +
                'ID: ' + CAST(@CuentaID AS VARCHAR(10)) + CHAR(13) + CHAR(10) +
                'Código: ' + @Codigo + CHAR(13) + CHAR(10) +
                'Nombre anterior: ' + @Anterior + CHAR(13) + CHAR(10) +
                'Nombre nuevo: ' + @Nuevo;

            EXEC msdb.dbo.sp_send_dbmail
                @profile_name = 'NotificacionesSistemaContableComercial',
                @recipients = 'josegabrielfonsecacortez@gmail.com',
                @subject = 'Cuenta Contable Actualizada',
                @body = @CuerpoMail;
        END

    END TRY
    BEGIN CATCH

        PRINT ERROR_MESSAGE();

    END CATCH
END;
GO