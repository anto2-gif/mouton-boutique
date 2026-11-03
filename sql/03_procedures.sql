-- =====================================================================
--  Mouton Boutique - Procedures stockees, fonction et triggers
--  Fichier : 03_procedures.sql
--
--  Contenu (grille d'evaluation, partie II) :
--    - 1 procedure de CONSULTATION parametree  : sp_rechercher_clients
--    - 1 procedure de CONSULTATION parametree  : sp_rechercher_produits
--    - 1 procedure de CONSULTATION a sorties   : sp_stats_boutique
--    - 1 procedure d'ACTION parametree         : sp_ajouter_client
--    - 1 procedure d'ACTION parametree         : sp_creer_commande
--    - 1 procedure d'ACTION parametree         : sp_ajouter_ligne_commande
--    - 1 FONCTION parametree                   : fn_total_commande
--    - 3 TRIGGERS (verification stock, maj stock + total, restitution)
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
DROP TRIGGER   IF EXISTS trg_lignedecommande_before_insert;
DROP TRIGGER   IF EXISTS trg_lignedecommande_after_insert;
DROP TRIGGER   IF EXISTS trg_lignedecommande_after_delete;

DELIMITER $$

-- ---------------------------------------------------------------------
--  PROCEDURE DE CONSULTATION PARAMETREE
--  Recherche multi-criteres : mot cle libre + ville
--  Un parametre vide ou NULL neutralise le critere correspondant.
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
--  Catalogue filtre par mot cle et/ou categorie
-- ---------------------------------------------------------------------
CREATE PROCEDURE sp_rechercher_produits(
    IN p_motCle     VARCHAR(100),
    IN p_idCategorie INT)
BEGIN
    SELECT p.id,
           p.nom,
           p.description,
           p.prix,
           p.stock,
           p.image,
           p.idCategorie,
           c.libelle  AS libelleCategorie,
           p.idFournisseur,
           f.nom      AS nomFournisseur
    FROM produit p
    LEFT JOIN categorie   c ON c.id = p.idCategorie
    LEFT JOIN fournisseur f ON f.id = p.idFournisseur
    WHERE (p_motCle IS NULL OR p_motCle = ''
           OR p.nom LIKE CONCAT('%', p_motCle, '%')
           OR p.description LIKE CONCAT('%', p_motCle, '%'))
      AND (p_idCategorie IS NULL OR p_idCategorie = 0 OR p.idCategorie = p_idCategorie)
    ORDER BY p.nom;
END$$

-- ---------------------------------------------------------------------
--  PROCEDURE DE CONSULTATION A PARAMETRES DE SORTIE
--  Alimente les cartes de statistiques du tableau de bord
-- ---------------------------------------------------------------------
CREATE PROCEDURE sp_stats_boutique(
    OUT p_nbClients    INT,
    OUT p_nbProduits   INT,
    OUT p_nbCommandes  INT,
    OUT p_chiffreAffaire DECIMAL(12,2))
BEGIN
    SELECT COUNT(*) INTO p_nbClients  FROM client;
    SELECT COUNT(*) INTO p_nbProduits FROM produit;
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
--  Ajout d'une ligne : reprend le prix catalogue courant, puis laisse
--  les triggers verifier le stock, le decrementer et recalculer le total.
-- ---------------------------------------------------------------------
CREATE PROCEDURE sp_ajouter_ligne_commande(
    IN p_idCommande INT,
    IN p_idProduit  INT,
    IN p_quantite   INT)
BEGIN
    DECLARE v_prix DECIMAL(8,2);

    SELECT prix INTO v_prix FROM produit WHERE id = p_idProduit;

    INSERT INTO lignedecommande (idCommande, idProduit, quantite, prixUnitaire)
    VALUES (p_idCommande, p_idProduit, p_quantite, IFNULL(v_prix, 0));
END$$

-- ---------------------------------------------------------------------
--  FONCTION STOCKEE PARAMETREE
--  Retourne le montant total d'une commande a partir de ses lignes.
--  Utilisee par le trigger et par l'application (recapitulatif / PDF).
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
--  TRIGGER 1 : controle du stock AVANT insertion de la ligne
--  Levee d'erreur SQL si le stock est insuffisant : la commande est
--  refusee proprement, sans laisser de ligne incoherente.
-- ---------------------------------------------------------------------
CREATE TRIGGER trg_lignedecommande_before_insert
BEFORE INSERT ON lignedecommande
FOR EACH ROW
BEGIN
    DECLARE v_stock INT;

    SELECT stock INTO v_stock FROM produit WHERE id = NEW.idProduit;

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
--  C'est l'appel automatique de trigger demande par la grille.
-- ---------------------------------------------------------------------
CREATE TRIGGER trg_lignedecommande_after_insert
AFTER INSERT ON lignedecommande
FOR EACH ROW
BEGIN
    UPDATE produit
       SET stock = stock - NEW.quantite
     WHERE id = NEW.idProduit;

    UPDATE commande
       SET total = fn_total_commande(NEW.idCommande)
     WHERE id = NEW.idCommande;
END$$

-- ---------------------------------------------------------------------
--  TRIGGER 3 : apres suppression d'une ligne, restitution du stock
--  et nouveau calcul du total (coherence de la commande).
-- ---------------------------------------------------------------------
CREATE TRIGGER trg_lignedecommande_after_delete
AFTER DELETE ON lignedecommande
FOR EACH ROW
BEGIN
    UPDATE produit
       SET stock = stock + OLD.quantite
     WHERE id = OLD.idProduit;

    UPDATE commande
       SET total = fn_total_commande(OLD.idCommande)
     WHERE id = OLD.idCommande;
END$$

DELIMITER ;
