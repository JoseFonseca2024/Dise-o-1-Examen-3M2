USE master;
GO

CREATE DATABASE SistemaComercialContable;
GO

USE SistemaComercialContable;
GO

-- EMPRESAS

CREATE TABLE Empresas(
    EmpresaID INT IDENTITY(1,1),

    NombreEmpresa VARCHAR(100) NOT NULL,
    RUC VARCHAR(20) NOT NULL,
    Direccion VARCHAR(150),
    Telefono VARCHAR(20),

    FechaCreacion DATETIME
    DEFAULT GETDATE(),

    CONSTRAINT PK_Empresas
    PRIMARY KEY (EmpresaID),

    CONSTRAINT UQ_Empresas_RUC
    UNIQUE (RUC)
);
GO

-- SUCURSALES

CREATE TABLE Sucursales(
    SucursalID INT IDENTITY(1,1),

    EmpresaID INT NOT NULL,

    NombreSucursal VARCHAR(100) NOT NULL,
    Direccion VARCHAR(150),
    Telefono VARCHAR(20),

    Estado BIT
    DEFAULT 1,

    CONSTRAINT PK_Sucursales
    PRIMARY KEY (SucursalID),

    CONSTRAINT FK_Sucursales_Empresa
    FOREIGN KEY (EmpresaID)
    REFERENCES Empresas(EmpresaID)
);
GO

-- ROLES

CREATE TABLE Roles(
    RolID INT IDENTITY(1,1),

    NombreRol VARCHAR(50) NOT NULL,
    Descripcion VARCHAR(100),

    CONSTRAINT PK_Roles
    PRIMARY KEY (RolID),

    CONSTRAINT UQ_Roles_Nombre
    UNIQUE (NombreRol)
);
GO

-- USUARIOS

CREATE TABLE Usuarios(
    UsuarioID INT IDENTITY(1,1),

    EmpresaID INT NOT NULL,
    RolID INT NOT NULL,

    NombreUsuario VARCHAR(50) NOT NULL,
    Email VARCHAR(100) NOT NULL,

    Clave VARBINARY(256) NOT NULL,
    Salt VARBINARY(64) NOT NULL,

    Estado BIT
    DEFAULT 1,

    FechaCreacion DATETIME
    DEFAULT GETDATE(),

    CONSTRAINT PK_Usuarios
    PRIMARY KEY (UsuarioID),

    CONSTRAINT FK_Usuarios_Empresa
    FOREIGN KEY (EmpresaID)
    REFERENCES Empresas(EmpresaID),

    CONSTRAINT FK_Usuarios_Rol
    FOREIGN KEY (RolID)
    REFERENCES Roles(RolID),

    CONSTRAINT UQ_Usuarios_Email
    UNIQUE (Email),

    CONSTRAINT UQ_Usuarios_Nombre
    UNIQUE (EmpresaID, NombreUsuario)
);
GO

-- USUARIO - SUCURSAL
CREATE TABLE UsuarioSucursal(
    UsuarioID INT NOT NULL,
    SucursalID INT NOT NULL,

    FechaAsignacion DATETIME
    DEFAULT GETDATE(),

    Estado BIT
    DEFAULT 1,

    CONSTRAINT PK_UsuarioSucursal
    PRIMARY KEY (UsuarioID, SucursalID),

    CONSTRAINT FK_UsuarioSucursal_Usuario
    FOREIGN KEY (UsuarioID)
    REFERENCES Usuarios(UsuarioID),

    CONSTRAINT FK_UsuarioSucursal_Sucursal
    FOREIGN KEY (SucursalID)
    REFERENCES Sucursales(SucursalID)
);
GO

-- PERFILES
CREATE TABLE Perfiles(
    PerfilID INT IDENTITY(1,1),

    UsuarioID INT NOT NULL,

    PrimerNombre VARCHAR(50) NOT NULL,
	SegundoNombre VARCHAR(50) NULL,
    PrimerApellido VARCHAR(50) NOT NULL,
	SegundoApellido VARCHAR(50) NULL,

    Cedula VARCHAR(25) NOT NULL,

    Telefono VARCHAR(20) NOT NULL,
    Direccion VARCHAR(150) NOT NULL,

    CONSTRAINT PK_Perfiles
    PRIMARY KEY (PerfilID),

    CONSTRAINT FK_Perfiles_Usuario
    FOREIGN KEY (UsuarioID)
    REFERENCES Usuarios(UsuarioID),

    CONSTRAINT UQ_Perfiles_Usuario
    UNIQUE (UsuarioID),

    CONSTRAINT UQ_Perfiles_Cedula
    UNIQUE (Cedula)
);
GO

