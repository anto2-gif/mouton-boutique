
/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
DROP TABLE IF EXISTS `categorie`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `categorie` (
  `id` int NOT NULL AUTO_INCREMENT,
  `libelle` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

LOCK TABLES `categorie` WRITE;
/*!40000 ALTER TABLE `categorie` DISABLE KEYS */;
INSERT INTO `categorie` VALUES (1,'Fenêtres'),(2,'Portes'),(3,'Baies vitrées'),(4,'Volets'),(5,'Accessoires');
/*!40000 ALTER TABLE `categorie` ENABLE KEYS */;
UNLOCK TABLES;
DROP TABLE IF EXISTS `client`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `client` (
  `id` int NOT NULL AUTO_INCREMENT,
  `nom` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `prenom` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `rue` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `codePostal` varchar(5) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ville` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `tel` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `email` varchar(120) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `identifiant` varchar(120) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `password` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_client_email` (`email`),
  UNIQUE KEY `uq_client_identifiant` (`identifiant`),
  KEY `idx_client_nom` (`nom`,`prenom`),
  KEY `idx_client_ville` (`ville`)
) ENGINE=InnoDB AUTO_INCREMENT=23 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

LOCK TABLES `client` WRITE;
/*!40000 ALTER TABLE `client` DISABLE KEYS */;
INSERT INTO `client` (`id`, `nom`, `prenom`, `rue`, `codePostal`, `ville`, `tel`, `email`, `identifiant`, `password`) VALUES (1,'Martin','Sophie','14 rue des Lilas','49000','Angers','0612345678','sophie.martin@example.fr','sophie.martin','PBKDF2$100000$261a79645456d25967a849fca5027fc2$92ee2ae13e839a54713a0c8e2b9311923ba2c2a1f0785323b7869fd003aa687c'),(2,'Bernard','Lucas','3 impasse du Moulin','44000','Nantes','0623456789','lucas.bernard@example.fr','lucas.bernard','PBKDF2$100000$bba92fa4ff55bb0707de4c97439b0520$78d4f7ab45f0427b0ac7051b963969130f565d04d840dd45aeeaaf2fffb6ac47'),(3,'Dubois','Camille','27 avenue de la Gare','37000','Tours','0634567890','camille.dubois@example.fr','camille.dubois','PBKDF2$100000$2be833422659b74c05cde451fd640130$bb1a52938adaa8974680ba086d8350725073fb250d3fd20b0013e5e3728570d4'),(4,'Petit','Hugo','5 place du Marché','01000','Bourg-en-Bresse','0645678901','hugo.petit@example.fr','hugo.petit','PBKDF2$100000$a4c745485952541d895aa61d363cad34$98e52bdd118ec4ec848df1c99e544fade0b5cc49ebc6c53e1797e5d14eda2338'),(5,'Durand','Léa','88 route de Paris','72000','Le Mans','0656789012','lea.durand@example.fr','lea.durand','PBKDF2$100000$56f4d9a9b3dbd0cf6fc28c9635a77624$bcb6394542fbe3f71817e37d073ad8bbca63a559c1124ba5c30e5e1c6d593339'),(6,'Leroy','Nathan','9 rue des Écoles','35000','Rennes','0667890123','nathan.leroy@example.fr','nathan.leroy','PBKDF2$100000$74b43a14d589400705bd5e9f84aa0033$72a183cebebe040a32cb8a995381d33d3cffd15f10648aad057221dbaaae481a'),(7,'Moreau','Chloé','41 boulevard Foch','49000','Angers','0678901234','chloe.moreau@example.fr','chloe.moreau','PBKDF2$100000$37d43baafb3f795418c8e6f9b8155b18$00c4453e824e8de0dad6cbadf24ac1228d1545daded89044159ec2d8b4efb19b'),(8,'Simon','Louis','2 allée des Chênes','86000','Poitiers','0689012345','louis.simon@example.fr','louis.simon','PBKDF2$100000$fdcc357ba3d35fbd07e04f6db9f45aa5$dc0149f1464fd556ce13755dd9d36350c70f5a8f7c8fd4d987ab54f271a12a67'),(9,'Laurent','Manon','17 rue Victor Hugo','17000','La Rochelle','0690123456','manon.laurent@example.fr','manon.laurent','PBKDF2$100000$8489f06f034fb770c00d361d8c26250a$2a20a2023acb50ea0fc6b1712ff6a55a3056aa66cc6d0bd6706750506c327916'),(10,'Garnier','Thomas','60 avenue de Bretagne','44100','Nantes','0611223344','thomas.garnier@example.fr','thomas.garnier','PBKDF2$100000$0d0060f3d2ed991b698221cc60a15480$7bc73460860051ee58b2c765263fcf7b29c889c840f116ff597c1a7f35114522');
/*!40000 ALTER TABLE `client` ENABLE KEYS */;
UNLOCK TABLES;
DROP TABLE IF EXISTS `commande`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `commande` (
  `id` int NOT NULL AUTO_INCREMENT,
  `date` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `idClient` int DEFAULT NULL,
  `total` decimal(10,2) NOT NULL DEFAULT '0.00',
  `statut` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'validee',
  PRIMARY KEY (`id`),
  KEY `idClient` (`idClient`),
  KEY `idx_commande_statut` (`statut`),
  KEY `idx_commande_date` (`date`),
  CONSTRAINT `commande_ibfk_1` FOREIGN KEY (`idClient`) REFERENCES `client` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=39 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

LOCK TABLES `commande` WRITE;
/*!40000 ALTER TABLE `commande` DISABLE KEYS */;
INSERT INTO `commande` VALUES (1,'2026-10-15 10:30:00',1,1379.60,'validee'),(2,'2026-10-20 14:15:00',2,1200.00,'validee'),(3,'2026-11-02 09:45:00',3,840.00,'validee');
/*!40000 ALTER TABLE `commande` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50003 TRIGGER `trg_commande_after_update` AFTER UPDATE ON `commande` FOR EACH ROW BEGIN
    IF NOT (NEW.statut <=> OLD.statut) THEN
        IF NEW.statut = 'annulee' THEN
            UPDATE produits p
              JOIN lignedecommande l ON l.idProduit = p.id
               SET p.stock = p.stock + l.quantite
             WHERE l.idCommande = NEW.id;
        ELSEIF OLD.statut = 'annulee' THEN
            UPDATE produits p
              JOIN lignedecommande l ON l.idProduit = p.id
               SET p.stock = p.stock - l.quantite
             WHERE l.idCommande = NEW.id;
        END IF;
    END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
DROP TABLE IF EXISTS `devis`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `devis` (
  `id` int NOT NULL AUTO_INCREMENT,
  `client_id` int DEFAULT NULL,
  `prenom` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `nom` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `email` varchar(120) COLLATE utf8mb4_unicode_ci NOT NULL,
  `phone` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `projet` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `materiau` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `description` text COLLATE utf8mb4_unicode_ci,
  `panier_json` json DEFAULT NULL,
  `photos` json DEFAULT NULL,
  `token` char(32) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `status` enum('nouveau','contacte','visite','accepte','refuse') COLLATE utf8mb4_unicode_ci DEFAULT 'nouveau',
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_devis_token` (`token`),
  KEY `idx_devis_client` (`client_id`),
  CONSTRAINT `fk_devis_client` FOREIGN KEY (`client_id`) REFERENCES `client` (`id`) ON DELETE SET NULL
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

LOCK TABLES `devis` WRITE;
/*!40000 ALTER TABLE `devis` DISABLE KEYS */;
INSERT INTO `devis` VALUES (1,NULL,'Demonstration','Audit','demo@menuiserie-mouton.fr','06 12 34 56 78','fenetre','bois','Demande de devis de demonstration (creee pendant les tests de recette).','[{\"id\": 1, \"qty\": 2, \"name\": \"Fenetre Chene\"}]',NULL,'dfb95c3bebd80e6acd5a574f095de54c','nouveau','2026-11-03 14:22:01','2026-12-03 08:21:52');
/*!40000 ALTER TABLE `devis` ENABLE KEYS */;
UNLOCK TABLES;
DROP TABLE IF EXISTS `fournisseur`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `fournisseur` (
  `id` int NOT NULL AUTO_INCREMENT,
  `nom` varchar(30) COLLATE utf8mb4_unicode_ci NOT NULL,
  `rue` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `codePostal` varchar(5) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ville` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `tel` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `email` varchar(120) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

LOCK TABLES `fournisseur` WRITE;
/*!40000 ALTER TABLE `fournisseur` DISABLE KEYS */;
INSERT INTO `fournisseur` VALUES (1,'Menuiserie Duval','12 rue des Artisans','49000','Angers','0241123456','contact@duval-menuiserie.fr'),(2,'AluPro France','8 zone de la Gare','44000','Nantes','0240556677','commercial@alupro.fr'),(3,'Bois & Tradition','31 avenue du Chene','37000','Tours','0247334455','ventes@bois-tradition.fr');
/*!40000 ALTER TABLE `fournisseur` ENABLE KEYS */;
UNLOCK TABLES;
DROP TABLE IF EXISTS `lignedecommande`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `lignedecommande` (
  `idCommande` int NOT NULL,
  `idProduit` int NOT NULL,
  `quantite` int NOT NULL DEFAULT '1',
  `prixUnitaire` decimal(10,2) NOT NULL DEFAULT '0.00',
  PRIMARY KEY (`idCommande`,`idProduit`),
  KEY `idProduit` (`idProduit`),
  KEY `idCommande` (`idCommande`),
  CONSTRAINT `lignedecommande_ibfk_1` FOREIGN KEY (`idCommande`) REFERENCES `commande` (`id`),
  CONSTRAINT `lignedecommande_ibfk_2` FOREIGN KEY (`idProduit`) REFERENCES `produits` (`id`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

LOCK TABLES `lignedecommande` WRITE;
/*!40000 ALTER TABLE `lignedecommande` DISABLE KEYS */;
INSERT INTO `lignedecommande` VALUES (1,1,2,650.00),(1,11,4,19.90),(2,4,1,1200.00),(3,9,2,420.00);
/*!40000 ALTER TABLE `lignedecommande` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50003 TRIGGER `trg_lignedecommande_before_insert` BEFORE INSERT ON `lignedecommande` FOR EACH ROW BEGIN
    DECLARE v_stock INT;

    SELECT stock INTO v_stock FROM produits WHERE id = NEW.idProduit;

    IF v_stock IS NULL THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Produit inexistant : impossible d''ajouter la ligne.';
    END IF;

    IF v_stock < NEW.quantite THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Stock insuffisant pour ce produit.';
    END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50003 TRIGGER `trg_lignedecommande_after_insert` AFTER INSERT ON `lignedecommande` FOR EACH ROW BEGIN
    DECLARE v_statut VARCHAR(20);

    SELECT statut INTO v_statut FROM commande WHERE id = NEW.idCommande;

    IF v_statut IS NULL OR v_statut <> 'annulee' THEN
        UPDATE produits
           SET stock = stock - NEW.quantite
         WHERE id = NEW.idProduit;
    END IF;

    UPDATE commande
       SET total = fn_total_commande(NEW.idCommande)
     WHERE id = NEW.idCommande;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50003 TRIGGER `trg_lignedecommande_after_update` AFTER UPDATE ON `lignedecommande` FOR EACH ROW BEGIN
    DECLARE v_statut VARCHAR(20);

    SELECT statut INTO v_statut FROM commande WHERE id = NEW.idCommande;

    IF NOT (NEW.quantite <=> OLD.quantite) AND (v_statut IS NULL OR v_statut <> 'annulee') THEN
        UPDATE produits
           SET stock = stock + OLD.quantite - NEW.quantite
         WHERE id = NEW.idProduit;
    END IF;

    UPDATE commande
       SET total = fn_total_commande(NEW.idCommande)
     WHERE id = NEW.idCommande;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50003 TRIGGER `trg_lignedecommande_after_delete` AFTER DELETE ON `lignedecommande` FOR EACH ROW BEGIN
    DECLARE v_statut VARCHAR(20);

    SELECT statut INTO v_statut FROM commande WHERE id = OLD.idCommande;

    IF v_statut IS NULL OR v_statut <> 'annulee' THEN
        UPDATE produits
           SET stock = stock + OLD.quantite
         WHERE id = OLD.idProduit;
    END IF;

    UPDATE commande
       SET total = fn_total_commande(OLD.idCommande)
     WHERE id = OLD.idCommande;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
DROP TABLE IF EXISTS `panier_client`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `panier_client` (
  `idClient` int NOT NULL,
  `idProduit` int NOT NULL,
  `quantite` tinyint unsigned NOT NULL DEFAULT '1',
  `updated_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`idClient`,`idProduit`),
  KEY `idx_panier_client_produit` (`idProduit`),
  CONSTRAINT `fk_panier_client_produit` FOREIGN KEY (`idProduit`) REFERENCES `produits` (`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_panier_client_client` FOREIGN KEY (`idClient`) REFERENCES `client` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

LOCK TABLES `panier_client` WRITE;
/*!40000 ALTER TABLE `panier_client` DISABLE KEYS */;
/*!40000 ALTER TABLE `panier_client` ENABLE KEYS */;
UNLOCK TABLES;
DROP TABLE IF EXISTS `produits`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `produits` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `type` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'autre',
  `material` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'autre',
  `material_label` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `type_label` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `description` text COLLATE utf8mb4_unicode_ci,
  `prix` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `prix_unitaire` decimal(10,2) NOT NULL DEFAULT '0.00',
  `stock` int NOT NULL DEFAULT '0',
  `uw` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `dimensions` varchar(150) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `couleurs` varchar(200) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `image` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `active` tinyint(1) NOT NULL DEFAULT '1',
  `categorie_id` int DEFAULT NULL,
  `fournisseur_id` int DEFAULT NULL,
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `produits_ibfk_1` (`categorie_id`),
  KEY `produits_ibfk_2` (`fournisseur_id`),
  CONSTRAINT `produits_ibfk_1` FOREIGN KEY (`categorie_id`) REFERENCES `categorie` (`id`) ON DELETE SET NULL,
  CONSTRAINT `produits_ibfk_2` FOREIGN KEY (`fournisseur_id`) REFERENCES `fournisseur` (`id`) ON DELETE SET NULL
) ENGINE=InnoDB AUTO_INCREMENT=23 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

LOCK TABLES `produits` WRITE;
/*!40000 ALTER TABLE `produits` DISABLE KEYS */;
INSERT INTO `produits` VALUES (1,'Fenêtre Chêne Naturel','fenetre','bois','Bois','Fenêtre','Fenêtre à 2 vantaux en chêne massif, double vitrage 4/16/4, profil 68mm. Quincaillerie dorée incluse.','650 €',650.00,18,'Uw 1.1 W/m²K','Sur mesure — largeur jusqu\'à 1,4 m','Chêne naturel, teinte ou laqué','FenetreChene.webp',1,1,3,'2026-09-03 07:09:12','2026-12-03 07:42:45'),(2,'Fenêtre PVC Premium','fenetre','pvc','PVC','Fenêtre','Fenêtre PVC blanc RAL 9016, triple vitrage 4/16/4/16/4, profil 5 chambres 74mm. Isolation thermique exceptionnelle.','420 €',420.00,25,'Uw 0.8 W/m²K','Sur mesure — largeur jusqu\'à 2 m','Blanc, gris anthracite, bois foil','fenetrePVCBlanc.jpg',1,1,1,'2026-09-03 07:09:12','2026-12-03 07:42:45'),(3,'Baie Coulissante Alu','baie','alu','Aluminium','Baie vitrée','Grande baie coulissante en aluminium thermolaqué, double vitrage feuilleté, rail inox bas. Design ultra-fin.','1 800 €',1800.00,5,'Uw 1.3 W/m²K','Jusqu\'à 6 m de large','RAL au choix — anthracite, bronze, blanc','baieAluNoir.jpg',1,3,2,'2026-09-03 07:09:12','2026-12-03 07:42:45'),(4,'Porte Entrée Chêne Massif','porte','bois','Bois','Porte d\'entrée','Porte d\'entrée en chêne massif 68mm, serrure multipoints 5 points, vitrage dépoli intégrable.','1 200 €',1200.00,8,'Uw 1.0 W/m²K','Standard 900x2100 mm ou sur mesure','Teinte naturelle, vitrification ou laquée','porteChene.webp',1,2,3,'2026-09-03 07:09:12','2026-12-03 07:42:45'),(5,'Porte Entrée PVC Sécurité','porte','pvc','PVC','Porte d\'entrée','Porte d\'entrée PVC mousse polyuréthane expansée, serrure 3 points renforcée. Entretien zéro.','780 €',780.00,14,'Uw 0.9 W/m²K','Standard 900x2000 mm ou sur mesure','Blanc, anthracite, bois foil noyer ou chêne','portePVCGrise.jpg',1,2,1,'2026-09-03 07:09:12','2026-12-03 07:42:45'),(6,'Fenêtre Alu Architecte','fenetre','alu','Aluminium','Fenêtre','Fenêtre alu profil à rupture de pont thermique, simple ou double ouvrant. Finesse de profil 65mm.','580 €',580.00,12,'Uw 1.2 W/m²K','Sur mesure — hauteur jusqu\'à 2,4 m','RAL standard ou spécial — mate ou satinée','fenetreAluBlanc.jpg',1,1,2,'2026-09-03 07:09:12','2026-12-03 07:42:45'),(7,'Porte de garage sectionnelle','porte','alu','Aluminium','Porte','Porte de garage isolée motorisation incluse, 4 m x 2,5 m, panneau 40mm.','1 290 €',1290.00,4,'Ud 1.4 W/m²K','4000 x 2500 mm','Blanc, gris anthracite RAL 7016','porteGarage.jpeg',1,2,1,'2026-12-01 13:25:54','2026-12-03 07:42:45'),(8,'Baie vitrée 2 vantaux','baie','alu','Aluminium','Baie vitrée','Baie coulissante aluminium 2 vantaux, vitrage retardateur d\'effraction.','980 €',980.00,6,'Uw 1.3 W/m²K','2400 x 2150 mm','Noir sablé, gris anthracite, blanc','baieAlu02.jpeg',1,3,2,'2026-12-01 13:25:54','2026-12-03 07:42:45'),(9,'Volet roulant électrique','volet','alu','Aluminium','Volet','Volet roulant lames aluminium isolées avec télécommande radio somfy.','420 €',420.00,15,'ΔR 0.22 m²K/W','Sur mesure jusqu\'à 3 m','Blanc, gris aluminium, anthracite','voletRoulantAlu.jpeg',1,4,1,'2026-12-01 13:25:54','2026-12-03 07:42:45'),(10,'Volet battant bois','volet','bois','Bois','Volet','Paire de volets battants en chêne de France, pentures festonnées noires.','260 €',260.00,10,'ΔR 0.18 m²K/W','Sur mesure','Chêne brut, lasuré ou peint','voletBois01.jpeg',1,4,3,'2026-12-01 13:25:54','2026-12-03 07:42:45'),(11,'Poignée aluminium','accessoire','alu','Aluminium','Accessoire','Poignée de fenêtre aluminium anodisé, carré 7mm, visserie inox fournie.','19,90 €',19.90,80,NULL,'Standard carré 7 mm','Argent, noir mat, laiton','poigneeAlu.jpeg',1,5,2,'2026-12-01 13:25:54','2026-12-02 10:34:54'),(12,'Moustiquaire fixe','accessoire','alu','Aluminium','Accessoire','Cadre aluminium extrudé avec toile fibre de verre imputrescible.','59,00 €',59.00,40,NULL,'Recoupable jusqu\'à 1200 x 1500 mm','Blanc, gris anthracite','moustiquaireAlu.webp',1,5,2,'2026-12-01 13:25:54','2026-12-03 10:02:13');
/*!40000 ALTER TABLE `produits` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50003 TRIGGER `trg_produits_before_insert` BEFORE INSERT ON `produits` FOR EACH ROW BEGIN
    IF NEW.material_label IS NULL OR NEW.material_label = '' THEN
        SET NEW.material_label = CASE LOWER(NEW.material)
            WHEN 'alu'  THEN 'Aluminium'
            WHEN 'pvc'  THEN 'PVC'
            WHEN 'bois' THEN 'Bois'
            ELSE CONCAT(UPPER(LEFT(NEW.material, 1)), SUBSTRING(NEW.material, 2))
        END;
    END IF;

    IF NEW.type_label IS NULL OR NEW.type_label = '' THEN
        SET NEW.type_label = CASE LOWER(NEW.type)
            WHEN 'fenetre'    THEN 'Fenêtre'
            WHEN 'porte'      THEN 'Porte'
            WHEN 'baie'       THEN 'Baie vitrée'
            WHEN 'volet'      THEN 'Volet'
            WHEN 'accessoire' THEN 'Accessoire'
            ELSE CONCAT(UPPER(LEFT(NEW.type, 1)), SUBSTRING(NEW.type, 2))
        END;
    END IF;

    IF NEW.active IS NULL THEN
        SET NEW.active = 1;
    END IF;

    IF NEW.prix_unitaire > 0 AND (NEW.prix IS NULL OR NEW.prix = '') THEN
        SET NEW.prix = CONCAT(REPLACE(REPLACE(FORMAT(NEW.prix_unitaire, 2), ',', ' '), '.', ','), ' €');
    ELSEIF (NEW.prix_unitaire IS NULL OR NEW.prix_unitaire = 0) AND NEW.prix IS NOT NULL AND NEW.prix <> '' THEN
        SET NEW.prix_unitaire = fn_prix_numerique(NEW.prix);
    END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50003 TRIGGER `trg_produits_before_update` BEFORE UPDATE ON `produits` FOR EACH ROW BEGIN
    IF NOT (NEW.material <=> OLD.material) OR NEW.material_label IS NULL OR NEW.material_label = '' THEN
        SET NEW.material_label = CASE LOWER(NEW.material)
            WHEN 'alu'  THEN 'Aluminium'
            WHEN 'pvc'  THEN 'PVC'
            WHEN 'bois' THEN 'Bois'
            ELSE CONCAT(UPPER(LEFT(NEW.material, 1)), SUBSTRING(NEW.material, 2))
        END;
    END IF;

    IF NOT (NEW.type <=> OLD.type) OR NEW.type_label IS NULL OR NEW.type_label = '' THEN
        SET NEW.type_label = CASE LOWER(NEW.type)
            WHEN 'fenetre'    THEN 'Fenêtre'
            WHEN 'porte'      THEN 'Porte'
            WHEN 'baie'       THEN 'Baie vitrée'
            WHEN 'volet'      THEN 'Volet'
            WHEN 'accessoire' THEN 'Accessoire'
            ELSE CONCAT(UPPER(LEFT(NEW.type, 1)), SUBSTRING(NEW.type, 2))
        END;
    END IF;

    IF NOT (NEW.prix_unitaire <=> OLD.prix_unitaire) AND (NEW.prix IS NULL OR NEW.prix = '' OR (NEW.prix <=> OLD.prix)) THEN
        SET NEW.prix = CONCAT(REPLACE(REPLACE(FORMAT(NEW.prix_unitaire, 2), ',', ' '), '.', ','), ' €');
    ELSEIF NOT (NEW.prix <=> OLD.prix) AND (NEW.prix_unitaire <=> OLD.prix_unitaire) THEN
        SET NEW.prix_unitaire = fn_prix_numerique(NEW.prix);
    END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
DROP TABLE IF EXISTS `realisations`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `realisations` (
  `id` int NOT NULL AUTO_INCREMENT,
  `titre` varchar(200) COLLATE utf8mb4_unicode_ci NOT NULL,
  `lieu` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `annee` varchar(10) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `materiau` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `description` text COLLATE utf8mb4_unicode_ci,
  `image` varchar(200) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

LOCK TABLES `realisations` WRITE;
/*!40000 ALTER TABLE `realisations` DISABLE KEYS */;
INSERT INTO `realisations` VALUES (1,'Rénovation complète maison normande','Rouen','2024','Bois','Douze fenêtres en chêne massif remplacées en une semaine, avec conservation des moulures d\'origine et double vitrage 4/16/4.','RenoFenetre.webp','2026-11-03 14:35:54'),(2,'Baie vitrée sur mesure','Caen','2024','Aluminium','Baie coulissante aluminium de 4,20 m de large, rail encastré dans la dalle existante et vitrage feuilleté de sécurité.','BaieVitreAluGris01.jpg','2026-11-03 14:35:54');
/*!40000 ALTER TABLE `realisations` ENABLE KEYS */;
UNLOCK TABLES;
DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `id` int NOT NULL AUTO_INCREMENT,
  `identifiant` varchar(120) COLLATE utf8mb4_unicode_ci NOT NULL,
  `prenom` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `password` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `nom` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `email` varchar(120) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `role` enum('admin','user') COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'user',
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `jeton_remember` varchar(64) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `identifiant` (`identifiant`),
  UNIQUE KEY `uk_users_email` (`email`)
) ENGINE=InnoDB AUTO_INCREMENT=48 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'MoutonChef',NULL,'PBKDF2$100000$e67eaec0a294d594982f0ce215ebb570$665d297982b0e76f5a3834e87337af94c04da60b019454c0613355c9dd4bc69a','Mouton',NULL,'admin','2026-12-02 10:00:40','2026-12-03 07:45:58',NULL),(2,'MoutonVendeur1',NULL,'PBKDF2$100000$9d5758c37d643d1ecf299a7f353d0da2$0459056c168771ebec5dbd20de246a77aaa678e59a92fcaa76f063415aaaebf9','Vendeur',NULL,'user','2026-12-02 10:02:08','2026-12-02 10:12:33',NULL),(36,'Antonin','Antonin','PBKDF2$100000$8e3afcab714aa30bd3c9c3e7bb8034f6$a6893f98e115aa45fcae163434005aa2aee1ba188f7b1e266886af1462f5f3c7','Mouton','anto.mout2007@gmail.com','user','2026-12-03 09:41:03','2026-12-03 09:41:03',NULL);
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 DROP FUNCTION IF EXISTS `fn_prix_numerique` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
CREATE FUNCTION `fn_prix_numerique`(p_texte VARCHAR(100)) RETURNS decimal(10,2)
    DETERMINISTIC
