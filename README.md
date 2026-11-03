# Mouton Boutique — application Windows de gestion de boutique

Application de bureau **C# / WinForms (.NET Framework 4.7.2)** reliée à une base **MySQL**,
réalisée dans le cadre de l'atelier de professionnalisation SIO2 (partie DEV Windows).

Elle gère les **clients**, le **catalogue produits**, la **prise de commande** avec panier,
le **tableau de bord** et la **facturation PDF**, avec deux profils utilisateurs aux droits différents.

---

## 1. Fonctionnalités

| Domaine | Détail |
|---|---|
| Authentification | Connexion sur la table `users`, mot de passe haché **PBKDF2-HMAC-SHA256** (100 000 itérations, sel aléatoire), limitation à 5 tentatives, déconnexion et retour à l'écran de connexion |
| Rôles | **Administrateur** : tout. **Vendeur** : consultation et prise de commande. Les droits sont appliqués dans l'interface *et* par deux comptes MySQL distincts |
| Tableau de bord | 4 indicateurs (clients, produits, commandes, chiffre d'affaires) calculés par la procédure stockée `sp_stats_boutique`, cartes cliquables |
| Clients | Recherche multi-critères en direct (mot clé + ville), ajout, modification, suppression, validation e-mail / téléphone / code postal, contrôle d'unicité de l'e-mail |
| Produits | Recherche (mot clé + catégorie), CRUD complet, prix, stock, catégorie, fournisseur, aperçu de l'image, alerte visuelle sur stock nul |
| Commandes | Panier métier (`Panier`), quantités modifiables, suppression de ligne, vidage, contrôle du stock, enregistrement transactionnel par procédures stockées, historique, réimpression |
| Facturation | Récapitulatif mis en page (en-tête, client, lignes, TVA, total), aperçu avant impression et **génération d'un vrai fichier PDF** dans `Documents\MoutonBoutique\Factures` |

---

## 2. Architecture

```
MoutonBoutique.sln
├── GestionBD/                  Bibliothèque d'accès aux données (aucune référence à l'interface)
│   ├── MysqlConfig.cs          Chaînes de connexion, comptes MySQL admin / vendeur
│   ├── GestionBoutique.cs      Connexion + factorisation : SELECT, scalaire, action, procédures
│   ├── GestionUtilisateurs.cs  Authentification PBKDF2, modèle Utilisateur
│   ├── GestionClients.cs       CRUD client (requêtes paramétrées + procédures)
│   ├── GestionProduits.cs      CRUD produit, catégories, fournisseurs, stock
│   ├── GestionCommandes.cs     Commandes (transaction), fonction et statistiques
│   └── Properties/
├── MoutonBoutique/             Application WinForms (présentation)
│   ├── Program.cs              Démarrage, boucle de reconnexion, modes de contrôle
│   ├── FrmLogin.cs             Écran de connexion
│   ├── FrmDemarrage.cs         Fenêtre principale : tableau de bord, clients, produits, commandes
│   ├── FrmAjoutModifClient.cs  Fiche client (ajout et modification)
│   ├── FrmAjoutModifProduit.cs Fiche produit (ajout et modification)
│   ├── FrmCommandes.cs         Prise de commande et panier
│   ├── Panier.cs               Classe métier du panier (quantités, stock, total)
│   ├── FacturePdf.cs           Récapitulatif imprimable + génération PDF
│   ├── GestionInterface.cs     Utilitaires d'interface (listes déroulantes, sélection)
│   ├── AutoTest.cs             Contrôles automatiques (--selftest)
│   └── SmokeUi.cs              Vérification de construction des formulaires (--smokeui)
└── sql/                        Scripts SQL versionnés
    ├── 01_schema.sql           Création complète de la base
    ├── 02_maj_base_existante.sql  Migration de la base d'origine
    ├── 03_procedures.sql       Procédures, fonction et triggers
    ├── 04_donnees_demo.sql     Jeu de données de démonstration
    └── 05_comptes.sql          Comptes MySQL et comptes applicatifs
```

Séparation stricte : l'interface ne contient **aucun SQL** et ne référence que les classes
`Gestion*` de la bibliothèque ; toute la technique base de données est centralisée dans `GestionBD`.

---

## 3. Base de données

Tables : `categorie`, `fournisseur`, `client`, `produit`, `commande`, `lignedecommande`, `users`.

```
categorie 1---n produit n---1 fournisseur
client    1---n commande 1---n lignedecommande n---1 produit
```

**Objets programmés** (fichier `sql/03_procedures.sql`) :

| Type | Nom | Rôle |
|---|---|---|
| Procédure de consultation | `sp_rechercher_clients(motCle, ville)` | Recherche multi-critères des clients |
| Procédure de consultation | `sp_rechercher_produits(motCle, idCategorie)` | Catalogue filtré (jointures catégorie/fournisseur) |
| Procédure de consultation | `sp_stats_boutique(OUT × 4)` | Indicateurs du tableau de bord |
| Procédure d'action | `sp_ajouter_client(..., OUT idClient)` | Insertion d'un client, identifiant généré |
| Procédure d'action | `sp_creer_commande(idClient, OUT idCommande)` | Entête de commande |
| Procédure d'action | `sp_ajouter_ligne_commande(idCommande, idProduit, qte)` | Ligne au prix catalogue courant |
| Fonction | `fn_total_commande(idCommande)` | Somme des lignes (`quantite × prixUnitaire`) |
| Trigger | `trg_lignedecommande_before_insert` | Refuse la ligne si le stock est insuffisant |
| Trigger | `trg_lignedecommande_after_insert` | Décrémente le stock et recalcule le total |
| Trigger | `trg_lignedecommande_after_delete` | Restitue le stock et recalcule le total |

---

## 4. Installation

### Prérequis
- Windows 10/11, **WAMP** (MySQL 5.7 ou 8) démarré
- **.NET Framework 4.7.2** (fourni avec Windows 10/11)
- Visual Studio 2019/2022 ou le SDK `dotnet` pour compiler

### 1. Base de données
Dans phpMyAdmin (ou en ligne de commande), exécuter **dans cet ordre** :

```sql
source sql/01_schema.sql;             -- base neuve
source sql/02_maj_base_existante.sql; -- uniquement si la base existe deja
source sql/03_procedures.sql;
source sql/04_donnees_demo.sql;
source sql/05_comptes.sql;            -- necessite les droits root
```

En ligne de commande :

```bash
mysql -u root --default-character-set=utf8mb4 < sql/01_schema.sql
mysql -u root --default-character-set=utf8mb4 < sql/03_procedures.sql
mysql -u root --default-character-set=utf8mb4 < sql/04_donnees_demo.sql
mysql -u root --default-character-set=utf8mb4 < sql/05_comptes.sql
```

### 2. Compilation et lancement

```bash
dotnet build MoutonBoutique.sln -c Release
MoutonBoutique/bin/Release/MoutonBoutique.exe
```

---

## 5. Comptes

| Identifiant | Mot de passe | Rôle | Compte MySQL | Droits |
|---|---|---|---|---|
| `grandChef` | `Admin@2026` | Administrateur | `mouton_admin` | tous |
| `petitChef` | `Vendeur@2026` | Vendeur | `mouton_vendeur` | `SELECT` + `EXECUTE` |
| `commercial` | `Vente@2026` | Vendeur | `mouton_vendeur` | `SELECT` + `EXECUTE` |

Les chaînes de connexion se trouvent dans `MoutonBoutique/App.config` (section `connectionStrings`).
Les mots de passe de démonstration sont à changer avant toute mise en production.

---

## 6. Contrôles automatiques

Deux modes sans interface permettent de vérifier l'application avant une démonstration :

```bash
MoutonBoutique.exe --selftest   # base, authentification, procedures, fonction, triggers, droits
MoutonBoutique.exe --smokeui    # construction de tous les formulaires + generation du PDF
```

Les rapports sont écrits dans `selftest.log` et `smokeui.log`, à côté de l'exécutable.

---

## 7. Correspondance avec la grille d'évaluation

### I. Ergonomie / navigation

| Critère | Réalisation | Capture à produire |
|---|---|---|
| /2 Navigation, menus, design | Barre latérale, tableau de bord, cartes d'indicateurs, palette cohérente | Écran d'accueil après connexion |
| /1 Formulaire ajout / modification / suppression | `FrmAjoutModifClient.cs`, `FrmAjoutModifProduit.cs`, boutons Ajouter / Modifier / Supprimer + confirmation | Liste clients avec les 3 boutons, formulaire produit |
| /1 Contrôles de saisie | Regex e-mail, téléphone, code postal, prix, stock + `ErrorProvider` + unicité de l'e-mail | Formulaire client avec erreurs affichées |
| /1 Recherche avancée de tuples | Barre de recherche en direct + filtre ville / catégorie, via `sp_rechercher_clients` et `sp_rechercher_produits` | Recherche « mart » + filtre ville |
| /2 Gestion de commandes | `FrmCommandes.cs` + `Panier.cs` : sélection client, quantités, suppression de ligne, stock, total, enregistrement | Panier rempli + confirmation de commande |
| /2 Génération PDF | `FacturePdf.cs` : document mis en page, TVA, total, pagination | PDF ouvert + aperçu |

### II. Observation du code

| Critère | Réalisation | Capture à produire |
|---|---|---|
| /1 GitHub | Dépôt Git initialisé à la racine (`.gitignore`, historique de commits) | Fenêtre GitHub Desktop |
| /1 Bonnes pratiques solution | Deux projets, dossiers `sql/`, nommage homogène, XML-doc, commentaires | Explorateur de solutions |
| /1 Base de données | 7 tables, clés primaires/étrangères, index, contraintes | phpMyAdmin → Conception (schéma relationnel) |
| /1 Factorisation | `GestionBoutique.cs` : `getTuplesRequeteSelect`, `getResultatRequeteScalaire`, `executerRequeteAction`, `getTuplesProcedure`, `executerProcedure`, `getValeurFonction` | Fichier `GestionBoutique.cs` |
| /1 Contrôles de saisie (regex) | `FrmAjoutModifClient.cs` (`TxtEmail_Validating`, `TxtTel_Validating`, `TxtCodePostal_Validating`) | Code + écran de validation |
| /1 Procédure stockée de consultation | `sp_rechercher_clients` / `sp_rechercher_produits` + `GestionClients.getTuplesByRecherche` | Code SQL + code C# côte à côte |
| /1 Procédure stockée d'action | `sp_creer_commande`, `sp_ajouter_ligne_commande` + `GestionCommandes.creerCommande` | Code SQL + code C# |
| /1 Fonction stockée | `fn_total_commande` + `GestionCommandes.getTotalCommande` | Code SQL + code C# |
| /1 Appel automatique de trigger | `trg_lignedecommande_after_insert` déclenché par `sp_ajouter_ligne_commande` | Code du trigger + stock avant/après |
| /2 Multi-connexions et droits | `sql/05_comptes.sql`, `MysqlConfig.cs`, `App.config`, `FrmLogin.cs`, contrôles de rôle dans `FrmDemarrage.cs` | phpMyAdmin → Utilisateurs + test vendeur refusé |

---

## 8. Choix techniques à présenter

- **Requêtes paramétrées** partout (`MySqlParameter`) : aucune concaténation de valeur utilisateur.
- **Chaînes de connexion** construites par `MySqlConnectionStringBuilder`, externalisées dans `App.config`.
- **Transaction** autour de la création de commande : entête + lignes, avec `Commit` / `Rollback`.
- **Intégrité assurée par le SGBD** : clés étrangères (`RESTRICT`), refus de suppression d'un client commandé, refus de vente au-delà du stock.
- **Droits réels** : le vendeur se connecte avec un compte MySQL qui n'a ni `INSERT`, ni `UPDATE`, ni `DELETE`.
- **Séparation des couches** et classe métier `Panier` indépendante de l'interface.
- **Pagination** du récapitulatif (`e.HasMorePages`) et libération des ressources GDI (`Dispose` des polices).
- **Vérifications automatisées** (`--selftest`, `--smokeui`) pour valider la chaîne complète avant démonstration.

---

## 9. Pistes d'évolution

- Tests unitaires du panier et des services (xUnit).
- Pagination des grilles pour de gros volumes.
- Export CSV / impression d'une liste de clients.
- Journalisation applicative dans un fichier.
- Migration du serveur vers MySQL 8.4 (la version 5.7 n'est plus maintenue).
