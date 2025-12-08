namespace Cabinet_Infirmier;

using System.Xml.Serialization;

public class Acte
{
    [XmlAttribute("id")]
    public string Id { get; set; }
}
