# Projet Gestion de Stock C#

## Sommaire

- [Description](#description)
- [Objectifs du projet](#objectifs-du-projet)
- [Technologies utilisées](#technologies-utilisées)
- [Architecture du projet](#architecture-du-projet)
- [Installation](#installation)
- [Utilisation](#utilisation)
- [Base de données](#base-de-données)
- [Fonctionnalités](#fonctionnalités)
- [Tests à réaliser](#tests-à-réaliser)
- [Conventions de nommage](#conventions-de-nommage)

## Description

L'application de gestion de stock permet de gérer les transporteurs, les entrepôts et le catalogue des produits afin de suivre les disponibilités, les stocks et les commandes.

## Objectifs du projet

Dans le but de pratiquer le langage C#, ce projet vise à réaliser une application de gestion de stock et de commandes permettant de mettre en œuvre les différents principes étudiés en cours, notamment LINQ, l'asynchronisme et l'architecture logicielle.

## Technologies utilisées

- C#
- .NET
- LINQ

## Architecture du projet

L'architecture du projet est organisée par responsabilité afin de séparer les différentes couches de l'application.

### Structure des dossiers

```text
/Projet
├── Data/
├── Controllers/
├── Interfaces/
├── Logs/
```

### Description des dossiers

| Dossier | Description |
|----------|----------|
| Data | Contient les données simulées et les repositories. |
| Controllers | Contient la logique de contrôle et les traitements métier. |
| Interfaces | Contient les interfaces utilisées par les différentes couches. |
| Logs | Contient les journaux d'exécution de l'application. |

## Installation

1. Cloner le dépôt Git.
2. Ouvrir le projet dans Visual Studio.
3. Restaurer les dépendances.
4. Compiler puis exécuter l'application.

## Utilisation

L'application permet de manipuler des données fictives stockées en mémoire afin de tester les fonctionnalités sans utiliser de base de données réelle.

## Base de données

### Schéma SQL

```sql
CREATE TABLE Categorie(
   IdCategorie INT,
   Nom VARCHAR(255),
   PRIMARY KEY(IdCategorie)
);

CREATE TABLE Produit(
   IdProduit INT,
   Prix DECIMAL(15,2),
   Rentabilite DECIMAL(15,2),
   Nom VARCHAR(255),
   IdCategorie INT NOT NULL,
   PRIMARY KEY(IdProduit),
   FOREIGN KEY(IdCategorie) REFERENCES Categorie(IdCategorie)
);

CREATE TABLE Entrepot(
   IdEntrepot INT,
   Ville VARCHAR(255),
   Nom VARCHAR(255),
   PRIMARY KEY(IdEntrepot)
);

CREATE TABLE Transporteur(
   IdTransporteur INT,
   DelaiMoyen VARCHAR(255),
   Nom VARCHAR(255),
   PRIMARY KEY(IdTransporteur)
);

CREATE TABLE Commande(
   IdCommande INT,
   DateCommande DATE,
   MontantTotal DECIMAL(15,2),
   Statut VARCHAR(255),
   DateRetour DATE,
   IdEntrepot INT NOT NULL,
   PRIMARY KEY(IdCommande),
   FOREIGN KEY(IdEntrepot) REFERENCES Entrepot(IdEntrepot)
);

CREATE TABLE CommandeTransporteur(
   IdCommande INT,
   IdTransporteur INT,
   PRIMARY KEY(IdCommande, IdTransporteur),
   FOREIGN KEY(IdCommande) REFERENCES Commande(IdCommande),
   FOREIGN KEY(IdTransporteur) REFERENCES Transporteur(IdTransporteur)
);

CREATE TABLE Contient(
   IdProduit INT,
   IdEntrepot INT,
   Quantite INT,
   PRIMARY KEY(IdProduit, IdEntrepot),
   FOREIGN KEY(IdProduit) REFERENCES Produit(IdProduit),
   FOREIGN KEY(IdEntrepot) REFERENCES Entrepot(IdEntrepot)
);

CREATE TABLE ProduitCommande(
   IdProduit INT,
   IdCommande INT,
   Quantite INT,
   PRIMARY KEY(IdProduit, IdCommande),
   FOREIGN KEY(IdProduit) REFERENCES Produit(IdProduit),
   FOREIGN KEY(IdCommande) REFERENCES Commande(IdCommande)
);
```

### Schéma relationnel

![Schéma relationnel](image.png)

### Tables

- Categorie
- Produit
- Entrepot
- Transporteur
- Commande
- CommandeTransporteur
- Contient
- ProduitCommande

### Relations

| Table | Relation |
|---------|---------|
| Categorie → Produit | 1 à N |
| Entrepot → Commande | 1 à N |
| Produit → Entrepot | N à N via Contient |
| Produit → Commande | N à N via ProduitCommande |
| Commande → Transporteur | N à N via CommandeTransporteur |

## Fonctionnalités

### Fonctionnalités actuellement implémentées

- Gestion des catégories.
- Gestion des produits.
- Utilisation de données fictives en mémoire.
- Consultation du catalogue.
- Architecture basée sur des repositories.

### Fonctionnalités prévues

- Gestion des commandes.
- Gestion des entrepôts.
- Gestion des stocks.
- Gestion des transporteurs.
- Journalisation des opérations.
- Traitements asynchrones.

## Tests à réaliser

- Vérifier la récupération des produits.
- Vérifier la récupération des catégories.
- Vérifier les filtrages LINQ.
- Vérifier la cohérence des identifiants.
- Tester les méthodes asynchrones.
- Tester les exceptions métier.

## Conventions de nommage

### Règles générales

- Utiliser des noms explicites.
- Éviter les abréviations sauf si elles sont reconnues.
- Respecter les conventions C#.

| Élément | Convention |
|----------|----------|
| Classes | PascalCase |
| Méthodes | PascalCase |
| Propriétés | PascalCase |
| Variables locales | camelCase |
| Paramètres de méthodes | camelCase |
| Constantes | UPPER_CASE |
| Enumérations | 