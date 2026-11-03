-- =====================================================================
--  Mouton Boutique - Migration de la base EXISTANTE
--  Fichier : 02_maj_base_existante.sql
--
--  A executer UNE SEULE FOIS si la base mouton_boutique existe deja
--  (celle livree avec le projet). Sans effet sur une base creee avec
--  01_schema.sql.
--
--  Corrige :
--    - encodage latin1 -> utf8mb4 (accents)
--    - code postal chaine (01000) et non entier
--    - email client elargi et unique
--    - ajout de produit.stock           (trigger de stock)
--    - ajout de commande.total/statut   (total recalcule par trigger)
--    - ajout de lignedecommande.prixUnitaire (prix historique)
--    - commande.date en DATETIME
-- =====================================================================

USE mouton_boutique;
SET NAMES utf8mb4;

ALTER DATABASE mouton_boutique CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

ALTER TABLE categorie       CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE fournisseur     CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE client          CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE produit         CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE users           CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE commande        CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE lignedecommande CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- client : la colonne prenom manquait dans le schema d'origine alors que
-- l'application l'utilise : on l'ajoute avant tout le reste.
ALTER TABLE client
    ADD COLUMN prenom VARCHAR(50) NOT NULL DEFAULT '' AFTER nom;

-- client : code postal en chaine, email plus large et unique
ALTER TABLE client
    MODIFY nom        VARCHAR(50)  NOT NULL,
    MODIFY prenom     VARCHAR(50)  NOT NULL,
    MODIFY rue        VARCHAR(255) DEFAULT NULL,
    MODIFY codePostal VARCHAR(5)   DEFAULT NULL,
    MODIFY ville      VARCHAR(255) DEFAULT NULL,
    MODIFY tel        VARCHAR(20)  DEFAULT NULL,
    MODIFY email      VARCHAR(120) DEFAULT NULL;

ALTER TABLE client ADD UNIQUE KEY uq_client_email (email);
ALTER TABLE client ADD KEY idx_client_nom (nom, prenom);

-- fournisseur : coherence avec client
ALTER TABLE fournisseur
    MODIFY codePostal VARCHAR(5)   DEFAULT NULL,
    MODIFY tel        VARCHAR(20)  DEFAULT NULL,
    MODIFY email      VARCHAR(120) DEFAULT NULL;

-- produit : stock + prix/description elargis
ALTER TABLE produit
    MODIFY nom         VARCHAR(100) NOT NULL,
    MODIFY description VARCHAR(255) DEFAULT NULL,
    MODIFY prix        DECIMAL(8,2) NOT NULL DEFAULT 0.00,
    MODIFY image       VARCHAR(255) DEFAULT NULL,
    ADD COLUMN stock   INT(11)      NOT NULL DEFAULT 0 AFTER prix;

-- commande : date reelle + total + statut
ALTER TABLE commande
    MODIFY `date` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN total  DECIMAL(10,2) NOT NULL DEFAULT 0.00 AFTER idClient,
    ADD COLUMN statut VARCHAR(20)   NOT NULL DEFAULT 'validee' AFTER total;

-- lignedecommande : prix historique
ALTER TABLE lignedecommande
    MODIFY quantite INT(11) NOT NULL DEFAULT 1,
    ADD COLUMN prixUnitaire DECIMAL(8,2) NOT NULL DEFAULT 0.00 AFTER quantite;
