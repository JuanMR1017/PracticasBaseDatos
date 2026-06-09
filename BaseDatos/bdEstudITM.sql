
create database bdEstudITM
go

use bdEstudITM
go

CREATE TABLE tblEstudiante(Codigo int primary key not null,
idPRO int NOT NULL, 
nroDoc int not null,
idTDoc int not null,
Nombre varchar(50) not null, 
Apellido varchar(50)not null,
Activo bit default 1 not null,
Observac varchar(500) null)

go

insert into tblEstudiante values
(30001,10,10001000,7,'Juan P.','Aristizábal Cardona',1,'Ppto Particip'),
(30002,11,10001001,8,'Maria A.','Martinez Rios',1,'Fondo EPM'),
(30003,70,10001002,1,'Natalia','Castrillón Caguán',1,'null'),
(30004,71,10001003,1,'Rubén Dario','Soto Rivera',1,'Pruebas de todo'),
(30005,100,10001004,3,'Scott','Rangún Suteu',1,'Reserva'),
(30006,10,10001005,9,'Jazmín A.','Angarita Marín',1,'Ppto Particip'),
(30007,101,10001006,6,'José H.','Soto Diaz',1,'Suspende Matríc')

go

CREATE PROCEDURE USP_Est_BuscarXcodigo
@intCodigo int
As
BEGIN
SELECT idPRO codProg,NroDoc,idTDoc TipoDoc,Nombre,Apellido,Activo,
isnull(Observac,'') Observac
From tblEstudiante
WHERE codigo = @intCodigo
END
go

--exec USP_Est_BuscarXcodigo 30001;

CREATE PROCEDURE USP_Est_Grabar
@intldProg int,
@intNroDoc int,
@intTipoDoc int,
@strNombre varchar(50),
@strApelli varchar(50),
@bitActivo BIT,
@strObserv varchar(500)
AS
 BEGIN
    IF EXISTS(SELECT * FROM tblEstudiante
                       WHERE NroDoc = @intNroDoc)
    BEGIN
      SELECT -1 AS Rpta
        Return 
    END

    ELSE
     BEGIN
       BEGIN TRANSACTION tx
        DECLARE @intNewCode int
        Set @intNewCode = (select max(Codigo) + 1 from tblEstudiante)

    INSERT INTO tblEstudiante VALUES (@intNewCode,
    @intldProg,@intNroDoc,@intTipoDoc,
    @strNombre,@strApelli,@bitActivo,@strObserv);

    IF(@@ERROR > 0)
     BEGIN
       ROLLBACK TRANSACTION tx
       SELECT 0 AS Rpta
       Return
    END
    COMMIT TRANSACTION tx
    SELECT @intNewCode AS Rpta
    RETURN
END

END

GO

--EXEC USP_Est_Grabar 101,'70500600',1,'ANDRES','DUQUE',1,NULL;
--EXEC USP_Est_BuscarXcodigo '30008';



CREATE PROCEDURE USP_Est_Modificar
@intCodigo int,
@intldProg int,
@intNroDoc int,
@intTipoDoc int,
@strNombre varchar(50),
@strApelli varchar(50),
@bitActivo BIT,
@strObserv varchar(500)
AS
 BEGIN
    IF EXISTS(SELECT * FROM tblEstudiante
                       WHERE NroDoc = @intNroDoc and codigo <> @intCodigo)
    BEGIN
      SELECT -1 AS Rpta
        Return 
  END
  ELSE
   BEGIN
     BEGIN TRANSACTION tx
      UPDATE tblEstudiante SET
        idPRO = @intldProg ,       NroDoc = @intNroDoc,
        idTDoc = @intTipoDoc,       Nombre = @strNombre,
        Apellido = @strApelli,      Activo = @bitActivo,
        Observac = @strObserv
        WHERE Codigo = @intCodigo
       IF(@@ERROR > 0)
         BEGIN
          ROLLBACK TRANSACTION tx
       SELECT 0 AS Rpta
       Return
    END
    COMMIT TRANSACTION tx
    SELECT @intCodigo AS Rpta
    Return
  END
  END

  GO

  -- EXEC USP_Est_Modificar '30008',101,'70500600',6,'ANDRES ANTONIO','DUQUE DIAZ',1,'TEST';
--EXEC USP_Est_BuscarXcodigo '30008';

