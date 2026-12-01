-- =====================================================================
--  Mouton Boutique - Migration / harmonisation de la base EXISTANTE
--  Fichier : 02_maj_base_existante.sql
--
--  Idempotent : peut etre execute sur une base existante contenant
--  l'ancienne table `produit` et/ou la table `produits` du site web.
--
--  Actions :
--    - passage complet en utf8mb4_unicode_ci
--    - ajout des colonnes manquantes sur `produits` :
--        prix_unitaire DECIMAL(10,2), stock INT, fournisseur_id INT, updated_at
--    - index et cles etrangeres (categorie_id, fournisseur_id) sur `produits`
--    - bascule de la cle etrangere lignedecommande_ibfk_2 vers `produits(id)`
--    - suppression de l'ancienne table `produit`
-- =====================================================================

USE mouton_boutique;
SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

ALTER DATABASE mouton_boutique CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS produits (
    id             INT(11)       NOT NULL AUTO_INCREMENT,
    name           VARCHAR(150)  NOT NULL,
    type           VARCHAR(50)   NOT NULL DEFAULT 'autre',
    material       VARCHAR(50)   NOT NULL DEFAULT 'autre',
    material_label VARCHAR(50)   DEFAULT NULL,
    type_label     VARCHAR(50)   DEFAULT NULL,
    description    TEXT          DEFAULT NULL,
    prix           VARCHAR(100)  DEFAULT NULL,
    prix_unitaire  DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    stock          INT(11)       NOT NULL DEFAULT 0,
    uw             VARCHAR(50)   DEFAULT NULL,
    dimensions     VARCHAR(150)  DEFAULT NULL,
    couleurs       VARCHAR(200)  DEFAULT NULL,
    image          VARCHAR(255)  DEFAULT NULL,
    active         TINYINT(1)    NOT NULL DEFAULT 1,
    categorie_id   INT(11)       DEFAULT NULL,
    fournisseur_id INT(11)       DEFAULT NULL,
    created_at     TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at     TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

ALTER TABLE categorie       CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE fournisseur     CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE client          CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE produits        CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE users           CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE commande        CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE lignedecommande CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

DROP PROCEDURE IF EXISTS sp_tmp_migrer_produits;

DELIMITER $$
CREATE PROCEDURE sp_tmp_migrer_produits()
BEGIN
    -- Ajout de client.prenom si absent
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = 'mouton_boutique' AND TABLE_NAME = 'client' AND COLUMN_NAME = 'prenom'
    ) THEN
        ALTER TABLE client ADD COLUMN prenom VARCHAR(50) NOT NULL DEFAULT '' AFTER nom;
    END IF;

    -- Ajout de produits.prix_unitaire si absent
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = 'mouton_boutique' AND TABLE_NAME = 'produits' AND COLUMN_NAME = 'prix_unitaire'
    ) THEN
        ALTER TABLE produits ADD COLUMN prix_unitaire DECIMAL(10,2) NOT NULL DEFAULT 0.00 AFTER prix;
    END IF;

    -- Ajout de produits.stock si absent
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = 'mouton_boutique' AND TABLE_NAME = 'produits' AND COLUMN_NAME = 'stock'
    ) THEN
        ALTER TABLE produits ADD COLUMN stock INT(11) NOT NULL DEFAULT 0 AFTER prix_unitaire;
    END IF;

    -- Ajout de produits.fournisseur_id si absent
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = 'mouton_boutique' AND TABLE_NAME = 'produits' AND COLUMN_NAME = 'fournisseur_id'
    ) THEN
        ALTER TABLE produits ADD COLUMN fournisseur_id INT(11) DEFAULT NULL AFTER categorie_id;
    END IF;

    -- Ajout de produits.updated_at si absent
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = 'mouton_boutique' AND TABLE_NAME = 'produits' AND COLUMN_NAME = 'updated_at'
    ) THEN
        ALTER TABLE produits ADD COLUMN updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP AFTER created_at;
    END IF;

    -- Normalisation des colonnes de produits et lignedecommande
    ALTER TABLE produits
        MODIFY name           VARCHAR(150) NOT NULL,
        MODIFY type           VARCHAR(50)  NOT NULL DEFAULT 'autre',
        MODIFY material       VARCHAR(50)  NOT NULL DEFAULT 'autre',
        MODIFY image          VARCHAR(255) DEFAULT NULL,
        MODIFY active         TINYINT(1)   NOT NULL DEFAULT 1;

    ALTER TABLE lignedecommande
        MODIFY prixUnitaire   DECIMAL(10,2) NOT NULL DEFAULT 0.00;

    -- Ajout des cles etrangeres sur produits si absentes
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
        WHERE TABLE_SCHEMA = 'mouton_boutique' AND TABLE_NAME = 'produits' AND CONSTRAINT_NAME = 'produits_ibfk_1'
    ) THEN
        ALTER TABLE produits ADD CONSTRAINT produits_ibfk_1 FOREIGN KEY (categorie_id) REFERENCES categorie (id) ON DELETE SET NULL;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
        WHERE TABLE_SCHEMA = 'mouton_boutique' AND TABLE_NAME = 'produits' AND CONSTRAINT_NAME = 'produits_ibfk_2'
    ) THEN
        ALTER TABLE produits ADD CONSTRAINT produits_ibfk_2 FOREIGN KEY (fournisseur_id) REFERENCES fournisseur (id) ON DELETE SET NULL;
    END IF;

    -- Nettoyage de l'ancienne contrainte sur lignedecommande si elle pointe encore vers `produit`
    IF EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
        WHERE TABLE_SCHEMA = 'mouton_boutique'
          AND TABLE_NAME = 'lignedecommande'
          AND CONSTRAINT_NAME = 'lignedecommande_ibfk_2'
          AND REFERENCED_TABLE_NAME = 'produit'
    ) THEN
        ALTER TABLE lignedecommande DROP FOREIGN KEY lignedecommande_ibfk_2;
    END IF;

    -- Si aucune contrainte lignedecommande_ibfk_2 n'existe vers `produits`, on la cree apres nettoyage des lignes orphelines
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
        WHERE TABLE_SCHEMA = 'mouton_boutique'
          AND TABLE_NAME = 'lignedecommande'
          AND CONSTRAINT_NAME = 'lignedecommande_ibfk_2'
          AND REFERENCED_TABLE_NAME = 'produits'
    ) THEN
        DELETE FROM lignedecommande WHERE idProduit NOT IN (SELECT id FROM produits);
        ALTER TABLE lignedecommande
            ADD CONSTRAINT lignedecommande_ibfk_2 FOREIGN KEY (idProduit) REFERENCES produits (id) ON DELETE RESTRICT;
    END IF;
END$$
DELIMITER ;

CALL sp_tmp_migrer_produits();
DROP PROCEDURE IF EXISTS sp_tmp_migrer_produits;

-- Suppression definitive de l'ancienne table obsolete `produit`
DROP TABLE IF EXISTS produit;

SET FOREIGN_KEY_CHECKS = 1;
