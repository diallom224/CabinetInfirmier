<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet
        xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
        xmlns:ci="http://www.univ-grenoble-alpes.fr/l3miage/medical"
        xmlns:act="http://www.univ-grenoble-alpes.fr/l3miage/actes"
        version="1.0">

    <xsl:output method="html" encoding="UTF-8" omit-xml-declaration="yes"/>

    <!-- ID de l'infirmière -->
    <xsl:param name="destinedId">001</xsl:param>

    <!-- actes.xml -->
    <xsl:variable name="actes" select="document('../../data/xml/actes.xml')/act:ngap"/>

    <xsl:template match="/">
        <html>
            <head>
                <title>Page Infirmiere</title>
                <link rel="stylesheet" type="text/css" href="../../data/css/infirmierPage.css"/>
                <!-- Ajoute le fichier JavaScript avec XSLT (on ne peut pas écrire <script> direct) car c# n'arrive pas a genéré correctement mon infirmier001.html-->
                <xsl:element name="script">
                    <xsl:attribute name="type">text/javascript</xsl:attribute>
                    <xsl:attribute name="src">../../data/js/buttonScript.js</xsl:attribute>
                    <xsl:text> </xsl:text>  
                </xsl:element>


            </head>
            <body>
                <xsl:variable name="infirmier" select="//ci:infirmier[@id=$destinedId]"/>
                <xsl:variable name="nom" select="$infirmier/ci:nom"/>

                <!-- Comptage des patients -->
                <xsl:variable name="nbPatients" select="count(//ci:patient[ci:visites/@intervenant=$destinedId])"/>

                <h1>Bonjour <xsl:value-of select="$nom"/></h1>
                <p>Aujourd'hui, vous avez <xsl:value-of select="$nbPatients"/> patient(s).</p>

                <!-- Liste patients -->
                <xsl:if test="$nbPatients > 0">
                    <xsl:apply-templates select="//ci:patient[ci:visites/@intervenant=$destinedId]"/>
                </xsl:if>
            </body>
        </html>
    </xsl:template>

    <!--  Template pour un patient  -->
    <xsl:template match="ci:patient">
        <div class="patient">
            <!-- Nom du patient -->
            <h2>
                <xsl:value-of select="ci:nom"/>
            </h2>

            <!-- Adresse -->
            <div class="adresse">
                <p>
                    <b>Adresse : </b>
                    <!-- une condition pour l'etage -->
                    <xsl:if test="ci:adresse/ci:etage != '' and ci:adresse/ci:etage != '0'">
                        Étage <xsl:value-of select="ci:adresse/ci:etage"/>,
                    </xsl:if>
                    <xsl:value-of select="ci:adresse/ci:numero"/>
                    <xsl:text> </xsl:text>
                    <xsl:value-of select="ci:adresse/ci:rue"/>,
                    <xsl:value-of select="ci:adresse/ci:codePostal"/>
                    <xsl:text> </xsl:text>
                    <xsl:value-of select="ci:adresse/ci:ville"/>
                </p>
            </div>

            <!-- Soins -->
            <div class="soins">
                <h3>Soins à effectuer :</h3>
                <ul>
                    <!-- Sélection des actes  -->
                    <xsl:apply-templates select="ci:visites[@intervenant=$destinedId]/ci:actes"/>
                </ul>
            </div>

            <!-- Facture -->
            <xsl:element name="button">
                <xsl:attribute name="class">bouton-facture</xsl:attribute>
                <xsl:attribute name="onclick">
                    <xsl:text>openFacture('</xsl:text>
                    <xsl:value-of select="ci:prenom"/>
                    <xsl:text>','</xsl:text>
                    <xsl:value-of select="ci:nom"/>
                    <xsl:text>','</xsl:text>
                    <xsl:value-of select="ci:visites[@intervenant=$destinedId]/ci:actes/@id"/>
                    <xsl:text>')</xsl:text>
                </xsl:attribute>
                Facture
            </xsl:element>
        </div>
    </xsl:template>

    <!-- Template pour un acte -->
    <xsl:template match="ci:actes">
        <li>
            <xsl:variable name="acteId" select="@id"/>
            <xsl:variable name="acteTrouve" select="$actes/act:actes/act:acte[@id=$acteId]"/>

            <strong><xsl:value-of select="$acteId"/> - </strong>
            <xsl:value-of select="$acteTrouve"/>
        </li>
    </xsl:template>

</xsl:stylesheet>