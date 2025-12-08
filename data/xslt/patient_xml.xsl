<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet
        xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
        xmlns:ci="http://www.univ-grenoble-alpes.fr/l3miage/medical"
        xmlns:act="http://www.univ-grenoble-alpes.fr/l3miage/actes"
        version="1.0">

    <!-- Paramètre patient -->
    <xsl:param name="destinedName">Pourferlavésel</xsl:param>

    <!-- Sortie XML -->
    <xsl:output method="xml" indent="yes" encoding="UTF-8"/>

    <!-- Chargement du fichier actes.xml -->
    <xsl:variable name="actes" select="document('../xml/actes.xml')/act:ngap"/>

    <!-- Template racine -->
    <xsl:template match="/">
        <xsl:apply-templates select="//ci:patients/ci:patient[ci:nom=$destinedName]"/>
    </xsl:template>

    <!-- Template pour un patient -->
    <xsl:template match="ci:patient">
        <patient>
            <nom>
                <xsl:value-of select="ci:nom"/>
            </nom>
            <prenom>
                <xsl:value-of select="ci:prenom"/>
            </prenom>
            <sexe>
                <xsl:value-of select="ci:sexe"/>
            </sexe>
            <naissance>
                <xsl:value-of select="ci:naissance"/>
            </naissance>
            <numeroSS>
                <xsl:value-of select="ci:numeroSS"/>
            </numeroSS>

            <adresse>
                <rue>
                    <xsl:value-of select="ci:adresse/ci:rue"/>
                </rue>
                <codePostal>
                    <xsl:value-of select="ci:adresse/ci:codePostal"/>
                </codePostal>
                <ville>
                    <xsl:value-of select="ci:adresse/ci:ville"/>
                </ville>
            </adresse>

            <!-- Visites triées par date décroissante -->
            <xsl:apply-templates select="ci:visites">
                <xsl:sort select="@date" order="descending"/>
            </xsl:apply-templates>
        </patient>
    </xsl:template>

    <!-- Template pour une visite -->
    <xsl:template match="ci:visites">
        <visite>
            <xsl:attribute name="date">
                <xsl:value-of select="@date"/>
            </xsl:attribute>

            <!-- Intervenant -->
            <xsl:variable name="idIntervenant" select="@intervenant"/>
            <intervenant>
                <nom>
                    <xsl:value-of select="//ci:infirmier[@id=$idIntervenant]/ci:nom"/>
                </nom>
                <prenom>
                    <xsl:value-of select="//ci:infirmier[@id=$idIntervenant]/ci:prenom"/>
                </prenom>
            </intervenant>

            <!-- Actes -->
            <xsl:apply-templates select="ci:actes"/>
        </visite>
    </xsl:template>

    <!-- Template acte -->
    <xsl:template match="ci:actes">
        <xsl:variable name="acteId" select="@id"/>
        <xsl:variable name="acteTrouve" select="$actes/act:actes/act:acte[@id=$acteId]"/>

        <acte>
            <xsl:value-of select="$acteTrouve"/>
        </acte>
    </xsl:template>

</xsl:stylesheet>