-- Comptes MySQL de l'application Mouton Boutique.
--
--   mouton_admin   : tous les droits sur la base (profil Administrateur)
--   mouton_vendeur : lecture des tables métier et exécution des seules
--                    procédures autorisées (profil Vendeur, sans accès à users)
--
-- Les identifiants correspondent aux chaînes de connexion de App.config.
-- À exécuter en root, après mouton_boutique.sql :
--   mysql -u root < sql/comptes_mysql.sql

CREATE USER IF NOT EXISTS 'mouton_admin'@'localhost' IDENTIFIED BY 'AdminBoutique2026!';
ALTER USER 'mouton_admin'@'localhost' IDENTIFIED BY 'AdminBoutique2026!';
GRANT ALL PRIVILEGES ON `mouton_boutique`.* TO 'mouton_admin'@'localhost';

CREATE USER IF NOT EXISTS 'mouton_vendeur'@'localhost' IDENTIFIED BY 'VendeurBoutique2026!';
ALTER USER 'mouton_vendeur'@'localhost' IDENTIFIED BY 'VendeurBoutique2026!';

GRANT SELECT ON `mouton_boutique`.`categorie` TO 'mouton_vendeur'@'localhost';
GRANT SELECT ON `mouton_boutique`.`client` TO 'mouton_vendeur'@'localhost';
GRANT SELECT ON `mouton_boutique`.`commande` TO 'mouton_vendeur'@'localhost';
GRANT SELECT ON `mouton_boutique`.`fournisseur` TO 'mouton_vendeur'@'localhost';
GRANT SELECT ON `mouton_boutique`.`lignedecommande` TO 'mouton_vendeur'@'localhost';
GRANT SELECT ON `mouton_boutique`.`produits` TO 'mouton_vendeur'@'localhost';

GRANT EXECUTE ON PROCEDURE `mouton_boutique`.`sp_ajouter_ligne_commande` TO 'mouton_vendeur'@'localhost';
GRANT EXECUTE ON PROCEDURE `mouton_boutique`.`sp_creer_commande` TO 'mouton_vendeur'@'localhost';
GRANT EXECUTE ON PROCEDURE `mouton_boutique`.`sp_produits_a_reapprovisionner` TO 'mouton_vendeur'@'localhost';
GRANT EXECUTE ON PROCEDURE `mouton_boutique`.`sp_rechercher_clients` TO 'mouton_vendeur'@'localhost';
GRANT EXECUTE ON PROCEDURE `mouton_boutique`.`sp_rechercher_produits` TO 'mouton_vendeur'@'localhost';
GRANT EXECUTE ON PROCEDURE `mouton_boutique`.`sp_stats_boutique` TO 'mouton_vendeur'@'localhost';

GRANT EXECUTE ON FUNCTION `mouton_boutique`.`fn_prix_numerique` TO 'mouton_vendeur'@'localhost';
GRANT EXECUTE ON FUNCTION `mouton_boutique`.`fn_total_commande` TO 'mouton_vendeur'@'localhost';

FLUSH PRIVILEGES;
