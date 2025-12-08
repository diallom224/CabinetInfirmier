using System.Xml.Serialization;
namespace Cabinet_Infirmier;
public class Infirmier
{
    [XmlAttribute("id")]
    public string Id { get; set; }

    [XmlElement("nom")]
    public string Nom { get; set; }

    [XmlElement("prenom")]
    public string Prenom { get; set; }

    [XmlElement("photo")]
    public string Photo { get; set; }
}