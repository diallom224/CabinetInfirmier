using System;
using System.Xml;

public class Cabinet
{
    public string Nom { get; set; }
    public Adresse AdresseCabinet { get; set; } = new Adresse();

    public void AnalyseGlobale(string filepath)
    {
        XmlReader reader = XmlReader.Create(filepath);

        Console.WriteLine("Début du parsing du document XML");

        while (reader.Read())
        {
            switch (reader.NodeType)
            {
                case XmlNodeType.Element:
                    Console.WriteLine("élément :"+reader.Name+", Attributs : "+reader.AttributeCount);
                    // Lire tous les attributs
                    if (reader.HasAttributes)
                    {
                        while (reader.MoveToNextAttribute())
                        {
                            Console.WriteLine("  Attribut : " + reader.Name + " = " + reader.Value);
                        }
                        // Revenir à l'élément
                        reader.MoveToElement();
                    }
                    break;

                case XmlNodeType.Text:
                    Console.WriteLine("Texte : " + reader.Value);
                    break;

                case XmlNodeType.EndElement:
                    Console.WriteLine("Fermeture de l'élément : " + reader.Name);
                    break;

                case XmlNodeType.XmlDeclaration:
                    Console.WriteLine("Début du document XML détecté ");
                    break;
                case XmlNodeType.ProcessingInstruction:
                    Console.WriteLine("Instruction de traitement détectée : " + reader.Name);
                    break;

                case XmlNodeType.Comment:
                    Console.WriteLine("Commentaire : " + reader.Value);
                    break;
            }
        }

        Console.WriteLine("Fin du parsing");
    }

    // Fonction pour récupérer le texte d'un élément particulier
    public void RecupererElement(string filepath, string elementName)
    {
        using XmlReader reader = XmlReader.Create(filepath);

        Console.WriteLine("Recherche de tous les éléments "+elementName);

        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element && reader.Name == elementName)
            {
                string contenu = reader.ReadElementContentAsString();
                Console.WriteLine(elementName + " : " + contenu);
            }
        }
    }

    // Fonction pour compter tous les actes différents
    public void CompterActes(string filepath)
    {
        using XmlReader reader = XmlReader.Create(filepath);
        HashSet<string> actes = new HashSet<string>();

        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element && reader.Name == "actes")
            {
                string id = reader.GetAttribute("id");
                if (!string.IsNullOrEmpty(id))
                {
                    actes.Add(id);
                }
            }
        }

        Console.WriteLine("Nombre d'actes différents effectués : " + actes.Count);
        Console.WriteLine("Liste : " + string.Join(", ", actes));
    }

}
