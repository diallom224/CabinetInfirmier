namespace Cabinet_Infirmier;

using System.Xml.Serialization;
using System.Collections.Generic;

[XmlRoot("infirmiers", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/medical")]
public class Infirmiers
{
    [XmlElement("infirmier")]
    public List<Infirmier> ListeInfirmiers { get; set; } = new();

    //  Mon Constructeur vide pour le sérialiseur
    public Infirmiers() { }

    // Mon Constructeur avec une liste d'infirmiers
    public Infirmiers(List<Infirmier> infirmiers)
    {
        ListeInfirmiers = infirmiers;
    }
}