BEGIN
    DECLARE v_num VARCHAR(30) DEFAULT '';
    DECLARE v_i   INT DEFAULT 1;
    DECLARE v_car CHAR(1);
    DECLARE v_dec TINYINT DEFAULT 0;

    IF p_texte IS NULL THEN
        RETURN 0.00;
    END IF;

    WHILE v_i <= CHAR_LENGTH(p_texte) DO
        SET v_car = SUBSTRING(p_texte, v_i, 1);
        IF v_car BETWEEN '0' AND '9' THEN
            SET v_num = CONCAT(v_num, v_car);
        ELSEIF (v_car = ',' OR v_car = '.') AND v_dec = 0 AND v_num <> '' THEN
            SET v_num = CONCAT(v_num, '.');
            SET v_dec = 1;
        END IF;
        SET v_i = v_i + 1;
    END WHILE;

    IF v_num = '' OR v_num = '.' THEN
        RETURN 0.00;
    END IF;

    RETURN CAST(v_num AS DECIMAL(10,2));
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP FUNCTION IF EXISTS `fn_total_commande` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
CREATE FUNCTION `fn_total_commande`(p_idCommande INT) RETURNS decimal(10,2)
    READS SQL DATA
BEGIN
    DECLARE v_total DECIMAL(10,2);

    SELECT IFNULL(SUM(quantite * prixUnitaire), 0)
      INTO v_total
      FROM lignedecommande
     WHERE idCommande = p_idCommande;

    RETURN v_total;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `sp_ajouter_client` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
