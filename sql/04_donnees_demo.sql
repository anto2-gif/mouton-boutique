-- =====================================================================
--  Mouton Boutique - Jeu de donnees de demonstration
--  Fichier : 04_donnees_demo.sql
--
--  Idempotent : peut etre rejoue sans creer de doublons.
--  Adapte a la menuiserie (fenetres, portes, baies, volets, accessoires)
--  sur la table unifiee `produits`.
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
--  Produits (table `produits` : catalogue unifie web + Windows)
--  Les 6 premiers produits conservent les visuels et fiches techniques
--  de la vitrine web, enrichis avec prix_unitaire, stock et fournisseur.
-- ---------------------------------------------------------------------
INSERT INTO produits (
    id, name, type, material, material_label, type_label, description,
    prix, prix_unitaire, stock, uw, dimensions, couleurs, image,
    active, categorie_id, fournisseur_id
) VALUES
    (1,  'Fenêtre Chêne Naturel',     'fenetre',    'bois', 'Bois',      'Fenêtre',       'Fenêtre à 2 vantaux en chêne massif, double vitrage 4/16/4, profil 68mm. Quincaillerie dorée incluse.', 'à partir de 650 €',   650.00,  18, 'Uw 1.1 W/m²K', 'Sur mesure — largeur jusqu''à 1,4 m',         'Chêne naturel, teinte ou laqué',                   'FenetreChene.png',    1, 1, 3),
    (2,  'Fenêtre PVC Premium',       'fenetre',    'pvc',  'PVC',       'Fenêtre',       'Fenêtre PVC blanc RAL 9016, triple vitrage 4/16/4/16/4, profil 5 chambres 74mm. Isolation thermique exceptionnelle.', 'à partir de 420 €',   420.00,  25, 'Uw 0.8 W/m²K', 'Sur mesure — largeur jusqu''à 2 m',           'Blanc, gris anthracite, bois foil',                'fenetrePVCBlanc.jpg', 1, 1, 1),
    (3,  'Baie Coulissante Alu',      'baie',       'alu',  'Aluminium', 'Baie vitrée',   'Grande baie coulissante en aluminium thermolaqué, double vitrage feuilleté, rail inox bas. Design ultra-fin.', 'à partir de 1 800 €', 1800.00,  5, 'Uw 1.3 W/m²K', 'Jusqu''à 6 m de large',                       'RAL au choix — anthracite, bronze, blanc',         'baieAluNoir.jpg',     1, 3, 2),
    (4,  'Porte Entrée Chêne Massif', 'porte',      'bois', 'Bois',      'Porte d''entrée', 'Porte d''entrée en chêne massif 68mm, serrure multipoints 5 points, vitrage dépoli intégrable.', 'à partir de 1 200 €', 1200.00,  8, 'Uw 1.0 W/m²K', 'Standard 900x2100 mm ou sur mesure',          'Teinte naturelle, vitrification ou laquée',        'porteChene.png',      1, 2, 3),
    (5,  'Porte Entrée PVC Sécurité', 'porte',      'pvc',  'PVC',       'Porte d''entrée', 'Porte d''entrée PVC mousse polyuréthane expansée, serrure 3 points renforcée. Entretien zéro.', 'à partir de 780 €',   780.00,  14, 'Uw 0.9 W/m²K', 'Standard 900x2000 mm ou sur mesure',          'Blanc, anthracite, bois foil noyer ou chêne',      'portePVCGrise.jpg',   1, 2, 1),
    (6,  'Fenêtre Alu Architecte',    'fenetre',    'alu',  'Aluminium', 'Fenêtre',       'Fenêtre alu profil à rupture de pont thermique, simple ou double ouvrant. Finesse de profil 65mm.', 'à partir de 580 €',   580.00,  12, 'Uw 1.2 W/m²K', 'Sur mesure — hauteur jusqu''à 2,4 m',         'RAL standard ou spécial — mate ou satinée',        'fenetreAluBlanc.jpg', 1, 1, 2),
    (7,  'Porte de garage sectionnelle', 'porte',   'alu',  'Aluminium', 'Porte',         'Porte de garage isolée motorisation incluse, 4 m x 2,5 m, panneau 40mm.', 'à partir de 1 290 €', 1290.00,  4, 'Ud 1.4 W/m²K', '4000 x 2500 mm',                               'Blanc, gris anthracite RAL 7016',                  'porte-garage.jpg',    1, 2, 1),
    (8,  'Baie vitrée 2 vantaux',     'baie',       'alu',  'Aluminium', 'Baie vitrée',   'Baie coulissante aluminium 2 vantaux, vitrage retardateur d''effraction.', 'à partir de 980 €',   980.00,   6, 'Uw 1.3 W/m²K', '2400 x 2150 mm',                               'Noir sablé, gris anthracite, blanc',               'baie-2-vantaux.jpg',  1, 3, 2),
    (9,  'Volet roulant électrique',  'volet',      'alu',  'Aluminium', 'Volet',         'Volet roulant lames aluminium isolées avec télécommande radio somfy.', 'à partir de 420 €',   420.00,  15, 'ΔR 0.22 m²K/W', 'Sur mesure jusqu''à 3 m',                     'Blanc, gris aluminium, anthracite',                'volet-roulant.jpg',   1, 4, 1),
    (10, 'Volet battant bois',        'volet',      'bois', 'Bois',      'Volet',         'Paire de volets battants en chêne de France, pentures festonnées noires.', 'à partir de 260 €',   260.00,  10, 'ΔR 0.18 m²K/W', 'Sur mesure',                                  'Chêne brut, lasuré ou peint',                      'volet-battant.jpg',   1, 4, 3),
    (11, 'Poignée aluminium',         'accessoire', 'alu',  'Aluminium', 'Accessoire',    'Poignée de fenêtre aluminium anodisé, carré 7mm, visserie inox fournie.', '19,90 €',             19.90,   80, NULL,           'Standard carré 7 mm',                          'Argent, noir mat, laiton',                         'poignee-alu.jpg',     1, 5, 2),
    (12, 'Moustiquaire fixe',         'accessoire', 'alu',  'Aluminium', 'Accessoire',    'Cadre aluminium extrudé avec toile fibre de verre imputrescible.', '59,00 €',             59.00,   40, NULL,           'Recoupable jusqu''à 1200 x 1500 mm',           'Blanc, gris anthracite',                           'moustiquaire.jpg',    1, 5, 2)
