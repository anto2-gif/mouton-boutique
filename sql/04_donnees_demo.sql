-- =====================================================================
--  Mouton Boutique - Jeu de donnees de demonstration
--  Fichier : 04_donnees_demo.sql
--
--  Idempotent : peut etre rejoue sans creer de doublons.
--  Adapte a une menuiserie (fenetres, portes, baies, volets, accessoires).
-- =====================================================================

USE mouton_boutique;
SET NAMES utf8mb4;

-- ---------------------------------------------------------------------
--  Categories
-- ---------------------------------------------------------------------
INSERT INTO categorie (id, libelle) VALUES
    (1, 'Fenêtres'),
    (2, 'Portes'),
    (3, 'Baies vitrées'),
    (4, 'Volets'),
    (5, 'Accessoires')
ON DUPLICATE KEY UPDATE libelle = VALUES(libelle);

-- ---------------------------------------------------------------------
--  Fournisseurs
-- ---------------------------------------------------------------------
INSERT INTO fournisseur (id, nom, rue, codePostal, ville, tel, email) VALUES
    (1, 'Menuiserie Duval',   '12 rue des Artisans', '49000', 'Angers',    '0241123456', 'contact@duval-menuiserie.fr'),
    (2, 'AluPro France',      '8 zone de la Gare',   '44000', 'Nantes',    '0240556677', 'commercial@alupro.fr'),
    (3, 'Bois & Tradition',   '31 avenue du Chene',  '37000', 'Tours',     '0247334455', 'ventes@bois-tradition.fr')
ON DUPLICATE KEY UPDATE nom = VALUES(nom), ville = VALUES(ville);

-- ---------------------------------------------------------------------
--  Produits (stock initial volontairement varie pour la demo du trigger)
-- ---------------------------------------------------------------------
INSERT INTO produit (id, nom, description, prix, stock, image, idCategorie, idFournisseur) VALUES
    (1,  'Fenêtre PVC 2 vantaux',        'Fenêtre PVC blanc, double vitrage 4/16/4',      289.90, 25, 'fenetre-pvc-2v.jpg',    1, 1),
    (2,  'Fenêtre aluminium 1 vantail',  'Aluminium thermolaqué, vitrage argon',          349.00, 12, 'fenetre-alu-1v.jpg',    1, 2),
    (3,  'Fenêtre bois chêne',           'Chêne massif, finition naturelle',              455.50,  6, 'fenetre-bois.jpg',      1, 3),
    (4,  'Porte d''entrée alu',          'Porte alu avec serrure 5 points',               890.00,  8, 'porte-entree-alu.jpg',  2, 2),
    (5,  'Porte intérieure bois',        'Porte isoplane, 83 cm, chêne clair',            129.00, 30, 'porte-interieure.jpg',  2, 3),
    (6,  'Porte de garage sectionnelle', 'Motorisation incluse, 4 m x 2,5 m',            1290.00,  4, 'porte-garage.jpg',      2, 1),
    (7,  'Baie vitrée 3 rails',          'Baie coulissante 3 rails, 3 m',                1650.00,  3, 'baie-3-rails.jpg',      3, 2),
    (8,  'Baie vitrée 2 vantaux',        'Baie coulissante 2 vantaux, 2,4 m',             980.00,  5, 'baie-2-vantaux.jpg',    3, 1),
    (9,  'Volet roulant électrique',     'Volet roulant avec télécommande',               420.00, 15, 'volet-roulant.jpg',     4, 1),
    (10, 'Volet battant bois',           'Paire de volets battants, chêne',               260.00, 10, 'volet-battant.jpg',     4, 3),
    (11, 'Poignée aluminium',            'Poignée de fenêtre alu, coloris argent',         19.90, 80, 'poignee-alu.jpg',       5, 2),
    (12, 'Moustiquaire fixe',            'Cadre alu avec toile fibre de verre',            59.00, 40, 'moustiquaire.jpg',      5, 2)
ON DUPLICATE KEY UPDATE
    nom         = VALUES(nom),
    description = VALUES(description),
    prix        = VALUES(prix),
    stock       = VALUES(stock),
    idCategorie = VALUES(idCategorie),
    idFournisseur = VALUES(idFournisseur);

-- ---------------------------------------------------------------------
--  Clients
--  Le code postal 01000 verifie que le passage en VARCHAR(5)
--  conserve bien le zero initial.
-- ---------------------------------------------------------------------
INSERT INTO client (id, nom, prenom, rue, codePostal, ville, tel, email) VALUES
    (1,  'Martin',   'Sophie',  '14 rue des Lilas',        '49000', 'Angers',      '0612345678', 'sophie.martin@example.fr'),
    (2,  'Bernard',  'Lucas',   '3 impasse du Moulin',     '44000', 'Nantes',      '0623456789', 'lucas.bernard@example.fr'),
    (3,  'Dubois',   'Camille', '27 avenue de la Gare',    '37000', 'Tours',       '0634567890', 'camille.dubois@example.fr'),
    (4,  'Petit',    'Hugo',    '5 place du Marché',       '01000', 'Bourg-en-Bresse', '0645678901', 'hugo.petit@example.fr'),
    (5,  'Durand',   'Léa',     '88 route de Paris',       '72000', 'Le Mans',     '0656789012', 'lea.durand@example.fr'),
    (6,  'Leroy',    'Nathan',  '9 rue des Écoles',        '35000', 'Rennes',      '0667890123', 'nathan.leroy@example.fr'),
    (7,  'Moreau',   'Chloé',   '41 boulevard Foch',       '49000', 'Angers',      '0678901234', 'chloe.moreau@example.fr'),
    (8,  'Simon',    'Louis',   '2 allée des Chênes',      '86000', 'Poitiers',    '0689012345', 'louis.simon@example.fr'),
    (9,  'Laurent',  'Manon',   '17 rue Victor Hugo',      '17000', 'La Rochelle', '0690123456', 'manon.laurent@example.fr'),
    (10, 'Garnier',  'Thomas',  '60 avenue de Bretagne',   '44100', 'Nantes',      '0611223344', 'thomas.garnier@example.fr')
ON DUPLICATE KEY UPDATE
    nom    = VALUES(nom),
    prenom = VALUES(prenom),
    ville  = VALUES(ville),
    email  = VALUES(email);

-- ---------------------------------------------------------------------
--  Commandes de demonstration
--  La commande 1 rattachee au client 1 garantit la protection contre la
--  suppression (cle etrangere ON DELETE RESTRICT) et alimente les tests PDF.
-- ---------------------------------------------------------------------
INSERT INTO commande (id, `date`, idClient, total, statut) VALUES
    (1, '2026-10-15 10:30:00', 1, 659.40, 'validee'),
    (2, '2026-10-20 14:15:00', 2, 890.00, 'validee'),
    (3, '2026-11-02 09:45:00', 3, 840.00, 'validee')
ON DUPLICATE KEY UPDATE
    `date`   = VALUES(`date`),
    idClient = VALUES(idClient),
    total    = VALUES(total),
    statut   = VALUES(statut);

-- ---------------------------------------------------------------------
--  Lignes de commande
--  Alimentent le detail des commandes et le calcul de la TVA / total
-- ---------------------------------------------------------------------
INSERT IGNORE INTO lignedecommande (idCommande, idProduit, quantite, prixUnitaire) VALUES
    (1, 1,  2, 289.90),
    (1, 11, 4, 19.90),
    (2, 4,  1, 890.00),
    (3, 9,  2, 420.00);

-- Recalcul du total par la fonction stockee pour chaque commande
UPDATE commande SET total = fn_total_commande(id) WHERE id IN (1, 2, 3);

