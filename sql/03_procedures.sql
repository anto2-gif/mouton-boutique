-- =====================================================================
--  Mouton Boutique - Procedures stockees, fonctions et triggers
--  Fichier : 03_procedures.sql
--
--  Contenu (grille d'evaluation, partie II) :
--    - Procedures de CONSULTATION parametrees : sp_rechercher_clients, sp_rechercher_produits
--    - Procedure de CONSULTATION a sorties    : sp_stats_boutique
--    - Procedures d'ACTION parametrees        : sp_ajouter_client, sp_creer_commande, sp_ajouter_ligne_commande
--    - Fonctions parametrees                  : fn_total_commande, fn_prix_numerique
--    - Triggers sur `lignedecommande` et `produits`
-- =====================================================================

USE mouton_boutique;
SET NAMES utf8mb4;

DROP PROCEDURE IF EXISTS sp_rechercher_clients;
DROP PROCEDURE IF EXISTS sp_rechercher_produits;
DROP PROCEDURE IF EXISTS sp_stats_boutique;
DROP PROCEDURE IF EXISTS sp_ajouter_client;
DROP PROCEDURE IF EXISTS sp_creer_commande;
DROP PROCEDURE IF EXISTS sp_ajouter_ligne_commande;
DROP FUNCTION  IF EXISTS fn_total_commande;
DROP FUNCTION  IF EXISTS fn_prix_numerique;
DROP TRIGGER   IF EXISTS trg_lignedecommande_before_insert;
DROP TRIGGER   IF EXISTS trg_lignedecommande_after_insert;
DROP TRIGGER   IF EXISTS trg_lignedecommande_after_delete;
DROP TRIGGER   IF EXISTS trg_produits_before_insert;
DROP TRIGGER   IF EXISTS trg_produits_before_update;

DELIMITER $$

-- ---------------------------------------------------------------------
--  FONCTION UTILITAIRE : extraction d'un prix numerique depuis un texte
--  Gere les formats "a partir de 1 800 €" comme "289,90 €".
-- ---------------------------------------------------------------------
CREATE FUNCTION fn_prix_numerique(p_texte VARCHAR(100))
RETURNS DECIMAL(10,2)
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
END$$

-- ---------------------------------------------------------------------
--  PROCEDURE DE CONSULTATION PARAMETREE
--  Recherche multi-criteres : mot cle libre + ville
-- ---------------------------------------------------------------------
CREATE PROCEDURE sp_rechercher_clients(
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
END$$

-- ---------------------------------------------------------------------
--  PROCEDURE DE CONSULTATION PARAMETREE
--  Catalogue `produits` filtre par mot cle et/ou categorie
-- ---------------------------------------------------------------------
CREATE PROCEDURE sp_rechercher_produits(
    IN p_motCle      VARCHAR(100),
    IN p_idCategorie INT)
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
    ORDER BY p.name;
END$$

-- ---------------------------------------------------------------------
--  PROCEDURE DE CONSULTATION A PARAMETRES DE SORTIE
--  Alimente les cartes de statistiques du tableau de bord
-- ---------------------------------------------------------------------
CREATE PROCEDURE sp_stats_boutique(
    OUT p_nbClients      INT,
    OUT p_nbProduits     INT,
    OUT p_nbCommandes    INT,
    OUT p_chiffreAffaire DECIMAL(12,2))
BEGIN
    SELECT COUNT(*) INTO p_nbClients   FROM client;
    SELECT COUNT(*) INTO p_nbProduits  FROM produits;
    SELECT COUNT(*) INTO p_nbCommandes FROM commande;
    SELECT IFNULL(SUM(total), 0) INTO p_chiffreAffaire FROM commande;
END$$

-- ---------------------------------------------------------------------
--  PROCEDURE D'ACTION PARAMETREE
--  Ajout d'un client, renvoie l'identifiant genere
-- ---------------------------------------------------------------------
CREATE PROCEDURE sp_ajouter_client(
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
END$$

-- ---------------------------------------------------------------------
--  PROCEDURE D'ACTION PARAMETREE
--  Creation de l'entete de commande (total a 0, calcule par le trigger)
-- ---------------------------------------------------------------------
CREATE PROCEDURE sp_creer_commande(
    IN  p_idClient   INT,
    OUT p_idCommande INT)
BEGIN
    INSERT INTO commande (idClient, total, statut)
    VALUES (p_idClient, 0.00, 'validee');

    SET p_idCommande = LAST_INSERT_ID();
END$$

-- ---------------------------------------------------------------------
--  PROCEDURE D'ACTION PARAMETREE
--  Ajout d'une ligne : reprend le prix catalogue courant depuis `produits`,
--  puis laisse les triggers verifier/decrementer le stock et recalculer le total.
-- ---------------------------------------------------------------------
CREATE PROCEDURE sp_ajouter_ligne_commande(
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
END$$

-- ---------------------------------------------------------------------
--  FONCTION STOCKEE PARAMETREE
--  Retourne le montant total d'une commande a partir de ses lignes.
-- ---------------------------------------------------------------------
CREATE FUNCTION fn_total_commande(p_idCommande INT)
RETURNS DECIMAL(10,2)
READS SQL DATA
BEGIN
    DECLARE v_total DECIMAL(10,2);

    SELECT IFNULL(SUM(quantite * prixUnitaire), 0)
      INTO v_total
      FROM lignedecommande
     WHERE idCommande = p_idCommande;

    RETURN v_total;
END$$

-- ---------------------------------------------------------------------
--  TRIGGERS SUR `produits` : coherence des libelles et prix
-- ---------------------------------------------------------------------
CREATE TRIGGER trg_produits_before_insert
BEFORE INSERT ON produits
FOR EACH ROW
BEGIN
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
END$$

CREATE TRIGGER trg_produits_before_update
BEFORE UPDATE ON produits
FOR EACH ROW
BEGIN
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
END$$

-- ---------------------------------------------------------------------
--  TRIGGER 1 : controle du stock AVANT insertion de la ligne
-- ---------------------------------------------------------------------
CREATE TRIGGER trg_lignedecommande_before_insert
BEFORE INSERT ON lignedecommande
FOR EACH ROW
BEGIN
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
END$$

-- ---------------------------------------------------------------------
--  TRIGGER 2 : apres insertion, decrement du stock et recalcul du total
-- ---------------------------------------------------------------------
CREATE TRIGGER trg_lignedecommande_after_insert
AFTER INSERT ON lignedecommande
FOR EACH ROW
BEGIN
    UPDATE produits
       SET stock = stock - NEW.quantite
     WHERE id = NEW.idProduit;

    UPDATE commande
       SET total = fn_total_commande(NEW.idCommande)
     WHERE id = NEW.idCommande;
END$$

-- ---------------------------------------------------------------------
--  TRIGGER 3 : apres suppression d'une ligne, restitution du stock
-- ---------------------------------------------------------------------
CREATE TRIGGER trg_lignedecommande_after_delete
AFTER DELETE ON lignedecommande
FOR EACH ROW
BEGIN
    UPDATE produits
       SET stock = stock + OLD.quantite
     WHERE id = OLD.idProduit;

    UPDATE commande
       SET total = fn_total_commande(OLD.idCommande)
     WHERE id = OLD.idCommande;
END$$

DELIMITER ;