ON DUPLICATE KEY UPDATE
    name           = VALUES(name),
    type           = VALUES(type),
    material       = VALUES(material),
    material_label = VALUES(material_label),
    type_label     = VALUES(type_label),
    description    = VALUES(description),
    prix           = VALUES(prix),
    prix_unitaire  = VALUES(prix_unitaire),
    stock          = VALUES(stock),
    uw             = VALUES(uw),
    dimensions     = VALUES(dimensions),
    couleurs       = VALUES(couleurs),
    active         = VALUES(active),
    categorie_id   = VALUES(categorie_id),
    fournisseur_id = VALUES(fournisseur_id);

-- ---------------------------------------------------------------------
--  Clients
-- ---------------------------------------------------------------------
INSERT INTO client (id, nom, prenom, rue, codePostal, ville, tel, email) VALUES
    (1,  'Martin',   'Sophie',  '14 rue des Lilas',        '49000', 'Angers',          '0612345678', 'sophie.martin@example.fr'),
    (2,  'Bernard',  'Lucas',   '3 impasse du Moulin',     '44000', 'Nantes',          '0623456789', 'lucas.bernard@example.fr'),
    (3,  'Dubois',   'Camille', '27 avenue de la Gare',    '37000', 'Tours',           '0634567890', 'camille.dubois@example.fr'),
    (4,  'Petit',    'Hugo',    '5 place du Marché',       '01000', 'Bourg-en-Bresse', '0645678901', 'hugo.petit@example.fr'),
    (5,  'Durand',   'Léa',     '88 route de Paris',       '72000', 'Le Mans',         '0656789012', 'lea.durand@example.fr'),
    (6,  'Leroy',    'Nathan',  '9 rue des Écoles',        '35000', 'Rennes',          '0667890123', 'nathan.leroy@example.fr'),
    (7,  'Moreau',   'Chloé',   '41 boulevard Foch',       '49000', 'Angers',          '0678901234', 'chloe.moreau@example.fr'),
    (8,  'Simon',    'Louis',   '2 allée des Chênes',      '86000', 'Poitiers',        '0689012345', 'louis.simon@example.fr'),
    (9,  'Laurent',  'Manon',   '17 rue Victor Hugo',      '17000', 'La Rochelle',     '0690123456', 'manon.laurent@example.fr'),
    (10, 'Garnier',  'Thomas',  '60 avenue de Bretagne',   '44100', 'Nantes',          '0611223344', 'thomas.garnier@example.fr')
ON DUPLICATE KEY UPDATE
    nom    = VALUES(nom),
    prenom = VALUES(prenom),
    ville  = VALUES(ville),
    email  = VALUES(email);

-- ---------------------------------------------------------------------
--  Commandes de demonstration
-- ---------------------------------------------------------------------
INSERT INTO commande (id, `date`, idClient, total, statut) VALUES
    (1, '2026-10-15 10:30:00', 1, 1379.60, 'validee'),
    (2, '2026-10-20 14:15:00', 2, 1200.00, 'validee'),
    (3, '2026-11-02 09:45:00', 3,  840.00, 'validee')
ON DUPLICATE KEY UPDATE
    `date`   = VALUES(`date`),
    idClient = VALUES(idClient),
    total    = VALUES(total),
    statut   = VALUES(statut);

-- ---------------------------------------------------------------------
--  Lignes de commande (reinitialisees proprement pour les commandes 1..3)
-- ---------------------------------------------------------------------
INSERT INTO lignedecommande (idCommande, idProduit, quantite, prixUnitaire) VALUES
    (1, 1,  2, 650.00),
    (1, 11, 4,  19.90),
    (2, 4,  1, 1200.00),
    (3, 9,  2, 420.00)
ON DUPLICATE KEY UPDATE
    quantite     = VALUES(quantite),
    prixUnitaire = VALUES(prixUnitaire);

UPDATE commande SET total = fn_total_commande(id) WHERE id IN (1, 2, 3);
