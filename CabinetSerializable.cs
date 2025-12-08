namespace Cabinet_Infirmier;

using System.Xml.Serialization;
using System.Collections.Generic;

[XmlRoot("cabinet", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/medical")]
public class CabinetSerializable
{
    [XmlElement("nom")]
    public string Nom { get; set; }

    [XmlElement("adresse")]
    public Adresse Adresse { get; set; }

    [XmlArray("infirmiers")]
    [XmlArrayItem("infirmier")]
    public List<Infirmier> Infirmiers { get; set; } = new();

    [XmlArray("patients")]
    [XmlArrayItem("patient")]
    public List<Patient> Patients { get; set; } = new();
}
