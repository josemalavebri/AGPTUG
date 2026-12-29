
SET XACT_ABORT ON;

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

    -- No asociar una cédula y un correo que pertenezcan a personas distintas.
    IF EXISTS (
        SELECT 1
        FROM (VALUES
            ('0000000000', 'dev@correo.com'),
            ('0900000001', 'administrador@correo.com'),
            ('0900000003', 'coordinador@correo.com'),
            ('0900000004', 'revisor@correo.com'),
            ('0900000005', 'prueba@correo.com'),
            ('0920000003', 'prueba2@correo.com'),
            ('0999999997', 'revisor2@correo.com'),
            ('0997999001', 'revisor3@correo.com')
        ) AS V(Cedula, Correo)
        INNER JOIN Personas P ON P.Cedula = V.Cedula OR P.CorreoPersonal = V.Correo
        WHERE P.Cedula <> V.Cedula OR P.CorreoPersonal <> V.Correo
    )
        THROW 50005, 'La cédula y el correo existentes no corresponden a la misma persona.', 1;

    -- =====================================================
    -- 1. PERSONAS
    -- =====================================================

    INSERT INTO Personas
    (
        Cedula, Nombres, Apellidos, CorreoPersonal,
        Telefono, Activo, CarreraId
    )
    SELECT V.Cedula, V.Nombres, V.Apellidos,
           V.Correo, V.Telefono, V.Activo, 1
    FROM (VALUES
        ('0000000000', 'Dev Jose', 'Malavé',
         'dev@correo.com', '0990000009', 1),
        ('0900000001', 'Administrador Marcos', 'Falconi',
         'administrador@correo.com', '0900000001', 1),
        ('0900000003', 'Coordinador Carlos', 'Paredes Silva',
         'coordinador@correo.com', '0900000001', 1),
        ('0900000004', 'Revisor Jorge', 'Aviles',
         'revisor@correo.com', '0900000004', 1),
        ('0900000005', 'Nuevo', 'Nuevo',
         'prueba@correo.com', '0900000005', 0),
        ('0920000003', 'Prueba doss', 'Prueba doss',
         'prueba2@correo.com', '0920000003', 0),
        ('0999999997', 'Revisor Dos Jorge Dos', 'Aviles',
         'revisor2@correo.com', '0999999997', 1),
        ('0997999001', 'Revisor Tres Jorge Dos', 'Aviles',
         'revisor3@correo.com', '0999999911', 1)
    ) AS V(Cedula, Nombres, Apellidos, Correo, Telefono, Activo)
    WHERE NOT EXISTS (
        SELECT 1 FROM Personas P WHERE P.Cedula = V.Cedula
    );


    -- =====================================================
    -- 2. USUARIOS
    -- =====================================================

    INSERT INTO Usuarios
    (
        PersonaId, ContrasenaHash,
        Activo, FechaCreacion, UltimoAcceso
    )
    SELECT
        P.Id, V.ContrasenaHash,
        V.Activo, V.FechaCreacion, NULL
    FROM (VALUES
        ('0000000000',
         'AQAAAAIAAYagAAAAEM7U1ksi6OFOydFO+/PKh5rCZGSBfLEVptaUrDDb/RC2YzQipB8ckS59R3fwGKB/XQ==',
         1, '2026-12-07T15:45:26.7504591'),
        ('0900000001',
         'AQAAAAIAAYagAAAAEChXuPnjIs1vhxkGfTncLpQgVI6mvdjdxHCvMqPZOT6kcBN1r75SLEeLusTCyecjsA==',
         1, '2026-12-07T15:46:07.5485151'),
        ('0900000003',
         'AQAAAAIAAYagAAAAEKpbbUvIeJAC247o61wcGMkcP3xIV2rvRTTGFBfn64z3inemgUp3kRs5tSPEzT/E7A==',
         1, '2026-12-07T19:37:30.4834969'),
        ('0900000004',
         'AQAAAAIAAYagAAAAECAEdHBxTAwioSMQnOhMeV57ySAwwWDF4B/YSJcYDwMpinVi8V/NsFXwyhPAKRVsAQ==',
         1, '2026-12-07T19:41:39.6421254'),
        ('0900000005',
         'AQAAAAIAAYagAAAAED+WaCI5Lhew43u36wAhKkhwKSKoVXFxkryn37RsorAtLpR1RilhjU9QUwtnA7yDFw==',
         0, '2026-12-08T00:26:42.3474922'),
        ('0920000003',
         'AQAAAAIAAYagAAAAEOYlxk/qy2ztIj6Deyzc/0t5tJyb5s2DGcmn5lTIInFn5UCKSDxgNhETWLL0cRoEoQ==',
         0, '2026-12-08T01:07:45.9929067'),
        ('0999999997',
         'AQAAAAIAAYagAAAAEK+kuS/CMTD5bu7oXAza2O1ajRi+hAuGJoAJVHD17NzN7X+zS5Fqdg8V5gLY2pW0jQ==',
         1, '2026-12-09T21:08:12.0939683'),
        ('0997999001',
         'AQAAAAIAAYagAAAAEAleHv0y1amx0ETsH+Ay2AnohhJLg3ajX/C/LtVdxXGgk96lW2MN++zHHVXVQaBrYQ==',
         1, '2026-12-16T19:32:32.4422298')
    ) AS V(Cedula, ContrasenaHash, Activo, FechaCreacion)
    INNER JOIN Personas P ON P.Cedula = V.Cedula
    WHERE NOT EXISTS (
        SELECT 1 FROM Usuarios U WHERE U.PersonaId = P.Id
    );


    -- =====================================================
    -- 3. USUARIOS ROLES
    -- =====================================================

    INSERT INTO UsuariosRoles
    (
        UsuarioId, RolId, Activo,
        FechaAsignacion, FechaDesactivacion
    )
    SELECT
        U.Id, V.RolId, 1,
        V.FechaAsignacion, NULL
    FROM (VALUES
        ('0000000000', 4, '2026-12-07T15:45:26.7504591'),
        ('0900000001', 3, '2026-12-07T15:46:07.6152028'),
        ('0900000003', 2, '2026-12-07T19:37:30.5521799'),
        ('0900000004', 1, '2026-12-07T19:41:39.7028781'),
        ('0900000005', 4, '2026-12-08T00:26:42.4081139'),
        ('0920000003', 4, '2026-12-08T01:07:46.0544675'),
        ('0999999997', 1, '2026-12-09T21:08:12.1793202'),
        ('0997999001', 1, '2026-12-16T19:32:32.5022831')
    ) AS V(Cedula, RolId, FechaAsignacion)
    INNER JOIN Personas P ON P.Cedula = V.Cedula
    INNER JOIN Usuarios U ON U.PersonaId = P.Id
    WHERE NOT EXISTS (
        SELECT 1
        FROM UsuariosRoles UR
        WHERE UR.UsuarioId = U.Id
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
    WHERE P.Cedula IN ('0000000000', '0900000001', '0900000003', '0900000004',
                       '0900000005', '0920000003', '0999999997', '0997999001')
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

    SELECT @UsuarioDevId = U.Id
    FROM Usuarios U
    INNER JOIN Personas P ON P.Id = U.PersonaId
    WHERE P.Cedula = '0000000000';

    SELECT @RolDevId = Id
    FROM Roles
    WHERE Nombre = 'Dev'
      AND Activo = 1;

    IF @UsuarioDevId IS NULL
        THROW 50001, 'No existe el usuario Dev.', 1;

    IF @RolDevId IS NULL
        THROW 50002, 'No existe el rol Dev.', 1;

    -- Un usuario Dev existente puede estar desactivado por una carga anterior.
    UPDATE Personas SET Activo = 1 WHERE Cedula = '0000000000' AND Activo = 0;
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
    WHERE P.Cedula IN ('0000000000', '0900000001', '0900000003', '0900000004',
                       '0900000005', '0920000003', '0999999997', '0997999001')
    ORDER BY P.Id;

    COMMIT TRANSACTION;

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;