-- CATEGORIAS

CREATE TABLE Categorias(
    CategoriaID INT IDENTITY(1,1),

	EmpresaID INT NOT NULL,

    NombreCategoria VARCHAR(80) NOT NULL,
    Descripcion VARCHAR(100),

    CONSTRAINT PK_Categorias
    PRIMARY KEY (CategoriaID),

	CONSTRAINT FK_Categorias_Empresas 
	FOREIGN KEY (EmpresaID) 
	REFERENCES Empresas (EmpresaID),


    CONSTRAINT UQ_Categorias_Nombre
    UNIQUE (NombreCategoria)
);
GO

-- PRODUCTOS

CREATE TABLE Productos(
    ProductoID INT IDENTITY(1,1),

    CategoriaID INT NOT NULL,

    CodigoProducto VARCHAR(20) NOT NULL,
    NombreProducto VARCHAR(100) NOT NULL,

    Precio DECIMAL(10,2) NOT NULL,

    Estado BIT
    DEFAULT 1,

	ImagenProducto VARCHAR(255),

    CONSTRAINT PK_Productos
    PRIMARY KEY (ProductoID),

    CONSTRAINT FK_Productos_Categoria
    FOREIGN KEY (CategoriaID)
    REFERENCES Categorias(CategoriaID),

    CONSTRAINT UQ_Productos_Codigo
    UNIQUE (CodigoProducto),

    CONSTRAINT CK_Productos_Precio
    CHECK (Precio >= 0),
);
GO

ALTER TABLE Productos ADD CuentaID INT NULL;
ALTER TABLE Productos ADD CONSTRAINT FK_Productos_Cuenta FOREIGN KEY (CuentaID) REFERENCES CatalogoCuentas(CuentaID);

--Inventario-Sucursal

CREATE TABLE InventarioSucursal(
    InventarioSucursalID INT IDENTITY(1,1),

    SucursalID INT NOT NULL,
    ProductoID INT NOT NULL,

    StockActual INT
    DEFAULT 0,

    StockMinimo INT
    DEFAULT 0,

    StockMaximo INT NULL,

    FechaActualizacion DATETIME
    DEFAULT GETDATE(),

    CONSTRAINT PK_InventarioSucursal
    PRIMARY KEY (InventarioSucursalID),

    CONSTRAINT FK_InventarioSucursal_Sucursal
    FOREIGN KEY (SucursalID)
    REFERENCES Sucursales(SucursalID),

    CONSTRAINT FK_InventarioSucursal_Producto
    FOREIGN KEY (ProductoID)
    REFERENCES Productos(ProductoID),

    CONSTRAINT UQ_InventarioSucursal
    UNIQUE (SucursalID, ProductoID),

    CONSTRAINT CK_InventarioSucursal_StockActual
    CHECK (StockActual >= 0),

    CONSTRAINT CK_InventarioSucursal_StockMinimo
    CHECK (StockMinimo >= 0),

    CONSTRAINT CK_InventarioSucursal_StockMaximo
    CHECK (
        StockMaximo IS NULL
        OR
        StockMaximo >= StockMinimo
    )
);
GO

-- TIPO CUENTA

CREATE TABLE TipoCuenta(
    TipoCuentaID INT IDENTITY(1,1),

    NombreTipo VARCHAR(50) NOT NULL,

    CONSTRAINT PK_TipoCuenta
    PRIMARY KEY (TipoCuentaID),

    CONSTRAINT UQ_TipoCuenta
    UNIQUE (NombreTipo)
);
GO

-- CATALOGO CUENTAS

CREATE TABLE CatalogoCuentas(
    CuentaID INT IDENTITY(1,1),

    EmpresaID INT NOT NULL,

    CodigoCuenta VARCHAR(20) NOT NULL,
    NombreCuenta VARCHAR(100) NOT NULL,

    TipoCuentaID INT NOT NULL,

    CuentaPadreID INT NULL,

    NivelCuenta INT NOT NULL,

    PermiteMovimiento BIT
    DEFAULT 1,

    Estado BIT
    DEFAULT 1,

    CONSTRAINT PK_CatalogoCuentas
    PRIMARY KEY (CuentaID),

    CONSTRAINT FK_CatalogoCuentas_Empresa
    FOREIGN KEY (EmpresaID)
    REFERENCES Empresas(EmpresaID),

    CONSTRAINT FK_CatalogoCuentas_Tipo
    FOREIGN KEY (TipoCuentaID)
    REFERENCES TipoCuenta(TipoCuentaID),

    CONSTRAINT FK_CatalogoCuentas_Padre
    FOREIGN KEY (CuentaPadreID)
    REFERENCES CatalogoCuentas(CuentaID),

    CONSTRAINT UQ_CatalogoCuentas_Codigo
    UNIQUE (EmpresaID, CodigoCuenta),

    CONSTRAINT CK_CatalogoCuentas_Nivel
    CHECK (NivelCuenta > 0)
);
GO

