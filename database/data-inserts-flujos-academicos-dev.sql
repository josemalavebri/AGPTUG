-- Datos ficticios de desarrollo. Ejecutar después de data-inserts-usuario-dev.sql
-- sobre una base con las migraciones aplicadas. El script es repetible
-- mientras se mantenga el mismo ciclo vigente.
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

    IF NOT EXISTS (SELECT 1 FROM Carreras WHERE Id = 1)
        THROW 50101, 'Falta la carrera 1.', 1;
    IF EXISTS (SELECT 1 FROM (VALUES (1), (2)) AS V(Id)
               LEFT JOIN EstadosCiclo E ON E.Id = V.Id WHERE E.Id IS NULL)
        THROW 50111, 'Faltan estados de ciclo.', 1;
    IF EXISTS (SELECT 1 FROM (VALUES (1), (2), (3), (4), (5), (6)) AS V(Id)
               LEFT JOIN SublineasInvestigacion S ON S.Id = V.Id AND S.Activo = 1
               WHERE S.Id IS NULL)
        THROW 50102, 'Faltan sublíneas de investigación activas.', 1;
    IF EXISTS (SELECT 1 FROM (VALUES (1), (2), (3)) AS V(Id)
               LEFT JOIN EstadosAsignaciones E ON E.Id = V.Id WHERE E.Id IS NULL)
        THROW 50103, 'Faltan estados de asignación.', 1;
    IF EXISTS (SELECT 1 FROM (VALUES (1), (2), (3), (4), (5), (6)) AS V(Id)
               LEFT JOIN EstadosRevisiones E ON E.Id = V.Id WHERE E.Id IS NULL)
        THROW 50104, 'Faltan estados de revisión.', 1;
    IF EXISTS (SELECT 1 FROM (VALUES
        ('revisor@correo.com'), ('revisor2@correo.com'), ('revisor3@correo.com')
    ) AS V(Correo)
    LEFT JOIN Personas P ON P.CorreoPersonal = V.Correo AND P.Activo = 1
    LEFT JOIN Usuarios U ON U.PersonaId = P.Id AND U.Activo = 1
    LEFT JOIN UsuariosRoles UR ON UR.UsuarioId = U.Id AND UR.RolId = 1 AND UR.Activo = 1
    WHERE UR.UsuarioId IS NULL)
        THROW 50105, 'Ejecute primero el seed de usuarios con revisores activos.', 1;

    DECLARE @EstudiantesSeed TABLE (
        Cedula varchar(10) PRIMARY KEY,
        Nombres nvarchar(100), Apellidos nvarchar(100),
        Correo varchar(150), CorreoInstitucional varchar(150), Telefono varchar(10)
    );
    INSERT INTO @EstudiantesSeed VALUES
        ('0910000001', N'Camila', N'Vélez Andrade', 'estudiante01@example.test', 'estudiante01@universidad.test', '0980000001'),
        ('0910000002', N'Mateo', N'Rivas Ponce', 'estudiante02@example.test', 'estudiante02@universidad.test', '0980000002'),
        ('0910000003', N'Valentina', N'Acosta León', 'estudiante03@example.test', 'estudiante03@universidad.test', '0980000003'),
        ('0910000004', N'Sebastián', N'Quintero Díaz', 'estudiante04@example.test', 'estudiante04@universidad.test', '0980000004'),
        ('0910000005', N'Isabella', N'Navarro Cruz', 'estudiante05@example.test', 'estudiante05@universidad.test', '0980000005'),
        ('0910000006', N'Nicolás', N'Gómez Rivera', 'estudiante06@example.test', 'estudiante06@universidad.test', '0980000006'),
        ('0910000007', N'Daniela', N'Castro Molina', 'estudiante07@example.test', 'estudiante07@universidad.test', '0980000007'),
        ('0910000008', N'Emilio', N'Bermúdez Soto', 'estudiante08@example.test', 'estudiante08@universidad.test', '0980000008');

    IF EXISTS (
        SELECT 1 FROM @EstudiantesSeed S
        JOIN Personas P ON P.Cedula = S.Cedula OR P.CorreoPersonal = S.Correo
            OR P.CorreoInstitucional = S.CorreoInstitucional
        WHERE P.Cedula <> S.Cedula OR P.CorreoPersonal <> S.Correo
            OR (P.CorreoInstitucional IS NOT NULL AND P.CorreoInstitucional <> S.CorreoInstitucional)
    ) THROW 50106, 'Una cédula o correo de estudiante pertenece a otra persona.', 1;

    INSERT INTO Personas (Cedula, Nombres, Apellidos, CorreoPersonal, CorreoInstitucional, Telefono, Activo, CarreraId)
    SELECT S.Cedula, S.Nombres, S.Apellidos, S.Correo, S.CorreoInstitucional, S.Telefono, 1, 1
    FROM @EstudiantesSeed S
    WHERE NOT EXISTS (SELECT 1 FROM Personas P WHERE P.Cedula = S.Cedula);

    UPDATE P SET CorreoInstitucional = S.CorreoInstitucional, Activo = 1
    FROM Personas P JOIN @EstudiantesSeed S ON S.Cedula = P.Cedula
    WHERE P.CorreoInstitucional IS NULL OR P.Activo = 0;

    INSERT INTO Estudiantes (PersonaId, Activo)
    SELECT P.Id, 1 FROM @EstudiantesSeed S
    JOIN Personas P ON P.Cedula = S.Cedula
    WHERE NOT EXISTS (SELECT 1 FROM Estudiantes E WHERE E.PersonaId = P.Id);

    UPDATE E SET Activo = 1
    FROM Estudiantes E JOIN Personas P ON P.Id = E.PersonaId
    JOIN @EstudiantesSeed S ON S.Cedula = P.Cedula
    WHERE E.Activo = 0;

    -- Un piloto cerrado sirve de antecedente para el ciclo vigente.
    IF NOT EXISTS (SELECT 1 FROM CiclosAcademicos WHERE Nombre = N'DEV 2026-A')
        INSERT INTO CiclosAcademicos (Nombre, FechaInicio, FechaFin, EstadoCicloId)
        VALUES (N'DEV 2026-A', '2026-04-01', '2026-09-30', 2);
    DECLARE @CicloAnteriorId int = (SELECT Id FROM CiclosAcademicos WHERE Nombre = N'DEV 2026-A');
    IF (SELECT EstadoCicloId FROM CiclosAcademicos WHERE Id = @CicloAnteriorId) <> 2
        THROW 50107, 'El ciclo DEV 2026-A debe estar cerrado.', 1;

    DECLARE @CicloVigenteId int = (SELECT TOP (1) Id FROM CiclosAcademicos WHERE EstadoCicloId = 1 ORDER BY Id);
    IF @CicloVigenteId IS NULL
    BEGIN
        IF EXISTS (SELECT 1 FROM CiclosAcademicos WHERE Nombre = N'DEV 2026-B')
            THROW 50108, 'El ciclo DEV 2026-B ya existe sin estar vigente.', 1;
        INSERT INTO CiclosAcademicos (Nombre, FechaInicio, FechaFin, EstadoCicloId)
        VALUES (N'DEV 2026-B', '2026-10-01', '2027-03-31', 1);
        SET @CicloVigenteId = CONVERT(int, SCOPE_IDENTITY());
    END;
    IF (SELECT FechaInicio FROM CiclosAcademicos WHERE Id = @CicloVigenteId) <=
       (SELECT FechaFin FROM CiclosAcademicos WHERE Id = @CicloAnteriorId)
        THROW 50112, 'El ciclo vigente debe comenzar después del piloto cerrado.', 1;

    -- Estados cubiertos: asignación 1, 2 y 3; revisión 1 a 6.
    -- La propuesta DERIVADA conserva una revisión de v1 y otra de v2.
    DECLARE @Escenarios TABLE (
        Orden int PRIMARY KEY, Codigo varchar(12) UNIQUE,
        Titulo nvarchar(250), CicloId int, EsPiloto bit,
        Antecedente varchar(12) NULL, SublineaId int,
        EsFci bit, TieneDocente bit, RevisorCorreo varchar(150),
        EstadoAsignacionId int, EstadoRevisionId int
    );
    INSERT INTO @Escenarios VALUES
        (1, 'PILOTO', N'[DEV] Plataforma piloto de seguimiento académico', @CicloAnteriorId, 1, NULL, 1, 0, 1, 'revisor@correo.com', 2, 5),
        (2, 'DERIVADA', N'[DEV] Extensión del piloto para alertas tempranas', @CicloVigenteId, 0, 'PILOTO', 2, 0, 1, 'revisor@correo.com', 2, 4),
        (3, 'PENDIENTE', N'[DEV] Registro de proyectos de vinculación', @CicloVigenteId, 0, NULL, 3, 0, 0, 'revisor2@correo.com', 1, 1),
        (4, 'PROCESO', N'[DEV] Monitoreo de redes del campus', @CicloVigenteId, 0, NULL, 4, 0, 0, 'revisor2@correo.com', 2, 2),
        (5, 'CAMBIO', N'[DEV] Auditoría de seguridad informática', @CicloVigenteId, 0, NULL, 6, 0, 0, 'revisor2@correo.com', 3, 3),
        (6, 'APROBADA', N'[DEV] Modelo FCI de análisis de datos', @CicloVigenteId, 0, NULL, 2, 1, 1, 'revisor3@correo.com', 2, 5),
        (7, 'RECHAZADA', N'[DEV] Repositorio de experiencias académicas', @CicloVigenteId, 0, NULL, 5, 0, 0, 'revisor3@correo.com', 2, 6);

    DECLARE @PropuestasSeed TABLE (Codigo varchar(12) PRIMARY KEY, PropuestaId int);
    DECLARE @Codigo varchar(12), @Titulo nvarchar(250), @CicloId int, @EsPiloto bit,
            @Antecedente varchar(12), @SublineaId int, @EsFci bit, @TieneDocente bit,
            @PropuestaId int, @AntecedenteId int, @FechaBase datetime2;
    DECLARE propuestas_cursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT Codigo, Titulo, CicloId, EsPiloto, Antecedente, SublineaId, EsFci, TieneDocente
        FROM @Escenarios ORDER BY Orden;
    OPEN propuestas_cursor;
    FETCH NEXT FROM propuestas_cursor INTO @Codigo, @Titulo, @CicloId, @EsPiloto, @Antecedente, @SublineaId, @EsFci, @TieneDocente;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @AntecedenteId = (SELECT PropuestaId FROM @PropuestasSeed WHERE Codigo = @Antecedente);
        SET @FechaBase = DATEADD(day, 20, CONVERT(datetime2,
            (SELECT FechaInicio FROM CiclosAcademicos WHERE Id = @CicloId)));
        SET @PropuestaId = (SELECT TOP (1) PropuestaId FROM VersionesPropuestas
                            WHERE Titulo = @Titulo AND NumeroVersion = 1 ORDER BY Id);
        IF @PropuestaId IS NULL
        BEGIN
            INSERT INTO Propuestas (CicloAcademicoId, EsPiloto, PropuestaPilotoAntecedenteId, FechaRegistro, Activo)
            VALUES (@CicloId, @EsPiloto, @AntecedenteId, @FechaBase, 1);
            SET @PropuestaId = CONVERT(int, SCOPE_IDENTITY());
            INSERT INTO VersionesPropuestas
                (PropuestaId, NumeroVersion, VersionAnteriorId, SublineaInvestigacionId,
                 DocenteAuspicia, TieneDocenteAuspiciante, EsProyectoFci, NombreFci,
                 Titulo, ObjetivoGeneral, ObjetivosEspecificos, Alcance, Documento,
                 FechaCreacion, EsActual, Activo)
            VALUES
                (@PropuestaId, 1, NULL, @SublineaId,
                 CASE WHEN @TieneDocente = 1 THEN N'María Fernanda Cedeño López' ELSE N'' END,
                 @TieneDocente, @EsFci,
                 CASE WHEN @EsFci = 1 THEN N'Análisis de datos para la gestión universitaria' ELSE NULL END,
                 @Titulo, N'Diseñar y evaluar una solución académica para el escenario de prueba.',
                 N'Analizar necesidades; construir un prototipo; validar los resultados.',
                 N'Prototipo funcional y evaluación con datos ficticios.', NULL,
                 DATEADD(day, 1, @FechaBase), 1, 1);
        END
        ELSE IF EXISTS (SELECT 1 FROM Propuestas P WHERE P.Id = @PropuestaId AND
                        (P.CicloAcademicoId <> @CicloId OR P.EsPiloto <> @EsPiloto OR
                         ISNULL(P.PropuestaPilotoAntecedenteId, 0) <> ISNULL(@AntecedenteId, 0)))
            THROW 50109, 'Una propuesta DEV existente no coincide con su escenario.', 1;
        INSERT INTO @PropuestasSeed VALUES (@Codigo, @PropuestaId);
        FETCH NEXT FROM propuestas_cursor INTO @Codigo, @Titulo, @CicloId, @EsPiloto, @Antecedente, @SublineaId, @EsFci, @TieneDocente;
    END;
    CLOSE propuestas_cursor;
    DEALLOCATE propuestas_cursor;

    -- Cada estudiante participa una sola vez por ciclo; la derivada tiene dos participantes.
    DECLARE @Participantes TABLE (Codigo varchar(12), Cedula varchar(10));
    INSERT INTO @Participantes VALUES
        ('PILOTO', '0910000001'), ('DERIVADA', '0910000001'), ('DERIVADA', '0910000002'),
        ('PENDIENTE', '0910000003'), ('PROCESO', '0910000004'),
        ('CAMBIO', '0910000005'), ('APROBADA', '0910000006'),
        ('RECHAZADA', '0910000007'), ('APROBADA', '0910000008');
    IF EXISTS (
        SELECT 1 FROM @Participantes S
        JOIN @PropuestasSeed PS ON PS.Codigo = S.Codigo
        JOIN Propuestas PR ON PR.Id = PS.PropuestaId
        JOIN Personas P ON P.Cedula = S.Cedula
        JOIN Estudiantes E ON E.PersonaId = P.Id
        JOIN ParticipacionesPropuestas PP ON PP.EstudianteId = E.Id AND PP.CicloAcademicoId = PR.CicloAcademicoId
        WHERE PP.PropuestaId <> PR.Id AND PP.Activo = 1
    ) THROW 50110, 'Un estudiante DEV ya participa en otra propuesta del mismo ciclo.', 1;
    INSERT INTO ParticipacionesPropuestas (PropuestaId, EstudianteId, CicloAcademicoId, Activo)
    SELECT PS.PropuestaId, E.Id, PR.CicloAcademicoId, 1
    FROM @Participantes S
    JOIN @PropuestasSeed PS ON PS.Codigo = S.Codigo
    JOIN Propuestas PR ON PR.Id = PS.PropuestaId
    JOIN Personas P ON P.Cedula = S.Cedula
    JOIN Estudiantes E ON E.PersonaId = P.Id
    WHERE NOT EXISTS (SELECT 1 FROM ParticipacionesPropuestas PP
                      WHERE PP.PropuestaId = PS.PropuestaId AND PP.EstudianteId = E.Id
                        AND PP.CicloAcademicoId = PR.CicloAcademicoId);

    -- La corrección de la derivada conserva v1 como historial y deja v2 actual.
    DECLARE @DerivadaId int = (SELECT PropuestaId FROM @PropuestasSeed WHERE Codigo = 'DERIVADA');
    DECLARE @VersionAnteriorId int = (SELECT Id FROM VersionesPropuestas WHERE PropuestaId = @DerivadaId AND NumeroVersion = 1);
    IF NOT EXISTS (SELECT 1 FROM VersionesPropuestas WHERE PropuestaId = @DerivadaId AND NumeroVersion = 2)
    BEGIN
        UPDATE VersionesPropuestas SET EsActual = 0 WHERE Id = @VersionAnteriorId;
        INSERT INTO VersionesPropuestas
            (PropuestaId, NumeroVersion, VersionAnteriorId, SublineaInvestigacionId,
             DocenteAuspicia, TieneDocenteAuspiciante, EsProyectoFci, NombreFci,
             Titulo, ObjetivoGeneral, ObjetivosEspecificos, Alcance, Documento,
             FechaCreacion, EsActual, Activo)
        VALUES
            (@DerivadaId, 2, @VersionAnteriorId, 2,
             N'María Fernanda Cedeño López', 1, 0, NULL,
             N'[DEV] Extensión del piloto para alertas tempranas: versión corregida',
             N'Mejorar las alertas tempranas a partir de la observación académica.',
             N'Ajustar el modelo; validar alertas; documentar resultados.',
             N'Prototipo corregido y evaluación con datos ficticios.', NULL,
             DATEADD(day, 28, CONVERT(datetime2,
                 (SELECT FechaInicio FROM CiclosAcademicos WHERE Id = @CicloVigenteId))), 1, 1);
    END;

    INSERT INTO Asignaciones
        (PropuestaId, UsuarioId, EstadoAsignacionId, Activo, FechaAsignacion, FechaFinalizacion)
    SELECT PS.PropuestaId, U.Id, S.EstadoAsignacionId, 1,
           DATEADD(day, 22, CONVERT(datetime2, C.FechaInicio)), NULL
    FROM @Escenarios S
    JOIN @PropuestasSeed PS ON PS.Codigo = S.Codigo
    JOIN CiclosAcademicos C ON C.Id = S.CicloId
    JOIN Personas P ON P.CorreoPersonal = S.RevisorCorreo
    JOIN Usuarios U ON U.PersonaId = P.Id
    WHERE NOT EXISTS (SELECT 1 FROM Asignaciones A
                      WHERE A.PropuestaId = PS.PropuestaId AND A.UsuarioId = U.Id);

    -- La revisión de v1 de DERIVADA queda pendiente de corrección del estudiante;
    -- la revisión actual de v2 está en proceso.
    DECLARE @RevisionesSeed TABLE (Codigo varchar(12), NumeroVersion int, EstadoId int, Observacion nvarchar(4000));
    INSERT INTO @RevisionesSeed
    SELECT Codigo, 1, EstadoRevisionId, N'Estado inicial del escenario ' + Codigo + N'.'
    FROM @Escenarios;
    INSERT INTO @RevisionesSeed VALUES
        ('DERIVADA', 2, 2, N'La versión corregida se encuentra en revisión.');
    INSERT INTO Revisiones (VersionPropuestaId, AsignacionId, EstadoRevisionId, Activo, FechaRevision)
    SELECT V.Id, A.Id, RS.EstadoId, 1,
           DATEADD(day, CASE WHEN RS.NumeroVersion = 2 THEN 29 ELSE 23 END,
               CONVERT(datetime2, C.FechaInicio))
    FROM @RevisionesSeed RS
    JOIN @PropuestasSeed PS ON PS.Codigo = RS.Codigo
    JOIN Propuestas PR ON PR.Id = PS.PropuestaId
    JOIN CiclosAcademicos C ON C.Id = PR.CicloAcademicoId
    JOIN VersionesPropuestas V ON V.PropuestaId = PS.PropuestaId AND V.NumeroVersion = RS.NumeroVersion
    JOIN @Escenarios S ON S.Codigo = RS.Codigo
    JOIN Personas P ON P.CorreoPersonal = S.RevisorCorreo
    JOIN Usuarios U ON U.PersonaId = P.Id
    JOIN Asignaciones A ON A.PropuestaId = PS.PropuestaId AND A.UsuarioId = U.Id
    WHERE NOT EXISTS (SELECT 1 FROM Revisiones R
                      WHERE R.AsignacionId = A.Id AND R.VersionPropuestaId = V.Id AND R.EstadoRevisionId = RS.EstadoId);

    INSERT INTO Observaciones (RevisionId, Contenido, FechaObservacion)
    SELECT R.Id, RS.Observacion, DATEADD(minute, 1, R.FechaRevision)
    FROM @RevisionesSeed RS
    JOIN @PropuestasSeed PS ON PS.Codigo = RS.Codigo
    JOIN VersionesPropuestas V ON V.PropuestaId = PS.PropuestaId AND V.NumeroVersion = RS.NumeroVersion
    JOIN Revisiones R ON R.VersionPropuestaId = V.Id AND R.EstadoRevisionId = RS.EstadoId
    WHERE NOT EXISTS (SELECT 1 FROM Observaciones O WHERE O.RevisionId = R.Id AND O.Contenido = RS.Observacion);

    SELECT S.Codigo, PR.Id AS PropuestaId, S.Titulo, PR.EsPiloto,
           PR.PropuestaPilotoAntecedenteId, EA.Nombre AS EstadoAsignacion,
           ER.Nombre AS EstadoRevision, V.NumeroVersion
    FROM @Escenarios S
    JOIN @PropuestasSeed PS ON PS.Codigo = S.Codigo
    JOIN Propuestas PR ON PR.Id = PS.PropuestaId
    JOIN VersionesPropuestas V ON V.PropuestaId = PR.Id AND V.EsActual = 1
    JOIN Asignaciones A ON A.PropuestaId = PR.Id
    JOIN EstadosAsignaciones EA ON EA.Id = A.EstadoAsignacionId
    JOIN Revisiones R ON R.AsignacionId = A.Id AND R.VersionPropuestaId = V.Id
    JOIN EstadosRevisiones ER ON ER.Id = R.EstadoRevisionId
    ORDER BY S.Orden;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
