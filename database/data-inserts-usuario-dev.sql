
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

-- Identificadores ficticios de desarrollo: 0900000000 para Dev;
-- 0900000001 Administrador, 0002 Coordinador, 0003-0005 Revisores
-- y 0006-0007 cuentas de prueba activas. El teléfono termina con
-- el mismo dígito que la cédula para facilitar la identificación.
-- Ejecutar sobre una base de desarrollo nueva: esta carga no renumera
-- personas creadas por versiones anteriores del script.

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
            ('0900000000', 'dev@correo.com'),
            ('0900000001', 'administrador@correo.com'),
            ('0900000002', 'coordinador@correo.com'),
            ('0900000003', 'revisor@correo.com'),
            ('0900000004', 'revisor2@correo.com'),
            ('0900000005', 'revisor3@correo.com'),
            ('0900000006', 'prueba@correo.com'),
            ('0900000007', 'prueba2@correo.com')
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
        ('0900000000', 'Daniel Andrés', 'Mendoza Vera',
         'dev@correo.com', '0990000000', 1),
        ('0900000001', 'María Fernanda', 'Cedeño López',
         'administrador@correo.com', '0990000001', 1),
        ('0900000002', 'Carlos Eduardo', 'Paredes Silva',
         'coordinador@correo.com', '0990000002', 1),
        ('0900000003', 'Jorge Luis', 'Ávila Torres',
         'revisor@correo.com', '0990000003', 1),
        ('0900000004', 'Sofía Isabel', 'Vera Andrade',
         'revisor2@correo.com', '0990000004', 1),
        ('0900000005', 'Ricardo Andrés', 'Salazar Núñez',
         'revisor3@correo.com', '0990000005', 1),
        ('0900000006', 'Elena Patricia', 'Zambrano Ruiz',
         'prueba@correo.com', '0990000006', 1),
        ('0900000007', 'Luis Alberto', 'Mora Castillo',
         'prueba2@correo.com', '0990000007', 1)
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
        ('0900000000',
         'AQAAAAIAAYagAAAAEM7U1ksi6OFOydFO+/PKh5rCZGSBfLEVptaUrDDb/RC2YzQipB8ckS59R3fwGKB/XQ==',
         1, '2026-12-07T15:45:26.7504591'),
        ('0900000001',
         'AQAAAAIAAYagAAAAEChXuPnjIs1vhxkGfTncLpQgVI6mvdjdxHCvMqPZOT6kcBN1r75SLEeLusTCyecjsA==',
         1, '2026-12-07T15:46:07.5485151'),
        ('0900000002',
         'AQAAAAIAAYagAAAAEKpbbUvIeJAC247o61wcGMkcP3xIV2rvRTTGFBfn64z3inemgUp3kRs5tSPEzT/E7A==',
         1, '2026-12-07T19:37:30.4834969'),
        ('0900000003',
         'AQAAAAIAAYagAAAAECAEdHBxTAwioSMQnOhMeV57ySAwwWDF4B/YSJcYDwMpinVi8V/NsFXwyhPAKRVsAQ==',
         1, '2026-12-07T19:41:39.6421254'),
        ('0900000004',
         'AQAAAAIAAYagAAAAEK+kuS/CMTD5bu7oXAza2O1ajRi+hAuGJoAJVHD17NzN7X+zS5Fqdg8V5gLY2pW0jQ==',
         1, '2026-12-09T21:08:12.0939683'),
        ('0900000005',
         'AQAAAAIAAYagAAAAEAleHv0y1amx0ETsH+Ay2AnohhJLg3ajX/C/LtVdxXGgk96lW2MN++zHHVXVQaBrYQ==',
         1, '2026-12-16T19:32:32.4422298'),
        ('0900000006',
         'AQAAAAIAAYagAAAAED+WaCI5Lhew43u36wAhKkhwKSKoVXFxkryn37RsorAtLpR1RilhjU9QUwtnA7yDFw==',
         1, '2026-12-08T00:26:42.3474922'),
        ('0900000007',
         'AQAAAAIAAYagAAAAEOYlxk/qy2ztIj6Deyzc/0t5tJyb5s2DGcmn5lTIInFn5UCKSDxgNhETWLL0cRoEoQ==',
         1, '2026-12-08T01:07:45.9929067')
    ) AS V(Cedula, ContrasenaHash, Activo, FechaCreacion)
    INNER JOIN Personas P ON P.Cedula = V.Cedula
    WHERE NOT EXISTS (
        SELECT 1 FROM Usuarios U WHERE U.PersonaId = P.Id
    );

    -- Esta carga de desarrollo mantiene activas las ocho cuentas semilla.
    UPDATE P SET Activo = 1
    FROM Personas P
    WHERE P.CorreoPersonal IN ('dev@correo.com', 'administrador@correo.com',
        'coordinador@correo.com', 'revisor@correo.com', 'revisor2@correo.com',
        'revisor3@correo.com', 'prueba@correo.com', 'prueba2@correo.com')
      AND P.Activo = 0;
    UPDATE U SET Activo = 1
    FROM Usuarios U JOIN Personas P ON P.Id = U.PersonaId
    WHERE P.CorreoPersonal IN ('dev@correo.com', 'administrador@correo.com',
        'coordinador@correo.com', 'revisor@correo.com', 'revisor2@correo.com',
        'revisor3@correo.com', 'prueba@correo.com', 'prueba2@correo.com')
      AND U.Activo = 0;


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
        ('0900000000', 4, '2026-12-07T15:45:26.7504591'),
        ('0900000001', 3, '2026-12-07T15:46:07.6152028'),
        ('0900000002', 2, '2026-12-07T19:37:30.5521799'),
        ('0900000003', 1, '2026-12-07T19:41:39.7028781'),
        ('0900000004', 1, '2026-12-09T21:08:12.1793202'),
        ('0900000005', 1, '2026-12-16T19:32:32.5022831'),
        ('0900000006', 4, '2026-12-08T00:26:42.4081139'),
        ('0900000007', 4, '2026-12-08T01:07:46.0544675')
    ) AS V(Cedula, RolId, FechaAsignacion)
    INNER JOIN Personas P ON P.Cedula = V.Cedula
    INNER JOIN Usuarios U ON U.PersonaId = P.Id
    WHERE NOT EXISTS (
        SELECT 1
        FROM UsuariosRoles UR
        WHERE UR.UsuarioId = U.Id
          AND UR.RolId = V.RolId
    );

    UPDATE UR SET Activo = 1, FechaDesactivacion = NULL
    FROM UsuariosRoles UR
    JOIN Usuarios U ON U.Id = UR.UsuarioId
    JOIN Personas P ON P.Id = U.PersonaId
    JOIN (VALUES
        ('dev@correo.com', 4), ('administrador@correo.com', 3),
        ('coordinador@correo.com', 2), ('revisor@correo.com', 1),
        ('revisor2@correo.com', 1), ('revisor3@correo.com', 1),
        ('prueba@correo.com', 4), ('prueba2@correo.com', 4)
    ) AS V(Correo, RolId) ON V.Correo = P.CorreoPersonal AND V.RolId = UR.RolId
    WHERE UR.Activo = 0;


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
    WHERE P.Cedula IN ('0900000000', '0900000001', '0900000002', '0900000003',
                       '0900000004', '0900000005', '0900000006', '0900000007')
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
    WHERE P.Cedula = '0900000000';

    SELECT @RolDevId = Id
    FROM Roles
    WHERE Nombre = 'Dev'
      AND Activo = 1;

    IF @UsuarioDevId IS NULL
        THROW 50001, 'No existe el usuario Dev.', 1;

    IF @RolDevId IS NULL
        THROW 50002, 'No existe el rol Dev.', 1;

    -- Un usuario Dev existente puede estar desactivado por una carga anterior.
    UPDATE Personas SET Activo = 1 WHERE Cedula = '0900000000' AND Activo = 0;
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
        P.Cedula,
        P.Nombres,
        P.Apellidos,
        P.CorreoPersonal,
        P.Telefono,
        U.Id AS UsuarioId,
        U.Activo AS UsuarioActivo,
        R.Nombre AS Rol,
        PD.Id AS PerfilDocenteId,
        PD.TipoTrabajoTitulacionId,
        PD.TituloTercerNivel,
        PD.TituloCuartoNivel
    FROM Personas P
    INNER JOIN Usuarios U
        ON U.PersonaId = P.Id
    LEFT JOIN UsuariosRoles UR
        ON UR.UsuarioId = U.Id AND UR.Activo = 1
    LEFT JOIN Roles R
        ON R.Id = UR.RolId
    LEFT JOIN PerfilesDocentes PD
        ON PD.PersonaId = P.Id
    WHERE P.Cedula IN ('0900000000', '0900000001', '0900000002', '0900000003',
                       '0900000004', '0900000005', '0900000006', '0900000007')
    ORDER BY P.Cedula;

    COMMIT TRANSACTION;

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;