CREATE PROCEDURE `sp_ajouter_client`(
    IN  p_nom        VARCHAR(50),
    IN  p_prenom     VARCHAR(50),
    IN  p_rue        VARCHAR(255),
    IN  p_codePostal VARCHAR(5),
    IN  p_ville      VARCHAR(255),
    IN  p_tel        VARCHAR(20),
    IN  p_email      VARCHAR(120),
    OUT p_idClient   INT)
BEGIN
    INSERT INTO client (nom, prenom, rue, codePostal, ville, tel, email)
    VALUES (p_nom, p_prenom, p_rue, p_codePostal, p_ville, p_tel, p_email);

    SET p_idClient = LAST_INSERT_ID();
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `sp_definir_identifiants_client` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
CREATE PROCEDURE `sp_definir_identifiants_client`(
    IN p_idClient    INT,
    IN p_identifiant VARCHAR(120),
    IN p_password    VARCHAR(255))
BEGIN
    UPDATE client
       SET identifiant = p_identifiant,
           password    = p_password
     WHERE id = p_idClient;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `sp_ajouter_ligne_commande` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
CREATE PROCEDURE `sp_ajouter_ligne_commande`(
    IN p_idCommande INT,
    IN p_idProduit  INT,
    IN p_quantite   INT)
BEGIN
    DECLARE v_prix       DECIMAL(10,2);
    DECLARE v_prix_texte VARCHAR(100);

    SELECT prix_unitaire, prix
      INTO v_prix, v_prix_texte
      FROM produits
     WHERE id = p_idProduit;

    IF v_prix IS NULL OR v_prix <= 0 THEN
        SET v_prix = fn_prix_numerique(v_prix_texte);
    END IF;

    INSERT INTO lignedecommande (idCommande, idProduit, quantite, prixUnitaire)
    VALUES (p_idCommande, p_idProduit, p_quantite, IFNULL(v_prix, 0.00));
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `sp_creer_commande` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
CREATE PROCEDURE `sp_creer_commande`(
    IN  p_idClient   INT,
    OUT p_idCommande INT)
