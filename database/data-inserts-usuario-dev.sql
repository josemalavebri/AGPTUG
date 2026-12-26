
SET XACT_ABORT ON;

DECLARE @PersonasIdentityInsert BIT = 0;
DECLARE @UsuariosIdentityInsert BIT = 0;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Los ID de catálogos son los definidos por las migraciones de EF.
    IF NOT EXISTS (SELECT 1 FROM Carreras WHERE Id = 1)
        THROW 50003, 'No existe la carrera requerida para las personas.', 1;

    IF NOT EXISTS (SELECT 1 FROM TiposTrabajosTitulacion WHERE Id = 1)
        THROW 50004, 'No existe el tipo de trabajo requerido para los perfiles.', 1;

    IF EXISTS (
        SELECT 1
        FROM (VALUES
            (1, 'Revisor'), (2, 'Coordinador'),
            (3, 'Administrador'), (4, 'Dev')
        ) AS V(Id, Nombre)
        LEFT JOIN Roles R ON R.Id = V.Id AND R.Nombre = V.Nombre AND R.Activo = 1
        WHERE R.Id IS NULL
    )
        THROW 50006, 'Faltan roles activos o sus ID no coinciden con el script.', 1;

    -- No reutilizar ID ni datos únicos pertenecientes a otra persona o usuario.
    IF EXISTS (
        SELECT 1
        FROM (VALUES
            (1, 1, '0000000000', 'dev@correo.com'),
            (2, 2, '0900000001', 'administrador@correo.com'),
            (13, 3, '0900000003', 'coordinador@correo.com'),
            (14, 4, '0900000004', 'revisor@correo.com'),
            (15, 5, '0900000005', 'prueba@correo.com'),
            (16, 6, '0920000003', 'prueba2@correo.com'),
            (17, 7, '0999999997', 'revisor2@correo.com'),
            (22, 8, '0997999001', 'revisor3@correo.com')
        ) AS V(PersonaId, UsuarioId, Cedula, Correo)
        LEFT JOIN Personas P ON P.Id = V.PersonaId
        LEFT JOIN Usuarios U ON U.Id = V.UsuarioId
        WHERE (P.Id IS NOT NULL AND (P.Cedula <> V.Cedula OR P.CorreoPersonal <> V.Correo))
           OR (U.Id IS NOT NULL AND U.PersonaId <> V.PersonaId)
           OR EXISTS (SELECT 1 FROM Personas P2 WHERE (P2.Cedula = V.Cedula OR P2.CorreoPersonal = V.Correo) AND P2.Id <> V.PersonaId)
           OR EXISTS (SELECT 1 FROM Usuarios U2 WHERE U2.PersonaId = V.PersonaId AND U2.Id <> V.UsuarioId)
    )
        THROW 50005, 'Los ID o datos únicos existentes no coinciden con el script.', 1;

    -- =====================================================
    -- 1. PERSONAS
    -- =====================================================

    SET IDENTITY_INSERT Personas ON;
    SET @PersonasIdentityInsert = 1;

    INSERT INTO Personas
    (
        Id, Cedula, Nombres, Apellidos, CorreoPersonal,
        Telefono, Activo, CarreraId
    )
    SELECT V.Id, V.Cedula, V.Nombres, V.Apellidos,
           V.Correo, V.Telefono, V.Activo, 1
    FROM (VALUES
        (1, '0000000000', 'Dev Jose', 'Malavé',
         'dev@correo.com', '0990000009', 1),
        (2, '0900000001', 'Administrador Marcos', 'Falconi',
         'administrador@correo.com', '0900000001', 1),
        (13, '0900000003', 'Coordinador Carlos', 'Paredes Silva',
         'coordinador@correo.com', '0900000001', 1),
        (14, '0900000004', 'Revisor Jorge', 'Aviles',
         'revisor@correo.com', '0900000004', 1),
        (15, '0900000005', 'Nuevo', 'Nuevo',
         'prueba@correo.com', '0900000005', 0),
        (16, '0920000003', 'Prueba doss', 'Prueba doss',
         'prueba2@correo.com', '0920000003', 0),
        (17, '0999999997', 'Revisor Dos Jorge Dos', 'Aviles',
         'revisor2@correo.com', '0999999997', 1),
        (22, '0997999001', 'Revisor Tres Jorge Dos', 'Aviles',
         'revisor3@correo.com', '0999999911', 1)
    ) AS V(Id, Cedula, Nombres, Apellidos, Correo, Telefono, Activo)
    WHERE NOT EXISTS (
        SELECT 1 FROM Personas P WHERE P.Id = V.Id
    );

    SET IDENTITY_INSERT Personas OFF;
    SET @PersonasIdentityInsert = 0;


    -- =====================================================
    -- 2. USUARIOS
    -- =====================================================

    SET IDENTITY_INSERT Usuarios ON;
    SET @UsuariosIdentityInsert = 1;

    INSERT INTO Usuarios
    (
        Id, PersonaId, ContrasenaHash,
        Activo, FechaCreacion, UltimoAcceso
    )
    SELECT
        V.Id, V.PersonaId, V.ContrasenaHash,
        V.Activo, V.FechaCreacion, NULL
    FROM (VALUES
        (1, 1,
         'AQAAAAIAAYagAAAAEM7U1ksi6OFOydFO+/PKh5rCZGSBfLEVptaUrDDb/RC2YzQipB8ckS59R3fwGKB/XQ==',
         1, '2026-12-07T15:45:26.7504591'),
        (2, 2,
         'AQAAAAIAAYagAAAAEChXuPnjIs1vhxkGfTncLpQgVI6mvdjdxHCvMqPZOT6kcBN1r75SLEeLusTCyecjsA==',
         1, '2026-12-07T15:46:07.5485151'),
        (3, 13,
         'AQAAAAIAAYagAAAAEKpbbUvIeJAC247o61wcGMkcP3xIV2rvRTTGFBfn64z3inemgUp3kRs5tSPEzT/E7A==',
         1, '2026-12-07T19:37:30.4834969'),
        (4, 14,
         'AQAAAAIAAYagAAAAECAEdHBxTAwioSMQnOhMeV57ySAwwWDF4B/YSJcYDwMpinVi8V/NsFXwyhPAKRVsAQ==',
         1, '2026-12-07T19:41:39.6421254'),
        (5, 15,
         'AQAAAAIAAYagAAAAED+WaCI5Lhew43u36wAhKkhwKSKoVXFxkryn37RsorAtLpR1RilhjU9QUwtnA7yDFw==',
         0, '2026-12-08T00:26:42.3474922'),
        (6, 16,
         'AQAAAAIAAYagAAAAEOYlxk/qy2ztIj6Deyzc/0t5tJyb5s2DGcmn5lTIInFn5UCKSDxgNhETWLL0cRoEoQ==',
         0, '2026-12-08T01:07:45.9929067'),
        (7, 17,
         'AQAAAAIAAYagAAAAEK+kuS/CMTD5bu7oXAza2O1ajRi+hAuGJoAJVHD17NzN7X+zS5Fqdg8V5gLY2pW0jQ==',
         1, '2026-12-09T21:08:12.0939683'),
        (8, 22,
         'AQAAAAIAAYagAAAAEAleHv0y1amx0ETsH+Ay2AnohhJLg3ajX/C/LtVdxXGgk96lW2MN++zHHVXVQaBrYQ==',
         1, '2026-12-16T19:32:32.4422298')
    ) AS V(Id, PersonaId, ContrasenaHash, Activo, FechaCreacion)
    WHERE NOT EXISTS (
        SELECT 1 FROM Usuarios U WHERE U.Id = V.Id
    );

    SET IDENTITY_INSERT Usuarios OFF;
    SET @UsuariosIdentityInsert = 0;


    -- =====================================================
    -- 3. USUARIOS ROLES
    -- =====================================================

    INSERT INTO UsuariosRoles
    (
        UsuarioId, RolId, Activo,
        FechaAsignacion, FechaDesactivacion
    )
    SELECT
        V.UsuarioId, V.RolId, 1,
        V.FechaAsignacion, NULL
    FROM (VALUES
        (1, 4, '2026-12-07T15:45:26.7504591'),
        (2, 3, '2026-12-07T15:46:07.6152028'),
        (3, 2, '2026-12-07T19:37:30.5521799'),
        (4, 1, '2026-12-07T19:41:39.7028781'),
        (5, 4, '2026-12-08T00:26:42.4081139'),
        (6, 4, '2026-12-08T01:07:46.0544675'),
        (7, 1, '2026-12-09T21:08:12.1793202'),
        (8, 1, '2026-12-16T19:32:32.5022831')
    ) AS V(UsuarioId, RolId, FechaAsignacion)
    WHERE NOT EXISTS (
        SELECT 1
        FROM UsuariosRoles UR
        WHERE UR.UsuarioId = V.UsuarioId
          AND UR.RolId = V.RolId
    );


    -- =====================================================
    -- 4. PERFIL DOCENTE
    -- =====================================================

    INSERT INTO PerfilesDocentes
    (
        PersonaId,
        TipoTrabajoTitulacionId,
        TituloTercerNivel,
        TituloCuartoNivel
    )
    SELECT
        P.Id,
        1,
        'Pendiente de completar',
        NULL
    FROM Personas P
    INNER JOIN Usuarios U ON U.PersonaId = P.Id
    WHERE P.Id IN (1, 2, 13, 14, 15, 16, 17, 22)
      AND NOT EXISTS (
          SELECT 1
          FROM PerfilesDocentes PD
          WHERE PD.PersonaId = P.Id
      );


    -- =====================================================
    -- 5. ASIGNAR ROL DEV AL USUARIO DE DESARROLLO
    -- =====================================================

    DECLARE @UsuarioDevId INT;
    DECLARE @RolDevId INT;

    SELECT @UsuarioDevId = Id
    FROM Usuarios
    WHERE PersonaId = 1;

    SELECT @RolDevId = Id
    FROM Roles
    WHERE Nombre = 'Dev'
      AND Activo = 1;

    IF @UsuarioDevId IS NULL
        THROW 50001, 'No existe el usuario Dev.', 1;

    IF @RolDevId IS NULL
        THROW 50002, 'No existe el rol Dev.', 1;

    -- Un usuario Dev existente puede estar desactivado por una carga anterior.
    UPDATE Personas SET Activo = 1 WHERE Id = 1 AND Activo = 0;
    UPDATE Usuarios SET Activo = 1 WHERE Id = @UsuarioDevId AND Activo = 0;

    IF EXISTS (
        SELECT 1 FROM UsuariosRoles
        WHERE UsuarioId = @UsuarioDevId AND RolId = @RolDevId AND Activo = 0
    )
        UPDATE UsuariosRoles
        SET Activo = 1, FechaAsignacion = SYSUTCDATETIME(), FechaDesactivacion = NULL
        WHERE UsuarioId = @UsuarioDevId AND RolId = @RolDevId;

    IF NOT EXISTS (
        SELECT 1
        FROM UsuariosRoles
        WHERE UsuarioId = @UsuarioDevId
          AND RolId = @RolDevId
    )
    BEGIN
        INSERT INTO UsuariosRoles
        (
            UsuarioId, RolId, Activo,
            FechaAsignacion, FechaDesactivacion
        )
        VALUES
        (
            @UsuarioDevId, @RolDevId, 1,
            SYSUTCDATETIME(), NULL
        );
    END;


    -- =====================================================
    -- 6. VERIFICACION GENERAL
    -- =====================================================

    SELECT
        P.Id AS PersonaId,
        P.Nombres,
        P.Apellidos,
        U.Id AS UsuarioId,
        U.Activo AS UsuarioActivo,
        PD.Id AS PerfilDocenteId,
        PD.TipoTrabajoTitulacionId,
        PD.TituloTercerNivel,
        PD.TituloCuartoNivel
    FROM Personas P
    INNER JOIN Usuarios U
        ON U.PersonaId = P.Id
    LEFT JOIN PerfilesDocentes PD
        ON PD.PersonaId = P.Id
    WHERE P.Id IN (1, 2, 13, 14, 15, 16, 17, 22)
    ORDER BY P.Id;

    COMMIT TRANSACTION;

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    IF @PersonasIdentityInsert = 1
        SET IDENTITY_INSERT Personas OFF;
    IF @UsuariosIdentityInsert = 1
        SET IDENTITY_INSERT Usuarios OFF;

    THROW;

END CATCH;
