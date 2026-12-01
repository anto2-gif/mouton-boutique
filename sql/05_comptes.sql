-- =====================================================================
--  Mouton Boutique - Comptes MySQL et securisation des acces
--  Fichier : 05_comptes.sql
--
--  Securite stricte (principe du moindre privilege) :
--    1. Comptes MySQL aux droits differents :
--         mouton_admin   -> tous les droits sur la base mouton_boutique
--         mouton_vendeur -> lecture des tables metier uniquement (AUCUN
--                           acces a `users`) + execution des seules
--                           procedures/fonctions autorisees au vendeur.
--    2. Aucun compte de demonstration pre-enregistre :
--       Le premier compte administrateur est cree de maniere securisee
--       au premier lancement de l'application (hachage PBKDF2-HMAC-SHA256,
--       100 000 iterations, sel aleatoire de 16 octets).
-- =====================================================================

USE mouton_boutique;

-- ---------------------------------------------------------------------
--  1. Reinitialisation propre des comptes MySQL
-- ---------------------------------------------------------------------
DROP USER IF EXISTS 'mouton_admin'@'localhost';
DROP USER IF EXISTS 'mouton_vendeur'@'localhost';

CREATE USER 'mouton_admin'@'localhost'   IDENTIFIED BY 'AdminBoutique2026!';
CREATE USER 'mouton_vendeur'@'localhost' IDENTIFIED BY 'VendeurBoutique2026!';

GRANT ALL PRIVILEGES ON mouton_boutique.* TO 'mouton_admin'@'localhost';

-- Le vendeur ne peut jamais lire `users` ni modifier le catalogue ou les clients.
GRANT SELECT ON mouton_boutique.categorie       TO 'mouton_vendeur'@'localhost';
GRANT SELECT ON mouton_boutique.fournisseur     TO 'mouton_vendeur'@'localhost';
GRANT SELECT ON mouton_boutique.client          TO 'mouton_vendeur'@'localhost';
GRANT SELECT ON mouton_boutique.produits        TO 'mouton_vendeur'@'localhost';
GRANT SELECT ON mouton_boutique.commande        TO 'mouton_vendeur'@'localhost';
GRANT SELECT ON mouton_boutique.lignedecommande TO 'mouton_vendeur'@'localhost';

GRANT EXECUTE ON PROCEDURE mouton_boutique.sp_rechercher_clients     TO 'mouton_vendeur'@'localhost';
GRANT EXECUTE ON PROCEDURE mouton_boutique.sp_rechercher_produits    TO 'mouton_vendeur'@'localhost';
GRANT EXECUTE ON PROCEDURE mouton_boutique.sp_stats_boutique         TO 'mouton_vendeur'@'localhost';
GRANT EXECUTE ON PROCEDURE mouton_boutique.sp_creer_commande         TO 'mouton_vendeur'@'localhost';
GRANT EXECUTE ON PROCEDURE mouton_boutique.sp_ajouter_ligne_commande TO 'mouton_vendeur'@'localhost';
GRANT EXECUTE ON FUNCTION  mouton_boutique.fn_total_commande         TO 'mouton_vendeur'@'localhost';
GRANT EXECUTE ON FUNCTION  mouton_boutique.fn_prix_numerique         TO 'mouton_vendeur'@'localhost';

FLUSH PRIVILEGES;

-- ---------------------------------------------------------------------
--  2. Suppression de tout compte de demonstration dans `users`
--     (les comptes reels sont crees via l'assistant d'initialisation
--      ou par un administrateur dans l'application).
-- ---------------------------------------------------------------------
DELETE FROM users
WHERE identifiant IN ('grandChef', 'petitChef', 'commercial', 'admin');
