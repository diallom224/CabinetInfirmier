using System;
using System.Xml;
using Cabinet_Infirmier;

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Validation des fichiers XML ---");

        // Cabinet
        XMLUtils.ValidateXmlFileAsync(
            "http://www.univ-grenoble-alpes.fr/l3miage/medical",
            "data/xsd/cabinet.xsd",
            "data/xml/cabinet.xml"
        );

        // Actes
        XMLUtils.ValidateXmlFileAsync(
            "http://www.univ-grenoble-alpes.fr/l3miage/actes",
            "data/xsd/actes.xsd",
            "data/xml/actes.xml"
        );
        
        Console.WriteLine();
        
        Console.WriteLine();
        Console.WriteLine("--- Vérifications DOM et XPath ---");
        Console.WriteLine();

        // Créer l'objet DOM2Xpath
        DOM2Xpath cabinetDOM = new DOM2Xpath("data/xml/cabinet.xml");

        // 1. Vérifier qu'il y a 3 infirmiers
        String xpathInfirmiers = "//ci:infirmier[@id!='000']";
        XmlNodeList infirmiers = cabinetDOM.getXPath("ci", "http://www.univ-grenoble-alpes.fr/l3miage/medical", xpathInfirmiers);
        Console.WriteLine("Nombre d'infirmiers : " + infirmiers.Count);

        // 2. Vérifier qu'il y a des patients avec la fonction count
        int nbPatients = cabinetDOM.count("patient");
        Console.WriteLine("Nombre de patients : " + nbPatients);

        // 3. Vérifier l'adresse complète du cabinet
        if (cabinetDOM.cabinetHasAdresse())
            Console.WriteLine("Adresse cabinet : complète");
        else
            Console.WriteLine("Adresse cabinet : incomplète");

        // 4. Vérifier les adresses des patients avec hasAdresse
        if (cabinetDOM.hasAdresse("patient"))
            Console.WriteLine("Adresses patients : toutes complètes");
        else
            Console.WriteLine("Adresses patients : certaines incomplètes");

        // 5. Vérifier tous les numéros de sécurité sociale
        Console.WriteLine();
        Console.WriteLine("Vérification des numéros de sécurité sociale :");
        bool tousValides = cabinetDOM.checkAllNumeroSS();
        Console.WriteLine();
        if (tousValides)
            Console.WriteLine("Tous les numéros SS sont valides");
        else
            Console.WriteLine("Certains numéros SS sont invalides");

        Console.WriteLine();
        
        Console.WriteLine("--- Transformations XSLT ---");

        // Transformation infirmière avec paramètre id = "001"
        XMLUtils.XslTransformParam(
            "data/xml/cabinet.xml",
            "data/xslt/cabinet.xsl",
            "output/infirmier001.html",
            "destinedId",
            "001"
        );
        Console.WriteLine("Page infirmier générée : infirmier001.html");

        // Transformation patient XML avec paramètre nom = "Pourferlavésel"
        XMLUtils.XslTransformParam(
            "data/xml/cabinet.xml",
            "data/xslt/patient_xml.xsl",
            "data/xml/Pourferlavésel.xml",
            "destinedName",
            "Pourferlavésel"
        );
        Console.WriteLine("Fichier patient XML généré");

        // Transformation patient HTML
        XMLUtils.XslTransform(
            "data/xml/Pourferlavésel.xml",
            "data/xslt/patient_html.xsl",
            "output/patient.html"
        );
        Console.WriteLine("Page patient générée : patient.html");
        
        //XmLReader execution
        Console.WriteLine();
        Console.WriteLine("--- Analyse du Cabinet ---");
        
        // Création d'une instance de Cabinet
        Cabinet cabinet = new Cabinet();

        string cabinetFile = "data/xml/cabinet.xml";

        // Analyse globale du fichier XML
        cabinet.AnalyseGlobale(cabinetFile);

        Console.WriteLine();
        // Récupérer tous les noms des patients
        cabinet.RecupererElement(cabinetFile, "nom");

        Console.WriteLine();
        // Compter tous les actes différents
        cabinet.CompterActes(cabinetFile);
        
        Console.WriteLine();
        Console.WriteLine("--- Sérialisation ---");
        
        //------------------------------------- la partie serialisation ----------------------------------------------------------------------------------

        CabinetSerializable cab = Serializer.LoadCabinet("data/xml/cabinet.xml");
        Console.WriteLine("Cabinet chargé : " + cab.Nom);
        Console.WriteLine("Nombre de patients : " + cab.Patients.Count);

         // Modif test
        cab.Nom = "Cabinet test 2025";

        // Sauvegarde
        Serializer.SaveCabinet(cab, "data/xml/cabinet_serialized.xml");

        Console.WriteLine("Fichier sérialisé : cabinet_serialized.xml");
        
        // Ajouter un patient test
        var patient = new Patient
        {
            Nom = "maxence",
            Prenom = "theron",
            Sexe = "M",
            Naissance = "1990-05-12",
            NumeroSS = "199055123456789",
            Adresse = new Adresse
            {
                Rue = "Rue du Parc",
                Numero = "11",
                CodePostal = "38000",
                Ville = "Grenoble"
            }
        };
        cab.Patients.Add(patient);
        
        Console.WriteLine("le nobre de patien dans le cabinet modifier  : "+ cab.Patients.Count);

        // Sérialiser dans un fichier modifié
        Serializer.SaveCabinet(cab, "data/xml/cabinet_modif.xml");
        Console.WriteLine("Cabinet modifié sérialisé : cabinet_modif.xml");

        // À ajouter dans la section Sérialisation de Programme.cs

        Console.WriteLine();
        Console.WriteLine("--- Sérialisation de la liste d'infirmiers ---");

        // Option 1 : Extraire les infirmiers depuis le cabinet
        Console.WriteLine("\n1. Extraction des infirmiers depuis cabinet.xml");
        Serializer.ExtractInfirmiersCabinet("data/xml/cabinet.xml", "data/xml/infirmiers.xml");
        Console.WriteLine("Infirmiers extraits et sauvegardés dans : infirmiers.xml");

        // Option 2 : Charger la liste d'infirmiers depuis le fichier XML créé
        Console.WriteLine("\n2. Chargement de la liste d'infirmiers");
        Infirmiers listeInfirmiers = Serializer.LoadInfirmiers("data/xml/infirmiers.xml");
        Console.WriteLine("Liste d'infirmiers chargée : " + listeInfirmiers.ListeInfirmiers.Count + " infirmier(s)");

        // Afficher les infirmiers chargés
        foreach (var inf in listeInfirmiers.ListeInfirmiers)
        {
            Console.WriteLine($"  - {inf.Prenom} {inf.Nom} (ID: {inf.Id})");
        }

        // 3. Sauvegarder la liste (test de sérialisation)
        Console.WriteLine("\n3. Test de sérialisation");
        Serializer.SaveInfirmiers(listeInfirmiers, "data/xml/infirmiers_serialiser.xml");
        Console.WriteLine("Liste sérialisée dans : infirmiers_serialiser.xml");

        // 4. Modifier la liste (ajouter un infirmier)
        Console.WriteLine("\n4. Modification de la liste");
        var nouvelInfirmier = new Infirmier
        {
            Id = "004",
            Nom = "Dupont",
            Prenom = "Marie",
            Photo = "marie.jpg"
        };
        listeInfirmiers.ListeInfirmiers.Add(nouvelInfirmier);

        Console.WriteLine("Après ajout : " + listeInfirmiers.ListeInfirmiers.Count + " infirmier(s)");

        // 5. Sauvegarder la liste modifiée
        Serializer.SaveInfirmiers(listeInfirmiers, "data/xml/infirmiers_modif.xml");
        Console.WriteLine("Liste modifiée sérialisée dans : infirmiers_modif.xml");

        // 6. Re-charger pour vérifier
        Console.WriteLine("\n5. Vérification de la désérialisation");
        Infirmiers listeReload = Serializer.LoadInfirmiers("data/xml/infirmiers_modif.xml");
        Console.WriteLine("Vérification après rechargement : " + listeReload.ListeInfirmiers.Count + " infirmier(s)");

        // Afficher tous les infirmiers rechargés
        foreach (var inf in listeReload.ListeInfirmiers)
        {
            Console.WriteLine($"  - {inf.Prenom} {inf.Nom} (ID: {inf.Id})");
        }

        Console.WriteLine("\n✓ Test de sérialisation/désérialisation réussi !");

        Console.WriteLine();
        Console.WriteLine("Programme terminé");
    }
}