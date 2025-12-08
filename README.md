# Projet Cabinet Infirmier - ReadMe

Description du projet
Ce projet consiste à développer un système de gestion pour un cabinet infirmier, permettant d'organiser les déplacements des infirmiers et de gérer les données des patients.

Équipe
- Équipe de 4 étudiants 

Objectifs réalisés

Modélisation des données
    - Diagramme UML créé avec PlantUML représentant la structure du cabinet
    - Schémas XML (XSD) définis pour valider les données :
         - cabinet.xsd : structure principale du cabinet
         - actes.xsd : nomenclature des actes infirmiers NGAP

Données instanciées
    - cabinet.xml : données complètes du cabinet avec :
    - 3 infirmiers + 1 infirmier non assigné
    - 3 patients avec leurs informations complètes
    - Adresses détaillées et visites planifiées
    - actes.xml : catalogue des actes médicaux avec codes NGAP

Transformations XSLT
Page Infirmier
- infirmier.xsl : transformation cabinet.xml à infirmier.html
    - Affichage pour chaque infirmier 
    - Liste des patients assignés à l'infirmier
    - Détails des soins à effectuer avec descriptions complètes des actes
    - Bouton de génération de facture (JavaScript)

- infirmier.css: mise en forme de la page infirmier

Page Patient
- patient.xsl : transformation cabinet.xml à patient.xml
    - Extraction des données d'un patient (paramètre destinedName)
    - Regroupement de toutes les visites du patient
    - Tri des visites par date décroissante


- patienthtml.xsl : transformation patient.xml à patient.html
    - Affichage des informations personnelles
    - Historique des visites médicales
    - Détails des intervenants et actes réalisés

- patient.css: mise en forme de la fiche patient

JavaScript
- facture.js 