using System;
using System.Xml.Serialization;
using System.Text.RegularExpressions;

[XmlRoot("adresse")]
public class Adresse
{
    [XmlElement("etage")]
    public string Etage { get; set; }

    private string numero;
    [XmlElement("numero")]
    public string Numero
    {
        get => numero??"";
        set
        {
            /* tryParse : methode qui transforme notre string en int pour verifier qu'il soit superieur ou egale a 0
             le lien : https://learn.microsoft.com/fr-fr/dotnet/api/system.int32.tryparse?view=net-9.0
             */
            if (!int.TryParse(value, out int n) || n <= 0)
                throw new ArgumentException("Le numéro de rue doit être positif et non nul");
            numero = value;
        }
    }

    private string rue;
    [XmlElement("rue")]
    public string Rue
    {
        get => rue;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("La rue ne peut pas être vide");
            rue = value;
        }
    }

    private string codePostal;
    [XmlElement("codePostal")]
    public string CodePostal
    {
        get => codePostal;
        set
        {
            /*fait une vérification sur une chaîne value avec une expression régulière*/
            if (!Regex.IsMatch(value, @"^\d{5}$"))
                throw new ArgumentException("Le code postal doit être composé de 5 chiffres");
            codePostal = value;
        }
    }

    [XmlElement("ville")]
    public string Ville { get; set; }
}