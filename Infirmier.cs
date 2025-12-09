using System.Text.RegularExpressions;
using System.Xml.Serialization;
namespace Cabinet_Infirmier;
public class Infirmier
{
    private string nom;
    private string prenom;

    [XmlAttribute("id")]
    //init : car on le definit automatiquement l'id et une seule fois 
    public string Id { get; init; }
    
    [XmlElement("nom")] 
    public string Nom
    {
        //si le nom est null alors on mets ""
        get => nom ?? "";
        set
        {
            // IsNullOrWhiteSpace : return vrai si notre string est null ou vide
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("le nom ne peut pas etre null ou vide");
            //Regex pour avoir que des lettres alphabetiques dans le nom qui commence (^) et finisse ($) par a-z ou A-Z avec au moin un (+) 
            //if(!Regex.IsMatch(value, @"^[a-zA-Z]+$"))
               // throw new ArgumentException("Le nom contient des caracteres invalides");
            nom = value;
            
        }
    }
    
    [XmlElement("prenom")]
    public string Prenom
    {
        get=>prenom ?? "" ;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("le prenom ne peut pas etre null ou vide");
            prenom = value;
            
        }
    }

    [XmlElement("photo")]
    //init : car on le definit automatiquement et une seule fois 
    public string Photo { get; init; }
    
    //constructeur vide pour le serialiseur
    public Infirmier(){}
    
}