-- CLIENTES

CREATE TABLE Clientes(
    ClienteID INT IDENTITY(1,1),

    EmpresaID INT NOT NULL,
    CuentaID INT NOT NULL,

    CodigoCliente VARCHAR(20) NOT NULL,

    NombreCliente VARCHAR(100) NOT NULL,
    Telefono VARCHAR(20),

    Estado BIT
    DEFAULT 1,

    CONSTRAINT PK_Clientes
    PRIMARY KEY (ClienteID),

    CONSTRAINT FK_Clientes_Empresa
    FOREIGN KEY (EmpresaID)
    REFERENCES Empresas(EmpresaID),

    CONSTRAINT FK_Clientes_Cuenta
    FOREIGN KEY (CuentaID)
    REFERENCES CatalogoCuentas(CuentaID),

    CONSTRAINT UQ_Clientes_Codigo
    UNIQUE (EmpresaID, CodigoCliente)
);
GO


-- PROVEEDORES

CREATE TABLE Proveedores(
    ProveedorID INT IDENTITY(1,1),

    EmpresaID INT NOT NULL,
    CuentaID INT NOT NULL,

    CodigoProveedor VARCHAR(20) NOT NULL,

    NombreProveedor VARCHAR(100) NOT NULL,
    Telefono VARCHAR(20),

    Email VARCHAR(100),
    Direccion VARCHAR(150),

    Estado BIT
    DEFAULT 1,

    CONSTRAINT PK_Proveedores
    PRIMARY KEY (ProveedorID),

    CONSTRAINT FK_Proveedores_Empresa
    FOREIGN KEY (EmpresaID)
    REFERENCES Empresas(EmpresaID),

    CONSTRAINT FK_Proveedores_Cuenta
    FOREIGN KEY (CuentaID)
    REFERENCES CatalogoCuentas(CuentaID),

    CONSTRAINT UQ_Proveedores_Codigo
    UNIQUE (EmpresaID, CodigoProveedor)
);
GO

-- CAJAS

CREATE TABLE Cajas(
    CajaID INT IDENTITY(1,1),

	CuentaID INT NOT NULL,

    SucursalID INT NOT NULL,

    NombreCaja VARCHAR(50) NOT NULL,

    SaldoActual DECIMAL(10,2)
    DEFAULT 0,

    Estado BIT
    DEFAULT 1,

    CONSTRAINT PK_Cajas
    PRIMARY KEY (CajaID),

    CONSTRAINT FK_Cajas_Sucursal
    FOREIGN KEY (SucursalID)
    REFERENCES Sucursales(SucursalID),

	CONSTRAINT FK_Cajas_CatalogoCuentas
	FOREIGN KEY (CuentaID)
	REFERENCES CatalogoCuentas(CuentaID),

    CONSTRAINT CK_Cajas_Saldo
    CHECK (SaldoActual >= 0)

);
GO

--Turnos Operativos

CREATE TABLE TurnosOperativos(
    TurnoID INT IDENTITY(1,1),

    CajaID INT NOT NULL,
    UsuarioID INT NOT NULL,

    FechaApertura DATETIME
    DEFAULT GETDATE(),

    FechaCierre DATETIME NULL,

    MontoInicial DECIMAL(10,2) NOT NULL,

    MontoFinal DECIMAL(10,2) NULL,

    Estado VARCHAR(20)
    DEFAULT 'ABIERTO',

    Observacion VARCHAR(150),

    CONSTRAINT PK_TurnosOperativos
    PRIMARY KEY (TurnoID),

    CONSTRAINT FK_TurnosOperativos_Caja
    FOREIGN KEY (CajaID)
    REFERENCES Cajas(CajaID),

    CONSTRAINT FK_TurnosOperativos_Usuario
    FOREIGN KEY (UsuarioID)
    REFERENCES Usuarios(UsuarioID),

    CONSTRAINT CK_TurnosOperativos_MontoInicial
    CHECK (MontoInicial >= 0),

    CONSTRAINT CK_TurnosOperativos_MontoFinal
    CHECK (
        MontoFinal IS NULL
        OR
        MontoFinal >= 0
    ),

    CONSTRAINT CK_TurnosOperativos_Estado
    CHECK (
        Estado IN (
            'ABIERTO',
            'CERRADO'
        )
    )
);
GO

