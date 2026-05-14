--Configuración de notificación

USE master;
GO

EXEC sp_configure 'show advanced options', 1;
RECONFIGURE;

EXEC sp_configure 'Database Mail XPs', 1;
RECONFIGURE;
GO

USE msdb;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.database_principals
    WHERE name = 'api_SistemaComercialContable_user'
)
BEGIN
    CREATE USER api_SistemaComercialContable_user
    FOR LOGIN api_SistemaComercialContable;
END
GO

EXEC msdb.dbo.sysmail_add_principalprofile_sp
    @profile_name = 'NotificacionesSistemaContableComercial',
    @principal_name = 'api_SistemaComercialContable_user',
    @is_default = 1;
GO

EXEC msdb.dbo.sp_send_dbmail
    @profile_name = 'NotificacionesSistemaContableComercial',
    @recipients = 'josegabrielfonsecacortez@gmail.com',
    @subject = 'Prueba Sistema Contable',
    @body = 'El sistema de notificaciones funciona correctamente.';
GO

GRANT EXECUTE
ON dbo.sp_send_dbmail
TO api_SistemaComercialContable_user;
GO

EXEC msdb.dbo.sysmail_stop_sp;
GO

EXEC msdb.dbo.sysmail_start_sp;
GO