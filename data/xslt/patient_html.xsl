<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet
        xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
        version="1.0">

    <!-- Sortie HTML -->
    <xsl:output method="html" encoding="UTF-8"/>

    <xsl:template match="/">
        <html>
            <head>
                <title>Fiche Patient</title>
                <link rel="stylesheet" type="text/css" href="../../data/css/pagePatient.css"/>
            </head>
            <body>
                <xsl:apply-templates select="patient"/>
            </body>
        </html>
    </xsl:template>

    <!-- patient -->
    <xsl:template match="patient">
        <h1>Fiche Patient</h1>

        <h2>Informations personnelles</h2>
        <p>
            <b>Nom : </b>
            <xsl:value-of select="nom"/>
        </p>
        <p>
            <b>Prénom : </b>
            <xsl:value-of select="prenom"/>
        </p>
        <p>
            <b>Sexe : </b>
            <xsl:value-of select="sexe"/>
        </p>
        <p>
            <b>Date de naissance : </b>
            <xsl:value-of select="naissance"/>
        </p>
        <p>
            <b>Numéro de Sécurité Sociale : </b>
            <xsl:value-of select="numeroSS"/>
        </p>

        <h2>Adresse</h2>
        <p>
            <xsl:value-of select="adresse/rue"/>
        </p>
        <p>
            <xsl:value-of select="adresse/codePostal"/>
            <xsl:text> </xsl:text>
            <xsl:value-of select="adresse/ville"/>
        </p>

        <h2>Visites médicales</h2>
        <xsl:apply-templates select="visite"/>
    </xsl:template>

    <!--  visite -->
    <xsl:template match="visite">
        <div class="visite">
            <p>
                <b>Date : </b>
                <xsl:value-of select="@date"/>
            </p>
            <p>
                <b>Intervenant : </b>
                <xsl:value-of select="intervenant/prenom"/>
                <xsl:text> </xsl:text>
                <xsl:value-of select="intervenant/nom"/>
            </p>
            <p>
                <b>Actes : </b>
            </p>
            <ul>
                <xsl:apply-templates select="acte"/>
            </ul>
        </div>
    </xsl:template>

    <!-- Template pour un acte -->
    <xsl:template match="acte">
        <li><xsl:value-of select="."/></li>
    </xsl:template>

</xsl:stylesheet>