-- FACTURAS

CREATE TABLE Facturas(
    FacturaID INT IDENTITY(1,1),

    SucursalID INT NOT NULL,
    ClienteID INT NOT NULL,

    TurnoID INT NOT NULL,

    FechaFactura DATETIME
    DEFAULT GETDATE(),

    TasaIVA DECIMAL(5,2)
    DEFAULT 15.00,

    Estado VARCHAR(20)
    DEFAULT 'EMITIDA',

    Observacion VARCHAR(150),

    CONSTRAINT PK_Facturas
    PRIMARY KEY (FacturaID),

    CONSTRAINT FK_Facturas_Sucursal
    FOREIGN KEY (SucursalID)
    REFERENCES Sucursales(SucursalID),

    CONSTRAINT FK_Facturas_Cliente
    FOREIGN KEY (ClienteID)
    REFERENCES Clientes(ClienteID),

    CONSTRAINT FK_Facturas_Turno
    FOREIGN KEY (TurnoID)
    REFERENCES TurnosOperativos(TurnoID),

    CONSTRAINT CK_Facturas_TasaIVA
    CHECK (TasaIVA >= 0),

    CONSTRAINT CK_Facturas_Estado
    CHECK (
        Estado IN (
            'EMITIDA',
            'PAGADA',
            'ANULADA'
        )
    )
);
GO

-- DETALLE FACTURA

CREATE TABLE DetalleFactura(
    DetalleID INT IDENTITY(1,1),

    FacturaID INT NOT NULL,
    ProductoID INT NOT NULL,

    Cantidad INT NOT NULL,

    Precio DECIMAL(10,2) NOT NULL,

    SubtotalLinea DECIMAL(10,2) NOT NULL,

    TasaIVA DECIMAL(5,2)
    DEFAULT 15.00,

    MontoIVA DECIMAL(10,2) NOT NULL,

    TotalLinea DECIMAL(10,2) NOT NULL,

    CONSTRAINT PK_DetalleFactura
    PRIMARY KEY (DetalleID),

    CONSTRAINT FK_DetalleFactura_Factura
    FOREIGN KEY (FacturaID)
    REFERENCES Facturas(FacturaID),

    CONSTRAINT FK_DetalleFactura_Producto
    FOREIGN KEY (ProductoID)
    REFERENCES Productos(ProductoID),

    CONSTRAINT CK_DetalleFactura_Cantidad
    CHECK (Cantidad > 0),

    CONSTRAINT CK_DetalleFactura_Precio
    CHECK (Precio >= 0),

    CONSTRAINT CK_DetalleFactura_SubtotalLinea
    CHECK (SubtotalLinea >= 0),

    CONSTRAINT CK_DetalleFactura_TasaIVA
    CHECK (TasaIVA >= 0),

    CONSTRAINT CK_DetalleFactura_MontoIVA
    CHECK (MontoIVA >= 0),

    CONSTRAINT CK_DetalleFactura_TotalLinea
    CHECK (TotalLinea >= 0)
);
GO


-- KARDEX INVENTARIO

CREATE TABLE KardexInventario(
    KardexID INT IDENTITY(1,1),

    ProductoID INT NOT NULL,
    SucursalID INT NOT NULL,

    TipoMovimiento VARCHAR(20) NOT NULL,

    Cantidad INT NOT NULL,

    StockAnterior INT NOT NULL,
    StockNuevo INT NOT NULL,

    FechaMovimiento DATETIME
    DEFAULT GETDATE(),

    Observacion VARCHAR(150),

    CONSTRAINT PK_KardexInventario
    PRIMARY KEY (KardexID),

    CONSTRAINT FK_KardexInventario_Producto
    FOREIGN KEY (ProductoID)
    REFERENCES Productos(ProductoID),

    CONSTRAINT FK_KardexInventario_Sucursal
    FOREIGN KEY (SucursalID)
    REFERENCES Sucursales(SucursalID),

    CONSTRAINT CK_KardexInventario_Tipo
    CHECK (
        TipoMovimiento IN (
            'ENTRADA',
            'SALIDA',
            'AJUSTE'
        )
    ),

    CONSTRAINT CK_KardexInventario_Cantidad
    CHECK (Cantidad > 0),

    CONSTRAINT CK_KardexInventario_StockAnterior
    CHECK (StockAnterior >= 0),

    CONSTRAINT CK_KardexInventario_StockNuevo
    CHECK (StockNuevo >= 0)
);
GO

-- KARDEX CAJA

