-- Prueba opcional para SSMS, sobre la base recién instalada y sin expedientes.
-- Ejecuta el recorrido real de procedimientos y revierte los datos de prueba.
-- No es otro parche ni forma parte de la instalación.
USE ArgentinaAcademico;
GO
SET XACT_ABORT ON;
BEGIN TRY
    IF EXISTS(SELECT 1 FROM Expedientes) OR EXISTS(SELECT 1 FROM Tramites)
        THROW 51000,N'Esta prueba requiere la base de demostración sin solicitudes.',1;
    BEGIN TRANSACTION;
    DECLARE @Alumno int=(SELECT Id FROM Usuarios WHERE Login='alumno');
    DECLARE @Tesoreria int=(SELECT Id FROM Usuarios WHERE Login='tesoreria');
    DECLARE @Secretaria int=(SELECT Id FROM Usuarios WHERE Login='secretaria');
    DECLARE @Soporte int=(SELECT Id FROM Usuarios WHERE Login='soporte');
    DECLARE @Id int,@Fecha date=CONVERT(date,GETDATE()),@Monto decimal(10,2);
    DECLARE @Pdf varbinary(max)=CONVERT(varbinary(max),'%PDF-1.4 archivo de prueba SQL');
    DECLARE @Creado TABLE(Id int);
    DECLARE @Est int=(SELECT Id FROM Estudiantes WHERE UsuarioId=@Alumno),@Per int=(SELECT Id FROM Periodos WHERE Activo=1);
    IF NOT EXISTS(SELECT 1 FROM VerificacionIngreso WHERE EstudianteId=@Est AND PeriodoId=@Per)
        EXEC dbo.IngresoVerificar @Secretaria,@Est,@Per,N'Padrón ficticio',N'Certificado ficticio';
    INSERT @Creado EXEC Crear @Alumno,N'boleta-prueba.pdf',@Pdf;
    SELECT @Id=Id FROM @Creado;
    SELECT @Monto=Monto FROM Expedientes WHERE Id=@Id;
    EXEC Voucher @Alumno,@Id,N'00000001',@Fecha,@Monto,N'Banco de la Nación',N'voucher-prueba.pdf',@Pdf;
    EXEC ValidarPago @Tesoreria,@Id,1,N'DEMO-0001';
    IF NOT EXISTS(SELECT 1 FROM Selecciones WHERE ExpedienteId=@Id)
        THROW 51000,N'Falta la carga asignada.',1;
    EXEC Resolver @Secretaria,@Id,'Confirmar',N'',N'Ficha de prueba';
    IF NOT EXISTS(SELECT 1 FROM Expedientes WHERE Id=@Id AND Estado=N'Matriculado')
        THROW 51000,N'Falló la confirmación.',1;
    IF NOT EXISTS(SELECT 1 FROM Eventos WHERE ExpedienteId=@Id AND Accion=N'Confirmar')
        THROW 51000,N'No se conservó el historial.',1;
    DECLARE @Lima date=CONVERT(date,DATEADD(hour,-5,SYSUTCDATETIME()));
    EXEC dbo.CarneAbrir @Secretaria,@Per,@Lima,@Lima,N'Comunicado de prueba';
    DECLARE @Campana int=(SELECT Id FROM CampanaCarne WHERE PeriodoId=@Per);
    EXEC dbo.CarneEnviar @Alumno,@Campana,0xFFD8FFD9;
    DECLARE @Foto int=(SELECT Id FROM FotoCarne WHERE CampanaId=@Campana AND ExpedienteId=@Id),@Version varchar(18);
    SELECT @Version=CONVERT(varchar(18),Revision,1) FROM FotoCarne WHERE Id=@Foto;
    EXEC dbo.CarneResolver @Secretaria,@Foto,@Version,0,N'Reemplazar imagen de prueba';
    EXEC dbo.CarneEnviar @Alumno,@Campana,0xFFD8FFD9;
    SELECT @Version=CONVERT(varchar(18),Revision,1) FROM FotoCarne WHERE Id=@Foto;
    EXEC dbo.CarneResolver @Secretaria,@Foto,@Version,1,N'Cotejo presencial de prueba';
    DECLARE @Lote TABLE(Id int,Carrera nvarchar(150),Turno nvarchar(20),Ciclo int,Seccion nvarchar(10),Dni char(8),Imagen varbinary(max));
    INSERT @Lote EXEC dbo.CarneLote @Secretaria,@Campana;
    IF (SELECT COUNT(*) FROM @Lote WHERE Id=@Foto)<>1 THROW 51000,N'Fallo en la selección del lote.',1;
    DELETE FROM @Creado;
    INSERT @Creado EXEC TramiteCrear @Alumno,'13.1',NULL,NULL;
    SELECT @Id=Id FROM @Creado;
    EXEC TramiteActuar @Alumno,@Id,'Voucher',N'',N'00000002',@Fecha,30,N'voucher.pdf',@Pdf;
    EXEC TramiteActuar @Tesoreria,@Id,'Aceptar',N'Cotejo bancario confirmado.',N'DEMO-0002';
    EXEC TramiteActuar @Tesoreria,@Id,'Entregar',N'Carpeta entregada en ventanilla.';
    IF NOT EXISTS(SELECT 1 FROM Tramites WHERE Id=@Id AND Codigo='13.1' AND Estado=N'Resuelto' AND PagoValidado=1)
        THROW 51000,N'Falló la entrega de carpeta.',1;
    ROLLBACK;
    SELECT N'Flujo SQL correcto: boleta, voucher, validación, asignación de unidades y confirmación. Datos de prueba revertidos.' Resultado;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT>0 ROLLBACK;
    THROW;
END CATCH;
GO
