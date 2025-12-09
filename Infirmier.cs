using System;
using System.Xml.Serialization;

[XmlRoot("infirmier")]
public class Infirmier
{
    private string id;
    [XmlAttribute("id")]
    public string Id
    {
        get => id;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("L'ID de l'infirmier ne peut pas être vide");
            id = value;
        }
    }

    private string nom;
    [XmlElement("nom")]
    public string Nom
    {
        get => nom;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Le nom ne peut pas être vide");
            nom = value;
        }
    }

    private string prenom;
    [XmlElement("prenom")]
    public string Prenom
    {
        get => prenom;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Le prénom ne peut pas être vide");
            prenom = value;
        }
    }

    [XmlElement("photo")]
    public string Photo { get; set; }
}