CREATE TABLE KardexCaja(
    KardexCajaID INT IDENTITY(1,1),

    CajaID INT NOT NULL,

    TipoMovimiento VARCHAR(20) NOT NULL,

    Monto DECIMAL(10,2) NOT NULL,

    SaldoAnterior DECIMAL(10,2) NOT NULL,
    SaldoNuevo DECIMAL(10,2) NOT NULL,

    FechaMovimiento DATETIME
    DEFAULT GETDATE(),

    Observacion VARCHAR(150),

    CONSTRAINT PK_KardexCaja
    PRIMARY KEY (KardexCajaID),

    CONSTRAINT FK_KardexCaja_Caja
    FOREIGN KEY (CajaID)
    REFERENCES Cajas(CajaID),

    CONSTRAINT CK_KardexCaja_Tipo
    CHECK (
        TipoMovimiento IN (
            'INGRESO',
            'EGRESO',
            'AJUSTE'
        )
    ),

    CONSTRAINT CK_KardexCaja_Monto
    CHECK (Monto > 0),

    CONSTRAINT CK_KardexCaja_SaldoAnterior
    CHECK (SaldoAnterior >= 0),

    CONSTRAINT CK_KardexCaja_SaldoNuevo
    CHECK (SaldoNuevo >= 0)
);
GO

-- ASIENTOS CONTABLES

CREATE TABLE AsientosContables(
    AsientoID INT IDENTITY(1,1),

    EmpresaID INT NOT NULL,

    FechaAsiento DATETIME
    DEFAULT GETDATE(),

    Descripcion VARCHAR(150),

    Estado VARCHAR(20)
    DEFAULT 'BORRADOR',

    CONSTRAINT PK_AsientosContables
    PRIMARY KEY (AsientoID),

    CONSTRAINT FK_AsientosContables_Empresa
    FOREIGN KEY (EmpresaID)
    REFERENCES Empresas(EmpresaID),

    CONSTRAINT CK_AsientosContables_Estado
    CHECK (
        Estado IN (
            'BORRADOR',
            'CONTABILIZADO',
            'ANULADO'
        )
    )
);
GO

-- DETALLE ASIENTO

CREATE TABLE DetalleAsiento(
    DetalleID INT IDENTITY(1,1),

    AsientoID INT NOT NULL,
    CuentaID INT NOT NULL,

    Debe DECIMAL(10,2)
    DEFAULT 0,

    Haber DECIMAL(10,2)
    DEFAULT 0,

    CONSTRAINT PK_DetalleAsiento
    PRIMARY KEY (DetalleID),

    CONSTRAINT FK_DetalleAsiento_Asiento
    FOREIGN KEY (AsientoID)
    REFERENCES AsientosContables(AsientoID),

    CONSTRAINT FK_DetalleAsiento_Cuenta
    FOREIGN KEY (CuentaID)
    REFERENCES CatalogoCuentas(CuentaID),

    CONSTRAINT CK_DetalleAsiento_DebeHaber
    CHECK (
        (Debe > 0 AND Haber = 0)
        OR
        (Haber > 0 AND Debe = 0)
    )
);
GO

-- AUDITORIA SISTEMA

CREATE TABLE AuditoriaSistema(
    AuditoriaID INT IDENTITY(1,1),

    UsuarioID INT NOT NULL,

    TablaAfectada VARCHAR(50),
    Accion VARCHAR(50),

    FechaEvento DATETIME
    DEFAULT GETDATE(),

    CONSTRAINT PK_AuditoriaSistema
    PRIMARY KEY (AuditoriaID),

    CONSTRAINT FK_AuditoriaSistema_Usuario
    FOREIGN KEY (UsuarioID)
    REFERENCES Usuarios(UsuarioID)
);
GO

CREATE TABLE AuditoriaCatalogoCuentas(
    AuditoriaID INT IDENTITY(1,1),

    CuentaID INT NOT NULL,

    Accion VARCHAR(20) NOT NULL,

    NombreAnterior VARCHAR(100) NULL,
    NombreNuevo VARCHAR(100) NULL,

    Fecha DATETIME
    DEFAULT GETDATE(),

    CONSTRAINT PK_AuditoriaCatalogoCuentas
    PRIMARY KEY (AuditoriaID),

    CONSTRAINT FK_AuditoriaCatalogoCuentas_Cuenta
    FOREIGN KEY (CuentaID)
    REFERENCES CatalogoCuentas(CuentaID),

    CONSTRAINT CK_AuditoriaCatalogoCuentas_Accion
    CHECK (
        Accion IN (
            'INSERT',
            'UPDATE',
            'DELETE'
        )
    )
);
GO