namespace Cabinet_Infirmier;

using System;
using System.IO;
using System.Xml.Serialization;

public static class Serializer
{
    private static readonly string MedicalNS = "http://www.univ-grenoble-alpes.fr/l3miage/medical";

    // Désérialiser : XML -> OBJETS (Cabinet)
    public static CabinetSerializable ChargerCabinet(string file)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(CabinetSerializable), MedicalNS);

        using FileStream fs = File.OpenRead(file);
        return (CabinetSerializable)serializer.Deserialize(fs);
    }

    // Sérialiser : OBJETS -> XML (Cabinet)
    public static void SauvegarderCabinet(CabinetSerializable cabinet, string file)
    {
        XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
        ns.Add("", MedicalNS);

        XmlSerializer serializer = new XmlSerializer(typeof(CabinetSerializable), MedicalNS);

        using StreamWriter sw = new StreamWriter(file);
        serializer.Serialize(sw, cabinet, ns);
    }

    // Désérialiser : XML -> OBJETS (Liste Infirmiers)
    public static Infirmiers ChargerInfirmiers(string file)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(Infirmiers), MedicalNS);

        using FileStream fs = File.OpenRead(file);
        return (Infirmiers)serializer.Deserialize(fs);
    }

    // Sérialiser : OBJETS -> XML (Liste Infirmiers)
    public static void SauvegarderInfirmiers(Infirmiers infirmiers, string file)
    {
        XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
        ns.Add("", MedicalNS);

        XmlSerializer serializer = new XmlSerializer(typeof(Infirmiers), MedicalNS);

        using StreamWriter sw = new StreamWriter(file);
        serializer.Serialize(sw, infirmiers, ns);
    }

    // Extraire les infirmiers d'un cabinet et créer un fichier infirmiers.xml
    public static void ExtractInfirmiersCabinet(string cabinetFile, string infirmiersFile)
    {
        // Charger le cabinet
        CabinetSerializable cabinet = ChargerCabinet(cabinetFile);
        
        // Créer l'objet Infirmiers avec la liste du cabinet
        Infirmiers infirmiers = new Infirmiers(cabinet.Infirmiers);
        
        // Sauvegarder dans un fichier séparé
        SauvegarderInfirmiers(infirmiers, infirmiersFile);
    }
}