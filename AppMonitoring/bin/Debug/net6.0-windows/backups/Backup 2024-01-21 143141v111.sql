-- MySqlBackup.NET 2.3.8.0
-- 
-- --------------------------------------
-- Server version 10.4.28-MariaDB mariadb.org binary distribution



CREATE DATABASE IF NOT EXISTS `fdp2` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_bin */;
USE `fdp2`;



/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- 
-- Definition of __efmigrationshistory
-- 

DROP TABLE IF EXISTS `__efmigrationshistory`;
CREATE TABLE IF NOT EXISTS `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL,
  PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- 
-- Dumping data for table __efmigrationshistory
-- 

/*!40000 ALTER TABLE `__efmigrationshistory` DISABLE KEYS */;

/*!40000 ALTER TABLE `__efmigrationshistory` ENABLE KEYS */;

-- 
-- Definition of games_categories
-- 

DROP TABLE IF EXISTS `games_categories`;
CREATE TABLE IF NOT EXISTS `games_categories` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `nomecategoria` varchar(255) NOT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  UNIQUE KEY `codigo` (`Id`) USING BTREE,
  KEY `codigo_2` (`Id`) USING BTREE
) ENGINE=InnoDB AUTO_INCREMENT=19 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- 
-- Dumping data for table games_categories
-- 

/*!40000 ALTER TABLE `games_categories` DISABLE KEYS */;
INSERT INTO `games_categories`(`Id`,`nomecategoria`) VALUES(1,'Portugu?s'),(2,'Matem?tica'),(3,'Geografia'),(4,'Ingl?s'),(5,'Ci?ncias'),(6,'Conhecimentos Gerais'),(7,'Esporte'),(8,'Cinema'),(9,'Artistas Nacionais'),(10,'Artistas Internacionais'),(11,'Medicina'),(12,'M?sica'),(13,'Historia'),(14,'Pol?tica'),(15,'Tecnologia'),(16,'Televis?o'),(17,'Espanhol'),(18,'Games');
/*!40000 ALTER TABLE `games_categories` ENABLE KEYS */;

-- 
-- Definition of levels
-- 

DROP TABLE IF EXISTS `levels`;
CREATE TABLE IF NOT EXISTS `levels` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `name` varchar(45) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

-- 
-- Dumping data for table levels
-- 

/*!40000 ALTER TABLE `levels` DISABLE KEYS */;
INSERT INTO `levels`(`Id`,`name`) VALUES(1,'F?cil'),(2,'M?dio'),(3,'Dif?cil');
/*!40000 ALTER TABLE `levels` ENABLE KEYS */;

-- 
-- Definition of games_questions
-- 

DROP TABLE IF EXISTS `games_questions`;
CREATE TABLE IF NOT EXISTS `games_questions` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `question` mediumtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `nanswers` int(2) NOT NULL DEFAULT 0,
  `type` int(2) NOT NULL DEFAULT 0,
  `answ1` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `answ2` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `answ3` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `answ4` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `answ5` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `correct1` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
  `correct2` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
  `correct3` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
  `correct4` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
  `correct5` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '',
  `correct` int(4) NOT NULL,
  `imagelink` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `soundlink` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `videolink` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `sitelink` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `language` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `categoriaId` int(11) NOT NULL,
  `levelId` int(11) NOT NULL,
  `userId` int(11) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `fk_games_questions_games_categories_idx` (`categoriaId`),
  KEY `fk_games_questions_levels1_idx` (`levelId`),
  CONSTRAINT `games_questions_fkcategories` FOREIGN KEY (`levelId`) REFERENCES `games_categories` (`Id`),
  CONSTRAINT `games_questions_fklevel` FOREIGN KEY (`levelId`) REFERENCES `levels` (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=18760 DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

-- 
-- Dumping data for table games_questions
-- 

/*!40000 ALTER TABLE `games_questions` DISABLE KEYS */;

/*!40000 ALTER TABLE `games_questions` ENABLE KEYS */;

-- 
-- Definition of role
-- 

DROP TABLE IF EXISTS `role`;
CREATE TABLE IF NOT EXISTS `role` (
  `Id` varchar(255) NOT NULL,
  `Name` longtext DEFAULT NULL,
  `NormalizedName` longtext DEFAULT NULL,
  `ConcurrencyStamp` longtext DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- 
-- Dumping data for table role
-- 

/*!40000 ALTER TABLE `role` DISABLE KEYS */;

/*!40000 ALTER TABLE `role` ENABLE KEYS */;

-- 
-- Definition of wpmc_users
-- 

DROP TABLE IF EXISTS `wpmc_users`;
CREATE TABLE IF NOT EXISTS `wpmc_users` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `user_login` longtext NOT NULL,
  `user_nicename` longtext NOT NULL,
  `user_email` longtext NOT NULL,
  `user_registered` datetime(6) NOT NULL,
  `user_status` int(11) NOT NULL,
  `display_name` longtext NOT NULL,
  `user_ultimoacesso` datetime(6) NOT NULL,
  `Assinante` tinyint(1) NOT NULL,
  `UserName` varchar(256) DEFAULT NULL,
  `NormalizedUserName` varchar(256) DEFAULT NULL,
  `Email` varchar(256) DEFAULT NULL,
  `NormalizedEmail` varchar(256) DEFAULT NULL,
  `EmailConfirmed` tinyint(1) NOT NULL,
  `PasswordHash` longtext DEFAULT NULL,
  `SecurityStamp` longtext DEFAULT NULL,
  `ConcurrencyStamp` longtext DEFAULT NULL,
  `PhoneNumber` longtext DEFAULT NULL,
  `PhoneNumberConfirmed` tinyint(1) NOT NULL,
  `TwoFactorEnabled` tinyint(1) NOT NULL,
  `LockoutEnd` datetime(6) DEFAULT NULL,
  `LockoutEnabled` tinyint(1) NOT NULL,
  `AccessFailedCount` int(11) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UserNameIndex` (`NormalizedUserName`),
  KEY `EmailIndex` (`NormalizedEmail`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- 
-- Dumping data for table wpmc_users
-- 

/*!40000 ALTER TABLE `wpmc_users` DISABLE KEYS */;
INSERT INTO `wpmc_users`(`Id`,`user_login`,`user_nicename`,`user_email`,`user_registered`,`user_status`,`display_name`,`user_ultimoacesso`,`Assinante`,`UserName`,`NormalizedUserName`,`Email`,`NormalizedEmail`,`EmailConfirmed`,`PasswordHash`,`SecurityStamp`,`ConcurrencyStamp`,`PhoneNumber`,`PhoneNumberConfirmed`,`TwoFactorEnabled`,`LockoutEnd`,`LockoutEnabled`,`AccessFailedCount`) VALUES(1,'microedonline@gmail.com','Edgar Santos','microedonline@gmail.com','2024-01-14 00:17:21.807002',0,'Edgar Santos','2024-01-15 00:29:45.093065',0,'microedonline@gmail.com','MICROEDONLINE@GMAIL.COM','microedonline@gmail.com','MICROEDONLINE@GMAIL.COM',0,'AQAAAAIAAYagAAAAEB8A7mpfKlcRasKsaPJRdEN787kKE0zZjtBpWapfj5pQsxgc6rh3UdG8unq7K+2IEQ==','XKVNWUI7RQDEM3K7UBXUAYNXJIAWJNZ7','8f4df7e1-4f45-4108-9ec1-978457954052',NULL,0,0,NULL,1,0);
/*!40000 ALTER TABLE `wpmc_users` ENABLE KEYS */;

-- 
-- Definition of aspnetroles
-- 

DROP TABLE IF EXISTS `aspnetroles`;
CREATE TABLE IF NOT EXISTS `aspnetroles` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `UserId` int(11) NOT NULL,
  `RoleId` varchar(255) DEFAULT NULL,
  `Name` varchar(256) DEFAULT NULL,
  `NormalizedName` varchar(256) DEFAULT NULL,
  `ConcurrencyStamp` longtext DEFAULT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `RoleNameIndex` (`NormalizedName`),
  KEY `IX_AspNetRoles_RoleId` (`RoleId`),
  KEY `IX_AspNetRoles_UserId` (`UserId`),
  CONSTRAINT `FK_AspNetRoles_Role_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `role` (`Id`),
  CONSTRAINT `FK_AspNetRoles_wpmc_users_UserId` FOREIGN KEY (`UserId`) REFERENCES `wpmc_users` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- 
-- Dumping data for table aspnetroles
-- 

/*!40000 ALTER TABLE `aspnetroles` DISABLE KEYS */;

/*!40000 ALTER TABLE `aspnetroles` ENABLE KEYS */;

-- 
-- Definition of aspnetroleclaims
-- 

DROP TABLE IF EXISTS `aspnetroleclaims`;
CREATE TABLE IF NOT EXISTS `aspnetroleclaims` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `RoleId` int(11) NOT NULL,
  `ClaimType` longtext DEFAULT NULL,
  `ClaimValue` longtext DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_AspNetRoleClaims_RoleId` (`RoleId`),
  CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- 
-- Dumping data for table aspnetroleclaims
-- 

/*!40000 ALTER TABLE `aspnetroleclaims` DISABLE KEYS */;

/*!40000 ALTER TABLE `aspnetroleclaims` ENABLE KEYS */;

-- 
-- Definition of aspnetuserclaims
-- 

DROP TABLE IF EXISTS `aspnetuserclaims`;
CREATE TABLE IF NOT EXISTS `aspnetuserclaims` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `UserId` int(11) NOT NULL,
  `ClaimType` longtext DEFAULT NULL,
  `ClaimValue` longtext DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_AspNetUserClaims_UserId` (`UserId`),
  CONSTRAINT `FK_AspNetUserClaims_wpmc_users_UserId` FOREIGN KEY (`UserId`) REFERENCES `wpmc_users` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- 
-- Dumping data for table aspnetuserclaims
-- 

/*!40000 ALTER TABLE `aspnetuserclaims` DISABLE KEYS */;

/*!40000 ALTER TABLE `aspnetuserclaims` ENABLE KEYS */;

-- 
-- Definition of aspnetuserlogins
-- 

DROP TABLE IF EXISTS `aspnetuserlogins`;
CREATE TABLE IF NOT EXISTS `aspnetuserlogins` (
  `LoginProvider` varchar(128) NOT NULL,
  `ProviderKey` varchar(128) NOT NULL,
  `ProviderDisplayName` longtext DEFAULT NULL,
  `UserId` int(11) NOT NULL,
  PRIMARY KEY (`LoginProvider`,`ProviderKey`),
  KEY `IX_AspNetUserLogins_UserId` (`UserId`),
  CONSTRAINT `FK_AspNetUserLogins_wpmc_users_UserId` FOREIGN KEY (`UserId`) REFERENCES `wpmc_users` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- 
-- Dumping data for table aspnetuserlogins
-- 

/*!40000 ALTER TABLE `aspnetuserlogins` DISABLE KEYS */;

/*!40000 ALTER TABLE `aspnetuserlogins` ENABLE KEYS */;

-- 
-- Definition of aspnetuserroles
-- 

DROP TABLE IF EXISTS `aspnetuserroles`;
CREATE TABLE IF NOT EXISTS `aspnetuserroles` (
  `UserId` int(11) NOT NULL,
  `RoleId` int(11) NOT NULL,
  PRIMARY KEY (`UserId`,`RoleId`),
  KEY `IX_AspNetUserRoles_RoleId` (`RoleId`),
  CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_AspNetUserRoles_wpmc_users_UserId` FOREIGN KEY (`UserId`) REFERENCES `wpmc_users` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- 
-- Dumping data for table aspnetuserroles
-- 

/*!40000 ALTER TABLE `aspnetuserroles` DISABLE KEYS */;

/*!40000 ALTER TABLE `aspnetuserroles` ENABLE KEYS */;

-- 
-- Definition of aspnetusertokens
-- 

DROP TABLE IF EXISTS `aspnetusertokens`;
CREATE TABLE IF NOT EXISTS `aspnetusertokens` (
  `UserId` int(11) NOT NULL,
  `LoginProvider` varchar(128) NOT NULL,
  `Name` varchar(128) NOT NULL,
  `Value` longtext DEFAULT NULL,
  PRIMARY KEY (`UserId`,`LoginProvider`,`Name`),
  CONSTRAINT `FK_AspNetUserTokens_wpmc_users_UserId` FOREIGN KEY (`UserId`) REFERENCES `wpmc_users` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- 
-- Dumping data for table aspnetusertokens
-- 

/*!40000 ALTER TABLE `aspnetusertokens` DISABLE KEYS */;

/*!40000 ALTER TABLE `aspnetusertokens` ENABLE KEYS */;

-- 
-- Definition of games_rooms
-- 

DROP TABLE IF EXISTS `games_rooms`;
CREATE TABLE IF NOT EXISTS `games_rooms` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `nome` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `levelId` int(11) NOT NULL,
  `categoriaId` int(11) NOT NULL,
  `password` varchar(60) DEFAULT NULL,
  `maxusers` int(11) DEFAULT 0,
  `userId` int(11) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `games_rooms_fkuser` (`userId`),
  CONSTRAINT `games_rooms_fkuser` FOREIGN KEY (`userId`) REFERENCES `wpmc_users` (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=40 DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

-- 
-- Dumping data for table games_rooms
-- 

/*!40000 ALTER TABLE `games_rooms` DISABLE KEYS */;
INSERT INTO `games_rooms`(`Id`,`nome`,`levelId`,`categoriaId`,`password`,`maxusers`,`userId`) VALUES(1,'Perguntas Sobre Qualquer Assunto',0,0,'',0,1),(2,'Perguntas Sobre Qualquer Assunto',1,0,'',0,1),(3,'Perguntas Sobre  Qualquer Assunto',2,0,'',0,1),(4,'Perguntas Sobre Qualquer Assunto',3,0,'',0,1),(5,'Perguntas Sobre Portugu?s',1,1,'',0,1),(6,'Perguntas Sobre Portugu?s',2,1,'',0,1),(7,'Perguntas Sobre Portugu?s',3,1,'',0,1),(8,'Perguntas Sobre Matem?tica',1,2,'',0,1),(9,'Perguntas Sobre Matem?tica',2,2,'',0,1),(10,'Perguntas Sobre Matem?tica',3,2,'',0,1),(11,'Perguntas Sobre  Geografia',1,3,'',0,1),(12,'Perguntas Sobre Geografia',2,3,'',0,1),(13,'Perguntas Sobre Geografia',3,3,'',0,1),(14,'Perguntas Sobre Ingl?s',1,4,'',0,1),(15,'Perguntas Sobre  Ingl?s',2,4,'',0,1),(16,'Perguntas Sobre Ingl?s',3,4,'',0,1),(17,'Perguntas Sobre Ci?ncias',1,5,'',0,1),(18,'Perguntas Sobre Ci?ncias',2,5,'',0,1),(19,'Perguntas Sobre Ci?ncia',3,5,'',0,1),(20,'Perguntas Sobre Conhecimentos Gerais',1,6,'',0,1),(21,'Perguntas Sobre Conhecimentos Gerais',2,6,'',0,1),(22,'Perguntas Sobre Conhecimentos Gerais',3,6,'',0,1),(23,'Perguntas Sobre Hist?ria',1,13,'',0,1),(24,'Perguntas Sobre Hist?ria',2,13,'',0,1),(25,'Perguntas Sobre Hist?ria',3,13,'',0,1),(26,'Perguntas Sobre Espanhol',1,17,'',0,1),(27,'Perguntas Sobre Espanhol',2,17,'',0,1),(28,'Perguntas Sobre Espanhol',3,17,'',0,1),(32,'Perguntas Sobre Portugu?s',0,1,'',0,1),(33,'Perguntas Sobre Matem?tica',0,2,'',0,1),(34,'Perguntas Sobre  Geografia',0,3,'',0,1),(35,'Perguntas Sobre Ingl?s',0,4,'',0,1),(36,'Perguntas Sobre Ci?ncias',0,5,'',0,1),(37,'Perguntas Sobre Conhecimentos Gerais',0,6,'',0,1),(38,'Perguntas Sobre Hist?ria',0,13,'',0,1),(39,'Perguntas Sobre Espanhol',0,17,'',0,1);
/*!40000 ALTER TABLE `games_rooms` ENABLE KEYS */;

-- 
-- Definition of roomusers
-- 

DROP TABLE IF EXISTS `roomusers`;
CREATE TABLE IF NOT EXISTS `roomusers` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `roomId` int(11) NOT NULL,
  `userId` int(10) NOT NULL,
  `ativo` int(11) DEFAULT 0,
  `points` int(11) DEFAULT 0,
  PRIMARY KEY (`Id`),
  KEY `fk_games_rooms_has_games_users_games_users1_idx` (`userId`),
  KEY `fk_games_rooms_has_games_users_games_rooms1_idx` (`roomId`),
  CONSTRAINT `fk_games_rooms_has_games_users_games_rooms1` FOREIGN KEY (`roomId`) REFERENCES `games_rooms` (`Id`),
  CONSTRAINT `fk_games_rooms_has_games_users_games_users1` FOREIGN KEY (`userId`) REFERENCES `wpmc_users` (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=32 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- 
-- Dumping data for table roomusers
-- 

/*!40000 ALTER TABLE `roomusers` DISABLE KEYS */;
INSERT INTO `roomusers`(`Id`,`roomId`,`userId`,`ativo`,`points`) VALUES(1,1,1,0,5),(2,2,1,0,0),(3,3,1,0,0),(4,4,1,0,0),(5,5,1,0,0),(6,6,1,0,0),(7,7,1,0,0),(8,8,1,0,0),(9,9,1,0,0),(10,10,1,0,0),(11,11,1,0,0),(12,12,1,0,0),(13,13,1,0,0),(14,14,1,0,0),(15,15,1,0,0),(16,16,1,0,0),(17,17,1,0,0),(18,18,1,0,0),(19,19,1,0,0),(20,20,1,0,0),(21,21,1,0,0),(22,22,1,0,0),(23,23,1,0,0),(24,24,1,0,0),(25,25,1,0,0),(26,26,1,0,0),(27,27,1,0,0),(28,28,1,0,0);
/*!40000 ALTER TABLE `roomusers` ENABLE KEYS */;

-- 
-- Dumping views
-- 

DROP TABLE IF EXISTS `questionporcategoria`;
DROP VIEW IF EXISTS `questionporcategoria`;
CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `questionporcategoria` AS select `a`.`categoriaId` AS `categoriaId`,`b`.`nomecategoria` AS `nomecategoria`,count(0) AS `total` from (`games_questions` `a` join `games_categories` `b` on(`a`.`categoriaId` = `b`.`Id`)) group by `a`.`categoriaId`;



/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;
