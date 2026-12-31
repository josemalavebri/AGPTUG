-- Datos ficticios para desarrollo. Ejecutar en la base local con migraciones aplicadas.
-- Requiere un ciclo vigente, una carrera y una sublínea activa.
-- Crea 20 propuestas y sus participantes. Cada escenario tiene un título identificable.
-- La repetición conserva las propuestas ya creadas y completa las que falten.
-- FCI, auspicio, piloto y número de participantes varían por escenario.
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;
    -- Serializa ejecuciones simultáneas de este mismo conjunto de datos.
    DECLARE @LockResult int;
    EXEC @LockResult = sys.sp_getapplock
        @Resource = N'AGPTUG-data-inserts-propuestas',
        @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;
    IF @LockResult < 0
        THROW 50200, 'No se pudo bloquear la carga de propuestas de prueba.', 1;

    DECLARE @CicloId int = (SELECT TOP (1) Id FROM CiclosAcademicos WHERE EstadoCicloId = 1 ORDER BY Id DESC);
    DECLARE @CarreraId int = (SELECT TOP (1) Id FROM Carreras ORDER BY Id);
    IF @CicloId IS NULL OR @CarreraId IS NULL
        THROW 50201, 'Se requiere un ciclo vigente y una carrera.', 1;
    IF NOT EXISTS (SELECT 1 FROM SublineasInvestigacion WHERE Activo = 1)
        THROW 50202, 'Se requiere una sublínea de investigación activa.', 1;

    DECLARE @Escenarios TABLE (
        Numero int PRIMARY KEY, Titulo nvarchar(250),
        EsPiloto bit, EsFci bit, TieneDocente bit, Participantes int
    );
    INSERT INTO @Escenarios VALUES
        (1, N'[DEV-P20-01] Sistema de alertas tempranas de deserción estudiantil', 1, 1, 0, 2),
        (2, N'[DEV-P20-02] Aplicación accesible para orientación dentro del campus', 0, 0, 1, 1),
        (3, N'[DEV-P20-03] Monitoreo del consumo energético de laboratorios', 0, 0, 0, 1),
        (4, N'[DEV-P20-04] Plataforma de seguimiento de prácticas preprofesionales', 0, 1, 1, 2),
        (5, N'[DEV-P20-05] Análisis de calidad de datos de matrículas', 1, 0, 0, 1),
        (6, N'[DEV-P20-06] Asistente de consulta del reglamento académico', 0, 0, 1, 1),
        (7, N'[DEV-P20-07] Inventario de equipos mediante códigos QR', 0, 1, 0, 2),
        (8, N'[DEV-P20-08] Panel de indicadores de vinculación comunitaria', 0, 0, 1, 1),
        (9, N'[DEV-P20-09] Detección de anomalías en redes del campus', 1, 0, 0, 1),
        (10, N'[DEV-P20-10] Repositorio de recursos educativos abiertos', 0, 1, 1, 2),
        (11, N'[DEV-P20-11] Pronóstico de demanda de asignaturas', 0, 0, 0, 1),
        (12, N'[DEV-P20-12] Gestión de turnos de atención estudiantil', 0, 0, 1, 1),
        (13, N'[DEV-P20-13] Evaluación de usabilidad de servicios universitarios', 1, 1, 0, 2),
        (14, N'[DEV-P20-14] Prototipo de riego con sensores ambientales', 0, 0, 1, 1),
        (15, N'[DEV-P20-15] Seguimiento de mantenimiento de infraestructura', 0, 0, 0, 1),
        (16, N'[DEV-P20-16] Clasificación de solicitudes de soporte técnico', 0, 1, 1, 2),
        (17, N'[DEV-P20-17] Aplicación de aprendizaje de lógica de programación', 1, 0, 0, 1),
        (18, N'[DEV-P20-18] Visualización de movilidad sostenible universitaria', 0, 0, 1, 1),
        (19, N'[DEV-P20-19] Registro de tutorías y compromisos académicos', 0, 1, 0, 2),
        (20, N'[DEV-P20-20] Observatorio de accesibilidad de portales educativos', 0, 0, 1, 1);

    DECLARE @Numero int = 1, @Titulo nvarchar(250), @Piloto bit, @Fci bit,
        @Docente bit, @Participantes int, @PropuestaId int, @SublineaId int,
        @Fecha datetime2, @EstudianteId int, @PersonaId int, @Autor int,
        @Cedula varchar(10), @Correo varchar(150);
    DECLARE @Base datetime2 = CONVERT(datetime2, (SELECT FechaInicio FROM CiclosAcademicos WHERE Id = @CicloId));

    WHILE @Numero <= 20
    BEGIN
        SELECT @Titulo = Titulo, @Piloto = EsPiloto, @Fci = EsFci,
            @Docente = TieneDocente, @Participantes = Participantes
        FROM @Escenarios WHERE Numero = @Numero;

        SET @PropuestaId = (SELECT TOP (1) PropuestaId FROM VersionesPropuestas
            WHERE Titulo = @Titulo AND NumeroVersion = 1 ORDER BY Id);
        IF @PropuestaId IS NOT NULL AND NOT EXISTS (
            SELECT 1 FROM Propuestas WHERE Id = @PropuestaId AND CicloAcademicoId = @CicloId)
            THROW 50203, 'Un escenario ya existe en otro ciclo. Revise la carga anterior.', 1;

        IF @PropuestaId IS NULL
        BEGIN
            SELECT @SublineaId = Id FROM (
                SELECT Id, ROW_NUMBER() OVER (ORDER BY Id) AS Posicion,
                    COUNT(*) OVER () AS Total
                FROM SublineasInvestigacion WHERE Activo = 1
            ) S WHERE Posicion = ((@Numero - 1) % Total) + 1;
            SET @Fecha = DATEADD(minute, @Numero * 30, @Base);

            INSERT INTO Propuestas
                (CicloAcademicoId, EsPiloto, PropuestaPilotoAntecedenteId, FechaRegistro, Activo)
            VALUES (@CicloId, @Piloto, NULL, @Fecha, 1);
            SET @PropuestaId = CONVERT(int, SCOPE_IDENTITY());

            INSERT INTO VersionesPropuestas
                (PropuestaId, NumeroVersion, VersionAnteriorId, SublineaInvestigacionId,
                 DocenteAuspicia, TieneDocenteAuspiciante, EsProyectoFci, NombreFci,
                 Titulo, ObjetivoGeneral, ObjetivosEspecificos, Alcance, Documento,
                 FechaCreacion, EsActual, Activo)
            VALUES
                (@PropuestaId, 1, NULL, @SublineaId,
                 CASE WHEN @Docente = 1 THEN N'Docente ficticio de pruebas' ELSE N'' END,
                 @Docente, @Fci,
                 CASE WHEN @Fci = 1 THEN N'FCI de innovación universitaria ' + CONVERT(nvarchar(2), @Numero) ELSE NULL END,
                 @Titulo,
                 N'Diseñar y evaluar una solución para ' + LOWER(SUBSTRING(@Titulo, 14, 250)) + N'.',
                 N'Identificar necesidades del escenario ' + CONVERT(nvarchar(2), @Numero) +
                 N'; desarrollar un prototipo; evaluar su funcionamiento con datos ficticios.',
                 CASE WHEN @Piloto = 1 THEN N'Prueba de concepto en un laboratorio.'
                      WHEN @Fci = 1 THEN N'Prototipo y evaluación dentro de un proyecto FCI ficticio.'
                      ELSE N'Aplicación funcional y evaluación con participantes simulados.' END,
                 NULL, @Fecha, 1, 1);

            SET @Autor = 1;
            WHILE @Autor <= @Participantes
            BEGIN
                SET @Cedula = '98' + RIGHT('00000000' + CONVERT(varchar(8), @Numero * 10 + @Autor), 8);
                SET @Correo = 'propuesta20.' + CONVERT(varchar(2), @Numero) + '.' +
                    CONVERT(varchar(1), @Autor) + '@example.test';
                IF EXISTS (SELECT 1 FROM Personas WHERE Cedula = @Cedula OR CorreoPersonal = @Correo)
                    THROW 50204, 'Una identidad ficticia ya existe. Revise las personas antes de cargar.', 1;

                INSERT INTO Personas
                    (Cedula, Nombres, Apellidos, CorreoPersonal, CorreoInstitucional, Telefono, Activo, CarreraId)
                VALUES (@Cedula, N'Estudiante de prueba', N'Propuesta ' + CONVERT(nvarchar(2), @Numero) +
                    N' Autor ' + CONVERT(nvarchar(1), @Autor), @Correo, NULL, '0900000000', 1, @CarreraId);
                SET @PersonaId = CONVERT(int, SCOPE_IDENTITY());
                INSERT INTO Estudiantes (PersonaId, Activo) VALUES (@PersonaId, 1);
                SET @EstudianteId = CONVERT(int, SCOPE_IDENTITY());
                INSERT INTO ParticipacionesPropuestas (PropuestaId, EstudianteId, CicloAcademicoId, Activo)
                VALUES (@PropuestaId, @EstudianteId, @CicloId, 1);
                SET @Autor += 1;
            END;
        END;
        SET @Numero += 1;
    END;
    COMMIT TRANSACTION;

    SELECT S.Numero, S.Titulo, P.Id AS PropuestaId, P.EsPiloto,
        V.EsProyectoFci, V.TieneDocenteAuspiciante, S.Participantes
    FROM @Escenarios S
    JOIN VersionesPropuestas V ON V.Titulo = S.Titulo AND V.NumeroVersion = 1
    JOIN Propuestas P ON P.Id = V.PropuestaId
    ORDER BY S.Numero;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
