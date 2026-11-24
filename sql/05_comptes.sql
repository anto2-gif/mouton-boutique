-- =====================================================================
--  Mouton Boutique - Comptes et droits (multi-connexions)
--  Fichier : 05_comptes.sql
--
--  Deux niveaux de securite, volontairement independants :
--    1. comptes MySQL aux droits differents :
--         mouton_admin   -> tous les droits (Administrateur)
--         mouton_vendeur -> lecture + execution des procedures (Vendeur)
--    2. comptes applicatifs (table users) avec mot de passe PBKDF2
--       et role admin / user.
--
--  L'application ouvre la connexion avec le compte MySQL correspondant
--  au role de l'utilisateur connecte : un Vendeur ne peut donc PAS
--  modifier le catalogue, meme en contournant l'interface.
-- =====================================================================

-- ---------------------------------------------------------------------
--  1. Comptes MySQL
-- ---------------------------------------------------------------------
CREATE USER IF NOT EXISTS 'mouton_admin'@'localhost'   IDENTIFIED BY 'AdminBoutique2026!';
CREATE USER IF NOT EXISTS 'mouton_vendeur'@'localhost' IDENTIFIED BY 'VendeurBoutique2026!';

GRANT ALL PRIVILEGES ON mouton_boutique.* TO 'mouton_admin'@'localhost';

-- Le vendeur consulte tout, mais ne peut ecrire que par les procedures
-- (les triggers s'executent avec les droits de leur DEFINER).
GRANT SELECT, EXECUTE ON mouton_boutique.* TO 'mouton_vendeur'@'localhost';

FLUSH PRIVILEGES;

-- ---------------------------------------------------------------------
--  2. Comptes applicatifs
--     Format du mot de passe : PBKDF2$<iterations>$<sel hex>$<empreinte hex>
--     Mots de passe de demonstration (a changer en production) :
--        grandChef  / Admin@2026     (role admin)
--        petitChef  / Vendeur@2026   (role user)
--        commercial / Vente@2026     (role user)
-- ---------------------------------------------------------------------
USE mouton_boutique;

INSERT INTO users (identifiant, password, nom, role) VALUES
    ('grandChef',  'PBKDF2$100000$48ddd6673cbfc776d15423f263f4c4f6$8be5be669ea618c9e24834055588b6cd9de3fc70e0a8871007cd9e0834ac0b63', 'Grand Chef', 'admin'),
    ('admin',      'PBKDF2$100000$48ddd6673cbfc776d15423f263f4c4f6$8be5be669ea618c9e24834055588b6cd9de3fc70e0a8871007cd9e0834ac0b63', 'Administrateur', 'admin'),
    ('petitChef',  'PBKDF2$100000$464b6ff76892bb0c898e4550473f8d79$7297cdfc217ca43d11e8dce35d20645f65a57208b933311f7743728e68bff365', 'Petit Chef', 'user'),
    ('commercial', 'PBKDF2$100000$780c7c6d56cda41afa92e3e9d7f5343b$a033386d0e6d9a0a437fe2bab93af203aaa034b05ff46ef66c263642e99bf771', 'Service commercial', 'user')
ON DUPLICATE KEY UPDATE
    password = VALUES(password),
    nom      = VALUES(nom),
    role     = VALUES(role);
