-- =====================================================================
--  Mouton Boutique - Script de creation de la base de donnees
--  Fichier : 01_schema.sql
--  SGBD    : MySQL 5.7 / MariaDB (WAMP)
--  Encodage: utf8mb4 (accents et emojis correctement stockes)
--
--  A executer en premier sur une machine neuve, puis :
--    02_maj_base_existante.sql  (uniquement si la base existe deja)
--    03_procedures.sql
--    04_donnees_demo.sql
--    05_comptes.sql
-- =====================================================================

CREATE DATABASE IF NOT EXISTS mouton_boutique
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE mouton_boutique;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ---------------------------------------------------------------------
-- categorie : rattachement commercial des produits
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS categorie (
    id      INT(11)     NOT NULL AUTO_INCREMENT,
    libelle VARCHAR(50) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_categorie_libelle (libelle)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- fournisseur : origine des produits
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS fournisseur (
    id         INT(11)      NOT NULL AUTO_INCREMENT,
    nom        VARCHAR(50)  NOT NULL,
    rue        VARCHAR(255) DEFAULT NULL,
    codePostal VARCHAR(5)   DEFAULT NULL,
    ville      VARCHAR(255) DEFAULT NULL,
    tel        VARCHAR(20)  DEFAULT NULL,
    email      VARCHAR(120) DEFAULT NULL,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- client : clients de la boutique
-- Le code postal est une chaine : il peut commencer par 0 (ex : 01000)
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS client (
    id         INT(11)      NOT NULL AUTO_INCREMENT,
    nom        VARCHAR(50)  NOT NULL,
    prenom     VARCHAR(50)  NOT NULL,
    rue        VARCHAR(255) DEFAULT NULL,
    codePostal VARCHAR(5)   DEFAULT NULL,
    ville      VARCHAR(255) DEFAULT NULL,
    tel        VARCHAR(20)  DEFAULT NULL,
    email      VARCHAR(120) DEFAULT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_client_email (email),
    KEY idx_client_nom (nom, prenom)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- produits : catalogue unifie (application Windows + site web)
-- stock est decremente automatiquement par le trigger
-- prix_unitaire porte le prix exact TTC ; prix porte le libelle vitrine
-- ---------------------------------------------------------------------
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
    PRIMARY KEY (id),
    KEY idx_produits_name (name),
    KEY idx_produits_active (active),
    KEY produits_ibfk_1 (categorie_id),
    KEY produits_ibfk_2 (fournisseur_id),
    CONSTRAINT produits_ibfk_1 FOREIGN KEY (categorie_id)   REFERENCES categorie (id)   ON DELETE SET NULL,
    CONSTRAINT produits_ibfk_2 FOREIGN KEY (fournisseur_id) REFERENCES fournisseur (id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- users : comptes applicatifs (authentification + role)
-- Le mot de passe n'est JAMAIS stocke en clair : PBKDF2-HMAC-SHA256,
-- 100 000 iterations, sel aleatoire (voir GestionUtilisateurs.cs)
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS users (
    id          INT(11)      NOT NULL AUTO_INCREMENT,
    identifiant VARCHAR(120) NOT NULL,
    password    VARCHAR(255) NOT NULL,
    nom         VARCHAR(100) DEFAULT NULL,
    role        ENUM('admin','user') NOT NULL DEFAULT 'user',
    created_at  TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at  TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY identifiant (identifiant)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- commande : entete de commande
-- total est recalcule automatiquement par le trigger apres chaque ligne
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS commande (
    id       INT(11)       NOT NULL AUTO_INCREMENT,
    `date`   DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    idClient INT(11)       NOT NULL,
    total    DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    statut   VARCHAR(20)   NOT NULL DEFAULT 'validee',
    PRIMARY KEY (id),
    KEY commande_ibfk_1 (idClient),
    CONSTRAINT commande_ibfk_1 FOREIGN KEY (idClient) REFERENCES client (id) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- lignedecommande : detail de la commande
-- prixUnitaire conserve le prix au moment de la vente (historique)
-- ---------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS lignedecommande (
    idCommande   INT(11)      NOT NULL,
    idProduit    INT(11)      NOT NULL,
    quantite     INT(11)       NOT NULL DEFAULT 1,
    prixUnitaire DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    PRIMARY KEY (idCommande, idProduit),
    KEY lignedecommande_ibfk_2 (idProduit),
    CONSTRAINT lignedecommande_ibfk_1 FOREIGN KEY (idCommande) REFERENCES commande (id) ON DELETE RESTRICT,
    CONSTRAINT lignedecommande_ibfk_2 FOREIGN KEY (idProduit)  REFERENCES produits (id)  ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

SET FOREIGN_KEY_CHECKS = 1;
