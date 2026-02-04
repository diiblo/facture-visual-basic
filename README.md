# Application de Gestion de Factures

## Description
Ce projet est une application de bureau développée en **Visual Basic .NET** destinée à la gestion des factures pour un commerce de détail. Elle permet aux administrateurs de saisir des commandes, de calculer les montants totaux et d'imprimer des factures pour les clients.

L'application est conçue pour être simple et efficace, avec une interface utilisateur moderne facilitant la navigation entre les différents modules (Saisie, Impression, Administration).

## Fonctionnalités Principales

*   **Authentification Sécurisée** : Système de connexion pour les administrateurs afin de protéger l'accès aux données sensibles.
*   **Saisie des Commandes** :
    *   Enregistrement des informations client (Nom, Téléphone).
    *   Ajout d'articles au panier (ex: Rallonges, Calculatrices, Clés USB).
    *   Calcul automatique des montants par ligne et du total global.
    *   Enregistrement des factures dans la base de données.
*   **Gestion des Factures** :
    *   Recherche et consultation des factures existantes par nom de client.
    *   Affichage détaillé des produits achetés pour une facture donnée.
*   **Impression** :
    *   Génération d'un aperçu avant impression.
    *   Impression des factures directement depuis l'application.
*   **Interface Utilisateur** : Navigation fluide avec des onglets pour l'accueil, la saisie, l'impression et les informations de contact.

## Technologies Utilisées

*   **Langage** : Visual Basic .NET (VB.NET)
*   **Framework** : Windows Forms
*   **Base de Données** : MySQL
*   **Bibliothèques Graphiques** : Bunifu UI, Guna UI (pour une interface moderne)

## Prérequis et Installation

Pour faire fonctionner ce projet sur votre machine, vous aurez besoin de :

1.  **Visual Studio** (avec le workload .NET Desktop Development).
2.  **Serveur MySQL** (par exemple via WAMP ou XAMPP).
3.  **Connecteur MySQL** pour .NET (`MySql.Data.dll`).

### Configuration de la Base de Données
L'application se connecte par défaut à une base de données MySQL avec les paramètres suivants :
*   **Serveur** : `localhost`
*   **Port** : `3308`
*   **Base de données** : `gestion_facture`

Assurez-vous de créer la base de données et les tables (`facture`, `produit`) correspondant au schéma attendu par l'application avant de lancer le programme.

## Auteur

Ce projet a été réalisé par **King Rahman** dans le cadre d'un projet académique.
