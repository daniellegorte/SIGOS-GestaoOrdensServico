CREATE DATABASE  IF NOT EXISTS `sigosdb` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci */;
USE `sigosdb`;
-- MariaDB dump 10.19  Distrib 10.4.32-MariaDB, for Win64 (AMD64)
--
-- Host: 127.0.0.1    Database: sigosdb
-- ------------------------------------------------------
-- Server version	10.11.16-MariaDB

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `clientes`
--

DROP TABLE IF EXISTS `clientes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `clientes` (
  `idCliente` int(11) NOT NULL AUTO_INCREMENT,
  `nome` varchar(120) NOT NULL,
  `documento` varchar(20) NOT NULL,
  `telefone` varchar(20) DEFAULT NULL,
  `ativo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`idCliente`),
  UNIQUE KEY `documento` (`documento`)
) ENGINE=InnoDB AUTO_INCREMENT=20 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `clientes`
--

LOCK TABLES `clientes` WRITE;
/*!40000 ALTER TABLE `clientes` DISABLE KEYS */;
INSERT INTO `clientes` VALUES (1,'Ana Oliveira','12345678901','11987654321',1),(2,'Bruno Santos','98765432100','11976543210',1),(3,'Carla Souza','45678912300','13987651234',1),(4,'Diego Lima','32165498700','11965432109',0),(5,'Fernanda Costa','78912345600','13976541230',1),(14,'Mariana Silva','123.456.789-01','(11) 98765-4321',1),(15,'Carlos Eduardo Rocha','234.567.890-12','(11) 97654-3210',1),(16,'TechSul Soluções Ltda','12.345.678/0001-90','(11) 4002-8922',1),(17,'Fernanda Oliveira Costa','345.678.901-23','(11) 96543-2109',1),(18,'Padaria Central ABC','23.456.789/0001-01','(11) 4330-1122',1),(19,'Rafael Henrique Mendes','456.789.012-34','(11) 95432-1098',0);
/*!40000 ALTER TABLE `clientes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `equipamentos`
--

DROP TABLE IF EXISTS `equipamentos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `equipamentos` (
  `idEquipamento` int(11) NOT NULL AUTO_INCREMENT,
  `idCliente` int(11) NOT NULL,
  `tipo` varchar(60) NOT NULL,
  `marca` varchar(60) DEFAULT NULL,
  `modelo` varchar(80) DEFAULT NULL,
  `numero_serie` varchar(100) DEFAULT NULL,
  `defeito` text DEFAULT NULL,
  PRIMARY KEY (`idEquipamento`),
  KEY `fk_idCliente` (`idCliente`),
  CONSTRAINT `fk_idCliente` FOREIGN KEY (`idCliente`) REFERENCES `clientes` (`idCliente`)
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `equipamentos`
--

LOCK TABLES `equipamentos` WRITE;
/*!40000 ALTER TABLE `equipamentos` DISABLE KEYS */;
INSERT INTO `equipamentos` VALUES (7,1,'Notebook','Dell','Inspiron 15 3520','DL-998172-BR','Não liga e emite bipe contínuo'),(8,2,'Desktop','Lenovo','ThinkCentre M70q','LN-445120-XX','Lentidão extrema e travamentos'),(9,3,'Impressora','HP','LaserJet Pro M404dw','HP-778231-99','Atolamento constante de papel'),(10,4,'Notebook','Acer','Aspire 5 A515','AC-112094-AA','Tela piscando e bateria sem carga'),(11,5,'Roteador','MikroTik','hEX RB750Gr3','MT-665432-01','Queda de conexão na rede interna'),(12,14,'Desktop','Asus','ExpertCenter D5','AS-334987-ZZ','Sem saída de vídeo após queda de energia');
/*!40000 ALTER TABLE `equipamentos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `historico_ordem`
--

DROP TABLE IF EXISTS `historico_ordem`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `historico_ordem` (
  `idhistoricoOrdem` int(11) NOT NULL AUTO_INCREMENT,
  `idOrdem` int(11) NOT NULL,
  `idUsuario` int(11) NOT NULL,
  `status_anterior` varchar(40) DEFAULT NULL,
  `status_novo` varchar(40) NOT NULL,
  `justificativa` varchar(255) DEFAULT NULL,
  `data_alteracao` datetime NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`idhistoricoOrdem`),
  KEY `fk_historicoOrdem_ordensServico` (`idOrdem`),
  KEY `fk_historicoOrdem_usuarios` (`idUsuario`),
  CONSTRAINT `fk_historicoOrdem_ordensServico` FOREIGN KEY (`idOrdem`) REFERENCES `ordens_servico` (`idOrdem`),
  CONSTRAINT `fk_historicoOrdem_usuarios` FOREIGN KEY (`idUsuario`) REFERENCES `usuarios` (`idUsuario`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `historico_ordem`
--

LOCK TABLES `historico_ordem` WRITE;
/*!40000 ALTER TABLE `historico_ordem` DISABLE KEYS */;
INSERT INTO `historico_ordem` VALUES (1,2,1,'ABERTA','EM_EXECUCAO','Equipamento alocado ao técnico responsável','2026-11-02 10:00:00'),(2,2,2,'EM_EXECUCAO','CONCLUIDA','Serviço finalizado e testado com o cliente','2026-11-03 17:30:00'),(3,3,1,'ABERTA','DIAGNOSTICO','Iniciada avaliação de desempenho','2026-11-05 15:00:00'),(4,3,2,'DIAGNOSTICO','EM_EXECUCAO','Diagnóstico concluído e manutenção iniciada','2026-11-06 09:20:00'),(5,4,4,'DIAGNOSTICO','AGUARDANDO_APROVACAO','Aguardando retorno do cliente sobre o orçamento','2026-11-08 11:45:00'),(6,7,1,'ABERTA','CANCELADA','Cancelada a pedido do cliente','2026-11-18 15:00:00');
/*!40000 ALTER TABLE `historico_ordem` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `itens_ordem`
--

DROP TABLE IF EXISTS `itens_ordem`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `itens_ordem` (
  `idItens` int(11) NOT NULL AUTO_INCREMENT,
  `idOrdem` int(11) NOT NULL,
  `idServico` int(11) NOT NULL,
  `quantidade` decimal(10,2) NOT NULL DEFAULT 1.00,
  `preco_unitario` decimal(10,2) NOT NULL,
  PRIMARY KEY (`idItens`),
  KEY `fk_itensOrdem_ordensServico` (`idOrdem`),
  KEY `fk_itensOrdem_servicos` (`idServico`),
  CONSTRAINT `fk_itensOrdem_ordensServico` FOREIGN KEY (`idOrdem`) REFERENCES `ordens_servico` (`idOrdem`),
  CONSTRAINT `fk_itensOrdem_servicos` FOREIGN KEY (`idServico`) REFERENCES `servicos` (`idServico`),
  CONSTRAINT `CONSTRAINT_1` CHECK (`quantidade` > 0),
  CONSTRAINT `CONSTRAINT_2` CHECK (`preco_unitario` >= 0)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `itens_ordem`
--

LOCK TABLES `itens_ordem` WRITE;
/*!40000 ALTER TABLE `itens_ordem` DISABLE KEYS */;
INSERT INTO `itens_ordem` VALUES (1,2,1,1.00,120.00),(2,3,2,1.00,95.00),(3,3,3,1.00,70.00),(4,4,6,1.00,110.00),(5,5,3,1.00,70.00),(6,6,5,1.00,150.00);
/*!40000 ALTER TABLE `itens_ordem` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `ordens_servico`
--

DROP TABLE IF EXISTS `ordens_servico`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `ordens_servico` (
  `idOrdem` int(11) NOT NULL AUTO_INCREMENT,
  `idCliente` int(11) NOT NULL,
  `idEquipamento` int(11) NOT NULL,
  `idTecnico` int(11) DEFAULT NULL,
  `abertura` datetime NOT NULL DEFAULT current_timestamp(),
  `conclusao` datetime DEFAULT NULL,
  `prioridade` enum('BAIXA','MEDIA','ALTA','URGENTE') NOT NULL DEFAULT 'MEDIA',
  `status` enum('ABERTA','DIAGNOSTICO','AGUARDANDO_APROVACAO','EM_EXECUCAO','CONCLUIDA','CANCELADA') NOT NULL DEFAULT 'ABERTA',
  `diagnostico` text DEFAULT NULL,
  `solucao` text DEFAULT NULL,
  `desconto` decimal(10,2) NOT NULL DEFAULT 0.00,
  `total` decimal(10,2) NOT NULL DEFAULT 0.00,
  `inicio_execucao` datetime DEFAULT NULL,
  PRIMARY KEY (`idOrdem`),
  KEY `fk_ordensServico_clientes` (`idCliente`),
  KEY `fk_ordensServico_equipamentos` (`idEquipamento`),
  KEY `fk_ordensServico_tecnicos` (`idTecnico`),
  CONSTRAINT `fk_ordensServico_clientes` FOREIGN KEY (`idCliente`) REFERENCES `clientes` (`idCliente`),
  CONSTRAINT `fk_ordensServico_equipamentos` FOREIGN KEY (`idEquipamento`) REFERENCES `equipamentos` (`idEquipamento`),
  CONSTRAINT `fk_ordensServico_tecnicos` FOREIGN KEY (`idTecnico`) REFERENCES `tecnicos` (`idTecnico`),
  CONSTRAINT `CONSTRAINT_1` CHECK (`desconto` >= 0),
  CONSTRAINT `CONSTRAINT_2` CHECK (`total` >= 0)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `ordens_servico`
--

LOCK TABLES `ordens_servico` WRITE;
/*!40000 ALTER TABLE `ordens_servico` DISABLE KEYS */;
INSERT INTO `ordens_servico` VALUES (2,1,7,1,'2026-11-02 09:15:00','2026-11-03 17:30:00','ALTA','CONCLUIDA','Módulo de memória oxidado e sistema corrompido','Limpeza do slot, testes de memória e formatação completa',0.00,120.00,NULL),(3,2,8,1,'2026-11-05 14:20:00',NULL,'MEDIA','EM_EXECUCAO','Acúmulo de poeira e disco com setores lentos','Limpeza térmica e otimização em andamento',10.00,155.00,NULL),(4,3,9,3,'2026-11-08 10:00:00',NULL,'URGENTE','AGUARDANDO_APROVACAO','Rolete tracionador desgastado e unidade fusora suja','Orçamento enviado para manutenção e limpeza',0.00,110.00,NULL),(5,4,10,5,'2026-11-12 16:40:00',NULL,'ALTA','DIAGNOSTICO','Possível falha no circuito de carga da placa-mãe','Em bancada para medição de tensões',0.00,70.00,NULL),(6,5,11,2,'2026-11-15 08:50:00','2026-11-15 12:10:00','MEDIA','CONCLUIDA','Configuração de failover e regras de firewall desatualizadas','Reconfiguração completa e testes de estabilidade',15.00,135.00,NULL),(7,14,12,5,'2026-11-18 11:30:00','2026-11-18 15:00:00','BAIXA','CANCELADA','Fonte queimada por descarga elétrica','Cliente optou por não realizar o reparo',0.00,0.00,NULL);
/*!40000 ALTER TABLE `ordens_servico` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `servicos`
--

DROP TABLE IF EXISTS `servicos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `servicos` (
  `idServico` int(11) NOT NULL AUTO_INCREMENT,
  `descricao` varchar(120) NOT NULL,
  `preco` decimal(10,2) NOT NULL,
  `ativo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`idServico`),
  CONSTRAINT `CONSTRAINT_1` CHECK (`preco` >= 0)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `servicos`
--

LOCK TABLES `servicos` WRITE;
/*!40000 ALTER TABLE `servicos` DISABLE KEYS */;
INSERT INTO `servicos` VALUES (1,'Formatação e instalação de sistema',120.00,1),(2,'Limpeza interna e troca de pasta térmica',95.00,1),(3,'Diagnóstico técnico avançado',70.00,1),(4,'Troca de fonte de alimentação',180.00,1),(5,'Configuração de rede e roteador',150.00,1),(6,'Manutenção preventiva de impressora',110.00,1);
/*!40000 ALTER TABLE `servicos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tecnicos`
--

DROP TABLE IF EXISTS `tecnicos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `tecnicos` (
  `idTecnico` int(11) NOT NULL AUTO_INCREMENT,
  `nome` varchar(120) NOT NULL,
  `especialidade` varchar(100) DEFAULT NULL,
  `telefone` varchar(20) DEFAULT NULL,
  `ativo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`idTecnico`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tecnicos`
--

LOCK TABLES `tecnicos` WRITE;
/*!40000 ALTER TABLE `tecnicos` DISABLE KEYS */;
INSERT INTO `tecnicos` VALUES (1,'Lucas Almeida','Hardware e Notebooks','(11) 99111-2233',1),(2,'Ana Paula Ferreira','Redes e Servidores','(11) 99222-3344',1),(3,'Diego Martins','Impressoras e Suprimentos','(11) 99333-4455',1),(4,'Juliana Santos','Sistemas e Diagnóstico','(11) 99444-5566',1),(5,'Bruno Carvalho','Eletrônica e Placas','(11) 99555-6677',1),(6,'Patricia Lima','Suporte Geral','(11) 99666-7788',0);
/*!40000 ALTER TABLE `tecnicos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `usuarios`
--

DROP TABLE IF EXISTS `usuarios`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `usuarios` (
  `idUsuario` int(11) NOT NULL AUTO_INCREMENT,
  `nome` varchar(100) NOT NULL,
  `login` varchar(50) NOT NULL,
  `senha` varchar(255) NOT NULL,
  `perfil` enum('ADMIN','CONSULTOR') NOT NULL,
  `ativo` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`idUsuario`),
  UNIQUE KEY `login` (`login`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `usuarios`
--

LOCK TABLES `usuarios` WRITE;
/*!40000 ALTER TABLE `usuarios` DISABLE KEYS */;
INSERT INTO `usuarios` VALUES (1,'Danielle Gorte','daniellegorte','gorte@123','ADMIN',1),(2,'Arthur Araujo','arthuraraujo','araujo@123','ADMIN',1),(3,'Roberta Lansana','robertalansana','lansana@123','ADMIN',1),(4,'Pedro Matias','pedromatias','matias@123','CONSULTOR',1);
/*!40000 ALTER TABLE `usuarios` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping routines for database 'sigosdb'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-11-23 20:36:08
