namespace Cabinet_Infirmier;

using System;
using System.IO;
using System.Xml.Serialization;

public  static  class Serializer
{
    private static readonly string MedicalNS = "http://www.univ-grenoble-alpes.fr/l3miage/medical";

    // Désérialiser : XML -> OBJETS
    public static CabinetSerializable LoadCabinet(string file)
    {
        XmlSerializer serializer =
            new XmlSerializer(typeof(CabinetSerializable), MedicalNS);

        using FileStream fs = File.OpenRead(file);
        return (CabinetSerializable)serializer.Deserialize(fs);
    }

    // Sérialiser : OBJETS -> XML
    public static void SaveCabinet(CabinetSerializable cabinet, string file)
    {
        XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
        ns.Add("", MedicalNS);

        XmlSerializer serializer =
            new XmlSerializer(typeof(CabinetSerializable), MedicalNS);

        using StreamWriter sw = new StreamWriter(file);
        serializer.Serialize(sw, cabinet, ns);
    }
}