BEGIN
    INSERT INTO commande (idClient, total, statut)
    VALUES (p_idClient, 0.00, 'validee');

    SET p_idCommande = LAST_INSERT_ID();
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `sp_produits_a_reapprovisionner` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
CREATE PROCEDURE `sp_produits_a_reapprovisionner`()
BEGIN
    SELECT p.id,
           p.name,
           p.type,
           p.type_label,
           p.material,
           p.material_label,
           p.description,
           p.prix,
           p.prix_unitaire,
           p.stock,
           p.seuil,
           p.uw,
           p.dimensions,
           p.couleurs,
           p.image,
           p.active,
           p.categorie_id,
           c.libelle  AS libelleCategorie,
           p.fournisseur_id,
           f.nom      AS nomFournisseur
    FROM produits p
    LEFT JOIN categorie   c ON c.id = p.categorie_id
    LEFT JOIN fournisseur f ON f.id = p.fournisseur_id
    WHERE p.active = 1
      AND p.stock <= p.seuil
    ORDER BY (p.stock - p.seuil), p.name;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `sp_rechercher_clients` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
CREATE PROCEDURE `sp_rechercher_clients`(
    IN p_motCle VARCHAR(100),
    IN p_ville  VARCHAR(100))
BEGIN
    SELECT id, nom, prenom, rue, codePostal, ville, tel, email
    FROM client
    WHERE (p_motCle IS NULL OR p_motCle = ''
           OR nom    LIKE CONCAT('%', p_motCle, '%')
           OR prenom LIKE CONCAT('%', p_motCle, '%')
           OR email  LIKE CONCAT('%', p_motCle, '%')
           OR tel    LIKE CONCAT('%', p_motCle, '%'))
      AND (p_ville IS NULL OR p_ville = ''
           OR ville LIKE CONCAT('%', p_ville, '%'))
    ORDER BY nom, prenom;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `sp_rechercher_produits` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
