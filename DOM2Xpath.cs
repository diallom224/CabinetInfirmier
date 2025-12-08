using System;
using System.Xml;

namespace Cabinet_Infirmier
{
    public class DOM2Xpath
    {
        private XmlDocument doc;
        private XmlNamespaceManager nsmgr;

        public DOM2Xpath(string fichier)
        {
            doc = new XmlDocument();
            doc.Load(fichier);
            nsmgr = new XmlNamespaceManager(doc.NameTable);
        }

        // Fonction de base comme dans l'exemple du prof
        public XmlNodeList getXPath(string prefix, string uri, string xpath)
        {
            nsmgr.AddNamespace(prefix, uri);
            return doc.SelectNodes(xpath, nsmgr);
        }

        // Compter le nombre d'éléments
        public int count(string elementName)
        {
            String xpath = "//ci:" + elementName;
            XmlNodeList liste = getXPath("ci", "http://www.univ-grenoble-alpes.fr/l3miage/medical", xpath);
            return liste.Count;
        }

        // Vérifier si le cabinet a une adresse complète
        public bool cabinetHasAdresse()
        {
            String xpathRue = "//ci:cabinet/ci:adresse/ci:rue";
            XmlNodeList rue = getXPath("ci", "http://www.univ-grenoble-alpes.fr/l3miage/medical", xpathRue);
            
            String xpathCP = "//ci:cabinet/ci:adresse/ci:codePostal";
            XmlNodeList cp = getXPath("ci", "http://www.univ-grenoble-alpes.fr/l3miage/medical", xpathCP);
            
            String xpathVille = "//ci:cabinet/ci:adresse/ci:ville";
            XmlNodeList ville = getXPath("ci", "http://www.univ-grenoble-alpes.fr/l3miage/medical", xpathVille);
            
            return (rue.Count > 0 && cp.Count > 0 && ville.Count > 0);
        }

        // Vérifier si tous les éléments ont une adresse complète
        public bool hasAdresse(string elementName)
        {
            int nbElements = count(elementName);
            
            String xpathRue = "//ci:" + elementName + "/ci:adresse/ci:rue";
            XmlNodeList rue = getXPath("ci", "http://www.univ-grenoble-alpes.fr/l3miage/medical", xpathRue);
            
            String xpathCP = "//ci:" + elementName + "/ci:adresse/ci:codePostal";
            XmlNodeList cp = getXPath("ci", "http://www.univ-grenoble-alpes.fr/l3miage/medical", xpathCP);
            
            String xpathVille = "//ci:" + elementName + "/ci:adresse/ci:ville";
            XmlNodeList ville = getXPath("ci", "http://www.univ-grenoble-alpes.fr/l3miage/medical", xpathVille);
            
            return (rue.Count == nbElements && cp.Count == nbElements && ville.Count == nbElements);
        }

        // Vérifier un numéro de sécurité sociale
        public bool checkNumeroSS(string numeroSS, string dateNaissance, string sexe)
        {
            // Vérifier la longueur
            if (numeroSS.Length != 15)
                return false;

            // Vérifier le sexe (1er chiffre)
            if (sexe == "M" && numeroSS[0] != '1')
                return false;
            if (sexe == "F" && numeroSS[0] != '2')
                return false;

            return true;
        }

        // Vérifier tous les numéros de sécurité sociale
        public bool checkAllNumeroSS()
        {
            String xpath = "//ci:patient";
            XmlNodeList patients = getXPath("ci", "http://www.univ-grenoble-alpes.fr/l3miage/medical", xpath);
            
            bool tousValides = true;
            
            foreach (XmlNode patient in patients)
            {
                XmlNamespaceManager nsmgr2 = new XmlNamespaceManager(patient.OwnerDocument.NameTable);
                nsmgr2.AddNamespace("ci", "http://www.univ-grenoble-alpes.fr/l3miage/medical");
                
                String nom = patient.SelectSingleNode("ci:nom", nsmgr2).InnerText;
                String numeroSS = patient.SelectSingleNode("ci:numeroSS", nsmgr2).InnerText;
                String naissance = patient.SelectSingleNode("ci:naissance", nsmgr2).InnerText;
                String sexe = patient.SelectSingleNode("ci:sexe", nsmgr2).InnerText;
                
                if (checkNumeroSS(numeroSS, naissance, sexe))
                {
                    Console.WriteLine(nom + " : numéro SS valide");
                }
                else
                {
                    Console.WriteLine(nom + " : numéro SS INVALIDE");
                    tousValides = false;
                }
            }
            
            return tousValides;
        }
    }
}