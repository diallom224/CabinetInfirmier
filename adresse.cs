using System;
using System.Xml.Serialization;

public class Adresse
{
    [XmlElement("etage")]
    public string Etage { get; set; }

    [XmlElement("numero")]
    public string Numero { get; set; }

    [XmlElement("rue")]
    public string Rue { get; set; }

    [XmlElement("codePostal")]
    public string CodePostal { get; set; }

    [XmlElement("ville")]
    public string Ville { get; set; }

    public Adresse() { }

    public override string ToString()
    {
        string etageInfo = "";
        if (!string.IsNullOrEmpty(Etage) && Etage != "0")
            etageInfo = "Étage " + Etage + ", ";

        return $"{etageInfo}{Numero} {Rue}, {CodePostal} {Ville}";
    }
}