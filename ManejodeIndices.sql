--Manejo de indices

USE SistemaComercialContable
GO
-- EMPRESAS

CREATE INDEX IX_Empresas_NombreEmpresa
ON Empresas(NombreEmpresa);
GO

CREATE INDEX IX_Empresas_RUC
ON Empresas(RUC);
GO

-- SUCURSALES

CREATE INDEX IX_Sucursales_EmpresaID
ON Sucursales(EmpresaID);
GO

CREATE INDEX IX_Sucursales_NombreSucursal
ON Sucursales(NombreSucursal);
GO

-- ROLES

CREATE INDEX IX_Roles_NombreRol
ON Roles(NombreRol);
GO

-- USUARIOS

CREATE INDEX IX_Usuarios_EmpresaID
ON Usuarios(EmpresaID);
GO

CREATE INDEX IX_Usuarios_RolID
ON Usuarios(RolID);
GO

CREATE INDEX IX_Usuarios_Email
ON Usuarios(Email);
GO

CREATE INDEX IX_Usuarios_NombreUsuario
ON Usuarios(NombreUsuario);
GO

-- PERFILES

CREATE INDEX IX_Perfiles_UsuarioID
ON Perfiles(UsuarioID);
GO

CREATE INDEX IX_Perfiles_Cedula
ON Perfiles(Cedula);
GO

CREATE INDEX IX_Perfiles_PrimerNombre
ON Perfiles (PrimerNombre)
GO

CREATE INDEX IX_Perfiles_PrimerApellido
ON Perfiles(PrimerApellido);
GO

-- CATEGORIAS

CREATE INDEX IX_Categorias_NombreCategoria
ON Categorias(NombreCategoria);
GO

CREATE INDEX IX_Categorias_Empresas
ON Categorias (EmpresaID);
GO

-- PRODUCTOS

CREATE INDEX IX_Productos_CategoriaID
ON Productos(CategoriaID);
GO

CREATE INDEX IX_Productos_CodigoProducto
ON Productos(CodigoProducto);
GO

CREATE INDEX IX_Productos_NombreProducto
ON Productos(NombreProducto);
GO

-- TIPO CUENTA

CREATE INDEX IX_TipoCuenta_NombreTipo
ON TipoCuenta(NombreTipo);
GO

-- CATALOGO CUENTAS

CREATE INDEX IX_CatalogoCuentas_EmpresaID
ON CatalogoCuentas(EmpresaID);
GO

CREATE INDEX IX_CatalogoCuentas_TipoCuentaID
ON CatalogoCuentas(TipoCuentaID);
GO

CREATE INDEX IX_CatalogoCuentas_CuentaPadreID
ON CatalogoCuentas(CuentaPadreID);
GO

CREATE INDEX IX_CatalogoCuentas_CodigoCuenta
ON CatalogoCuentas(CodigoCuenta);
GO

CREATE INDEX IX_CatalogoCuentas_NombreCuenta
ON CatalogoCuentas(NombreCuenta);
GO

-- CLIENTES

CREATE INDEX IX_Clientes_EmpresaID
ON Clientes(EmpresaID);
GO

CREATE INDEX IX_Clientes_CuentaID
ON Clientes(CuentaID);
GO

CREATE INDEX IX_Clientes_CodigoCliente
ON Clientes(CodigoCliente);
GO

CREATE INDEX IX_Clientes_NombreCliente
ON Clientes(NombreCliente);
GO

-- PROVEEDORES

CREATE INDEX IX_Proveedores_EmpresaID
ON Proveedores(EmpresaID);
GO

CREATE INDEX IX_Proveedores_CuentaID
ON Proveedores(CuentaID);
GO

CREATE INDEX IX_Proveedores_CodigoProveedor
ON Proveedores(CodigoProveedor);
GO

CREATE INDEX IX_Proveedores_NombreProveedor
ON Proveedores(NombreProveedor);
GO

-- FACTURAS

CREATE INDEX IX_Facturas_SucursalID
ON Facturas(SucursalID);
GO

CREATE INDEX IX_Facturas_ClienteID
ON Facturas(ClienteID);
GO

CREATE INDEX IX_Facturas_TurnoID
ON Facturas(TurnoID);
GO

CREATE INDEX IX_Facturas_FechaFactura
ON Facturas(FechaFactura);
GO

CREATE INDEX IX_Facturas_Estado
ON Facturas(Estado);
GO

-- DETALLE FACTURA

CREATE INDEX IX_DetalleFactura_FacturaID
ON DetalleFactura(FacturaID);
GO

CREATE INDEX IX_DetalleFactura_ProductoID
ON DetalleFactura(ProductoID);
GO

-- CAJAS

CREATE INDEX IX_Cajas_SucursalID
ON Cajas(SucursalID);
GO

CREATE INDEX IX_Cajas_NombreCaja
ON Cajas(NombreCaja);
GO

CREATE INDEX IX_Cajas_CuentaID
ON Cajas (CuentaID)
GO

-- KARDEX INVENTARIO

CREATE INDEX IX_KardexInventario_ProductoID
ON KardexInventario(ProductoID);
GO

CREATE INDEX IX_KardexInventario_SucursalID
ON KardexInventario(SucursalID);
GO

CREATE INDEX IX_KardexInventario_FechaMovimiento
ON KardexInventario(FechaMovimiento);
GO

CREATE INDEX IX_KardexInventario_TipoMovimiento
ON KardexInventario(TipoMovimiento);
GO

-- KARDEX CAJA

CREATE INDEX IX_KardexCaja_CajaID
ON KardexCaja(CajaID);
GO

CREATE INDEX IX_KardexCaja_FechaMovimiento
ON KardexCaja(FechaMovimiento);
GO

CREATE INDEX IX_KardexCaja_TipoMovimiento
ON KardexCaja(TipoMovimiento);
GO

-- ASIENTOS CONTABLES

CREATE INDEX IX_AsientosContables_EmpresaID
ON AsientosContables(EmpresaID);
GO

CREATE INDEX IX_AsientosContables_FechaAsiento
ON AsientosContables(FechaAsiento);
GO

CREATE INDEX IX_AsientosContables_Estado
ON AsientosContables(Estado);
GO

-- DETALLE ASIENTO

CREATE INDEX IX_DetalleAsiento_AsientoID
ON DetalleAsiento(AsientoID);
GO

CREATE INDEX IX_DetalleAsiento_CuentaID
ON DetalleAsiento(CuentaID);
GO

-- AUDITORIA SISTEMA

CREATE INDEX IX_AuditoriaSistema_UsuarioID
ON AuditoriaSistema(UsuarioID);
GO

CREATE INDEX IX_AuditoriaSistema_FechaEvento
ON AuditoriaSistema(FechaEvento);
GO

CREATE INDEX IX_AuditoriaSistema_Accion
ON AuditoriaSistema(Accion);
GO

-- AUDITORIA CATALOGO CUENTAS

CREATE INDEX IX_AuditoriaCatalogoCuentas_CuentaID
ON AuditoriaCatalogoCuentas(CuentaID);
GO

CREATE INDEX IX_AuditoriaCatalogoCuentas_Accion
ON AuditoriaCatalogoCuentas(Accion);
GO

CREATE INDEX IX_AuditoriaCatalogoCuentas_Fecha
ON AuditoriaCatalogoCuentas(Fecha);
GO