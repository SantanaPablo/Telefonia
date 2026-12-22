-- Telefonía | Modelo relacional para importar en MySQL Workbench
-- MySQL 8.0.16+ / InnoDB. Borrador sin datos. Usar en un esquema vacío.
-- No crea ni selecciona una base, ni borra tablas. No ejecutar sobre producción.
-- Las relaciones físicas corresponden al mapa. Las vigencias se interpretan como [desde,hasta).
-- La aplicación debe validar los solapamientos y el único período abierto cuando corresponda,
-- crear el IMEI principal junto con cada equipo y garantizar la coherencia entre movimiento,
-- estado y documento origen. El límite de dos IMEI no limita las líneas activas por equipo.
-- Versión 2. Esquema inicial, no es una migración desde la versión anterior.
-- imeiPrincipal obligatorio e imeiSecundario opcional. Conservar como cadenas de 15 dígitos.
-- Los índices únicos son independientes. Tanto la API como el importador deben verificar
-- los dos valores contra ambas columnas en altas y cambios, serializando esas escrituras.
-- Los tipos y la obligatoriedad de los campos se proponen para revisión.

CREATE TABLE `Prestador` (
  `prestadorId` BIGINT NOT NULL AUTO_INCREMENT,
  `nombre` VARCHAR(180) NOT NULL,
  PRIMARY KEY (`prestadorId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `PlanServicio` (
  `planId` BIGINT NOT NULL AUTO_INCREMENT,
  `prestadorId` BIGINT NOT NULL,
  `nombreServicio` VARCHAR(180) NOT NULL,
  PRIMARY KEY (`planId`),
  CONSTRAINT `fk_PlanServicio_prestadorId` FOREIGN KEY (`prestadorId`) REFERENCES `Prestador` (`prestadorId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Linea` (
  `lineaId` BIGINT NOT NULL AUTO_INCREMENT,
  `numero` VARCHAR(24) NOT NULL,
  `estadoServicio` VARCHAR(180) NOT NULL,
  PRIMARY KEY (`lineaId`),
  UNIQUE (`numero`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `LineaPlan` (
  `lineaPlanId` BIGINT NOT NULL AUTO_INCREMENT,
  `planId` BIGINT NOT NULL,
  `lineaId` BIGINT NOT NULL,
  `desde` DATETIME(6) NOT NULL,
  `hasta` DATETIME(6) NULL,
  PRIMARY KEY (`lineaPlanId`),
  CONSTRAINT `fk_LineaPlan_planId` FOREIGN KEY (`planId`) REFERENCES `PlanServicio` (`planId`),
  CONSTRAINT `fk_LineaPlan_lineaId` FOREIGN KEY (`lineaId`) REFERENCES `Linea` (`lineaId`),
  CHECK (`hasta` IS NULL OR `hasta` >= `desde`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Empleado` (
  `empleadoId` BIGINT NOT NULL AUTO_INCREMENT,
  `legajo` VARCHAR(180) NOT NULL,
  `nombre` VARCHAR(180) NOT NULL,
  `apellido` VARCHAR(180) NOT NULL,
  `correo` VARCHAR(180) NULL,
  PRIMARY KEY (`empleadoId`),
  UNIQUE (`legajo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `ContextoEmpleado` (
  `contextoId` BIGINT NOT NULL AUTO_INCREMENT,
  `empleadoId` BIGINT NOT NULL,
  `cargo` VARCHAR(180) NULL,
  `sector` VARCHAR(180) NULL,
  `base` VARCHAR(180) NULL,
  `gerencia` VARCHAR(180) NULL,
  `ceco` VARCHAR(180) NULL,
  `cabecera` VARCHAR(180) NULL,
  `desde` DATETIME(6) NOT NULL,
  `hasta` DATETIME(6) NULL,
  PRIMARY KEY (`contextoId`),
  CONSTRAINT `fk_ContextoEmpleado_empleadoId` FOREIGN KEY (`empleadoId`) REFERENCES `Empleado` (`empleadoId`),
  CHECK (`hasta` IS NULL OR `hasta` >= `desde`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Marca` (
  `marcaId` BIGINT NOT NULL AUTO_INCREMENT,
  `nombre` VARCHAR(180) NOT NULL,
  PRIMARY KEY (`marcaId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Modelo` (
  `modeloId` BIGINT NOT NULL AUTO_INCREMENT,
  `marcaId` BIGINT NOT NULL,
  `nombre` VARCHAR(180) NOT NULL,
  `grupo` VARCHAR(180) NOT NULL,
  PRIMARY KEY (`modeloId`),
  CONSTRAINT `fk_Modelo_marcaId` FOREIGN KEY (`marcaId`) REFERENCES `Marca` (`marcaId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Dispositivo` (
  `dispositivoId` BIGINT NOT NULL AUTO_INCREMENT,
  `modeloId` BIGINT NOT NULL,
  `imeiPrincipal` VARCHAR(15) NOT NULL,
  `imeiSecundario` VARCHAR(15) NULL,
  `numeroInterno` VARCHAR(180) NULL,
  `propietario` VARCHAR(180) NOT NULL,
  `fechaClaro` DATE NULL,
  `condicionStock` VARCHAR(180) NOT NULL,
  `estadoOperativo` VARCHAR(180) NOT NULL,
  `condicionFisica` VARCHAR(180) NULL,
  `usoPermitido` VARCHAR(180) NOT NULL,
  `observaciones` TEXT NULL,
  PRIMARY KEY (`dispositivoId`),
  CONSTRAINT `fk_Dispositivo_modeloId` FOREIGN KEY (`modeloId`) REFERENCES `Modelo` (`modeloId`),
  UNIQUE (`imeiPrincipal`),
  UNIQUE (`imeiSecundario`),
  CHECK (CHAR_LENGTH(`imeiPrincipal`) = 15 AND `imeiPrincipal` NOT REGEXP '[^0-9]'),
  CHECK (`imeiSecundario` IS NULL OR (CHAR_LENGTH(`imeiSecundario`) = 15 AND `imeiSecundario` NOT REGEXP '[^0-9]')),
  CHECK (`imeiSecundario` IS NULL OR `imeiPrincipal` <> `imeiSecundario`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `AsignacionLinea` (
  `asignacionLineaId` BIGINT NOT NULL AUTO_INCREMENT,
  `lineaId` BIGINT NOT NULL,
  `empleadoId` BIGINT NOT NULL,
  `desde` DATETIME(6) NOT NULL,
  `hasta` DATETIME(6) NULL,
  PRIMARY KEY (`asignacionLineaId`),
  CONSTRAINT `fk_AsignacionLinea_lineaId` FOREIGN KEY (`lineaId`) REFERENCES `Linea` (`lineaId`),
  CONSTRAINT `fk_AsignacionLinea_empleadoId` FOREIGN KEY (`empleadoId`) REFERENCES `Empleado` (`empleadoId`),
  CHECK (`hasta` IS NULL OR `hasta` >= `desde`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `AsignacionDispositivo` (
  `asignacionEquipoId` BIGINT NOT NULL AUTO_INCREMENT,
  `dispositivoId` BIGINT NOT NULL,
  `empleadoId` BIGINT NOT NULL,
  `desde` DATETIME(6) NOT NULL,
  `hasta` DATETIME(6) NULL,
  `modalidad` VARCHAR(180) NOT NULL,
  PRIMARY KEY (`asignacionEquipoId`),
  CONSTRAINT `fk_AsignacionDispositivo_dispositivoId` FOREIGN KEY (`dispositivoId`) REFERENCES `Dispositivo` (`dispositivoId`),
  CONSTRAINT `fk_AsignacionDispositivo_empleadoId` FOREIGN KEY (`empleadoId`) REFERENCES `Empleado` (`empleadoId`),
  CHECK (`hasta` IS NULL OR `hasta` >= `desde`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `UsoLineaEquipo` (
  `usoId` BIGINT NOT NULL AUTO_INCREMENT,
  `lineaId` BIGINT NOT NULL,
  `dispositivoId` BIGINT NOT NULL,
  `desde` DATETIME(6) NOT NULL,
  `hasta` DATETIME(6) NULL,
  PRIMARY KEY (`usoId`),
  CONSTRAINT `fk_UsoLineaEquipo_lineaId` FOREIGN KEY (`lineaId`) REFERENCES `Linea` (`lineaId`),
  CONSTRAINT `fk_UsoLineaEquipo_dispositivoId` FOREIGN KEY (`dispositivoId`) REFERENCES `Dispositivo` (`dispositivoId`),
  CHECK (`hasta` IS NULL OR `hasta` >= `desde`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Entrega` (
  `entregaId` BIGINT NOT NULL AUTO_INCREMENT,
  `empleadoId` BIGINT NOT NULL,
  `lineaId` BIGINT NULL,
  `entregadoId` BIGINT NOT NULL,
  `anteriorId` BIGINT NULL,
  `sd` VARCHAR(180) NOT NULL,
  `fechaSalida` DATETIME(6) NOT NULL,
  `medio` VARCHAR(180) NOT NULL,
  `condicionEntrega` VARCHAR(180) NOT NULL,
  `receptor` VARCHAR(180) NULL,
  `guia` VARCHAR(180) NULL,
  `fechaDevolucion` DATE NULL,
  `resultadoAnterior` VARCHAR(180) NULL,
  `notas` TEXT NULL,
  PRIMARY KEY (`entregaId`),
  CONSTRAINT `fk_Entrega_empleadoId` FOREIGN KEY (`empleadoId`) REFERENCES `Empleado` (`empleadoId`),
  CONSTRAINT `fk_Entrega_lineaId` FOREIGN KEY (`lineaId`) REFERENCES `Linea` (`lineaId`),
  CONSTRAINT `fk_Entrega_entregadoId` FOREIGN KEY (`entregadoId`) REFERENCES `Dispositivo` (`dispositivoId`),
  CONSTRAINT `fk_Entrega_anteriorId` FOREIGN KEY (`anteriorId`) REFERENCES `Dispositivo` (`dispositivoId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Reparacion` (
  `reparacionId` BIGINT NOT NULL AUTO_INCREMENT,
  `originalId` BIGINT NOT NULL,
  `muletoId` BIGINT NULL,
  `empleadoId` BIGINT NULL,
  `lineaId` BIGINT NULL,
  `orden` VARCHAR(64) NOT NULL,
  `falla` TEXT NOT NULL,
  `cobertura` VARCHAR(180) NOT NULL,
  `permiso` DATE NULL,
  `retiro` DATE NULL,
  `periodoUso` VARCHAR(180) NULL,
  `costoSinImp` DECIMAL(15,2) NULL,
  `cobradoFC` VARCHAR(180) NULL,
  `ceco` VARCHAR(180) NULL,
  `origenMuleto` VARCHAR(180) NULL,
  `notas` TEXT NULL,
  `informe` TEXT NULL,
  PRIMARY KEY (`reparacionId`),
  CONSTRAINT `fk_Reparacion_originalId` FOREIGN KEY (`originalId`) REFERENCES `Dispositivo` (`dispositivoId`),
  CONSTRAINT `fk_Reparacion_muletoId` FOREIGN KEY (`muletoId`) REFERENCES `Dispositivo` (`dispositivoId`),
  CONSTRAINT `fk_Reparacion_empleadoId` FOREIGN KEY (`empleadoId`) REFERENCES `Empleado` (`empleadoId`),
  CONSTRAINT `fk_Reparacion_lineaId` FOREIGN KEY (`lineaId`) REFERENCES `Linea` (`lineaId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `CajaScrap` (
  `cajaId` BIGINT NOT NULL AUTO_INCREMENT,
  `numeroCaja` VARCHAR(180) NOT NULL,
  `fechaDespacho` DATE NULL,
  PRIMARY KEY (`cajaId`),
  UNIQUE (`numeroCaja`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `DetalleScrap` (
  `detalleScrapId` BIGINT NOT NULL AUTO_INCREMENT,
  `cajaId` BIGINT NOT NULL,
  `dispositivoId` BIGINT NOT NULL,
  `empleadoId` BIGINT NULL,
  `orden` INT NOT NULL,
  `observacion` TEXT NULL,
  PRIMARY KEY (`detalleScrapId`),
  CONSTRAINT `fk_DetalleScrap_cajaId` FOREIGN KEY (`cajaId`) REFERENCES `CajaScrap` (`cajaId`),
  CONSTRAINT `fk_DetalleScrap_dispositivoId` FOREIGN KEY (`dispositivoId`) REFERENCES `Dispositivo` (`dispositivoId`),
  CONSTRAINT `fk_DetalleScrap_empleadoId` FOREIGN KEY (`empleadoId`) REFERENCES `Empleado` (`empleadoId`),
  UNIQUE (`cajaId`, `dispositivoId`),
  UNIQUE (`cajaId`, `orden`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Movimiento` (
  `movimientoId` BIGINT NOT NULL AUTO_INCREMENT,
  `dispositivoId` BIGINT NOT NULL,
  `entregaId` BIGINT NULL,
  `reparacionId` BIGINT NULL,
  `detalleScrapId` BIGINT NULL,
  `asignacionEquipoId` BIGINT NULL,
  `usoId` BIGINT NULL,
  `fecha` DATETIME(6) NOT NULL,
  `tipo` VARCHAR(180) NOT NULL,
  `motivo` TEXT NULL,
  `estadoAnterior` VARCHAR(180) NULL,
  `estadoNuevo` VARCHAR(180) NOT NULL,
  PRIMARY KEY (`movimientoId`),
  CONSTRAINT `fk_Movimiento_dispositivoId` FOREIGN KEY (`dispositivoId`) REFERENCES `Dispositivo` (`dispositivoId`),
  CONSTRAINT `fk_Movimiento_entregaId` FOREIGN KEY (`entregaId`) REFERENCES `Entrega` (`entregaId`),
  CONSTRAINT `fk_Movimiento_reparacionId` FOREIGN KEY (`reparacionId`) REFERENCES `Reparacion` (`reparacionId`),
  CONSTRAINT `fk_Movimiento_detalleScrapId` FOREIGN KEY (`detalleScrapId`) REFERENCES `DetalleScrap` (`detalleScrapId`),
  CONSTRAINT `fk_Movimiento_asignacionEquipoId` FOREIGN KEY (`asignacionEquipoId`) REFERENCES `AsignacionDispositivo` (`asignacionEquipoId`),
  CONSTRAINT `fk_Movimiento_usoId` FOREIGN KEY (`usoId`) REFERENCES `UsoLineaEquipo` (`usoId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
