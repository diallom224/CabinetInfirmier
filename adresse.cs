public class Adresse
{
    public string Rue { get; set; } 
    public string CodePostal { get; set; } 
    public string Ville { get; set; } 
    public string Etage { get; set; } 
    public string Numero { get; set; } 

    public Adresse() { }

    public override string ToString()
    {
        string etageInfo = "";
        if (!string.IsNullOrEmpty(Etage) && Etage != "0")
        {
            etageInfo = "Étage " + Etage + ", ";
        }
        
        return etageInfo + Numero + " " + Rue + ", " + CodePostal + " " + Ville;
    }
}