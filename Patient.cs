namespace Cabinet_Infirmier;

using System.Xml.Serialization;

public class Patient
{
    [XmlElement("nom")]
    public string Nom { get; set; }

    [XmlElement("prenom")]
    public string Prenom { get; set; }

    [XmlElement("sexe")]
    public string Sexe { get; set; }

    [XmlElement("naissance")]
    public string Naissance { get; set; }

    [XmlElement("numeroSS")]
    public string NumeroSS { get; set; }

    [XmlElement("adresse")]
    public Adresse Adresse { get; set; }

    [XmlElement("visites")]
    public List<Visite> Visites { get; set; } = new();
}