CREATE PROCEDURE `sp_rechercher_produits`(
    IN p_motCle      VARCHAR(100),
    IN p_idCategorie INT,
    IN p_prixMin     DECIMAL(10,2),
    IN p_prixMax     DECIMAL(10,2),
    IN p_material    VARCHAR(50))
BEGIN
    SELECT p.id,
           p.name,
           p.type,
           p.type_label,
           p.material,
           p.material_label,
           p.description,
           p.prix,
           p.prix_unitaire,
           p.stock,
           p.seuil,
           p.uw,
           p.dimensions,
           p.couleurs,
           p.image,
           p.active,
           p.categorie_id,
           c.libelle  AS libelleCategorie,
           p.fournisseur_id,
           f.nom      AS nomFournisseur
    FROM produits p
    LEFT JOIN categorie   c ON c.id = p.categorie_id
    LEFT JOIN fournisseur f ON f.id = p.fournisseur_id
    WHERE (p_motCle IS NULL OR p_motCle = ''
           OR p.name           LIKE CONCAT('%', p_motCle, '%')
           OR p.description    LIKE CONCAT('%', p_motCle, '%')
           OR p.material_label LIKE CONCAT('%', p_motCle, '%')
           OR p.type_label     LIKE CONCAT('%', p_motCle, '%')
           OR p.uw             LIKE CONCAT('%', p_motCle, '%'))
      AND (p_idCategorie IS NULL OR p_idCategorie = 0 OR p.categorie_id = p_idCategorie)
      AND (p_prixMin IS NULL OR p.prix_unitaire >= p_prixMin)
      AND (p_prixMax IS NULL OR p.prix_unitaire <= p_prixMax)
      AND (p_material IS NULL OR p_material = '' OR p.material = p_material)
    ORDER BY p.name;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `sp_stats_boutique` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
CREATE PROCEDURE `sp_stats_boutique`(
    OUT p_nbClients      INT,
    OUT p_nbProduits     INT,
    OUT p_nbCommandes    INT,
    OUT p_chiffreAffaire DECIMAL(12,2))
BEGIN
    SELECT COUNT(*) INTO p_nbClients   FROM client;
    SELECT COUNT(*) INTO p_nbProduits  FROM produits;
    SELECT COUNT(*) INTO p_nbCommandes FROM commande;
    
    SELECT IFNULL(SUM(total), 0) INTO p_chiffreAffaire
      FROM commande
     WHERE statut <> 'annulee';
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `sp_stats_boutique_v2` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = cp850 */ ;
/*!50003 SET character_set_results = cp850 */ ;
/*!50003 SET collation_connection  = cp850_general_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = '' */ ;
DELIMITER ;;
CREATE PROCEDURE `sp_stats_boutique_v2`()
BEGIN
    SELECT (SELECT COUNT(*) FROM produits WHERE active = 1) AS nbProduits,
           (SELECT COUNT(*) FROM categorie)                AS nbCategories,
           (SELECT COUNT(*) FROM realisations)             AS nbRealisations,
           (SELECT COUNT(*) FROM devis)                    AS nbDevis;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

