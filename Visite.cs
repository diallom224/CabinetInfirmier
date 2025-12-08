namespace Cabinet_Infirmier;

using System.Xml.Serialization;

public class Visite
{
    [XmlAttribute("date")]
    public string Date { get; set; }

    [XmlAttribute("intervenant")]
    public string Intervenant { get; set; }

    [XmlElement("actes")]
    public List<Acte> Actes { get; set; } = new();
}
