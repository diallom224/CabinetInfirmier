
using System.Text;
using System.Xml.XPath;
using System.Xml.Xsl;
using System.Xml;
using System.Xml.Schema;

public static class XMLUtils
{
    // Validation XML
    public static async Task ValidateXmlFileAsync(string schemaNamespace,
        string xsdFilePath, string xmlFilePath) {
        var settings = new XmlReaderSettings();
        settings.Schemas.Add(schemaNamespace, xsdFilePath);
        settings.ValidationType = ValidationType.Schema;
        Console.WriteLine("Nombre de schemas utilisés dans la validation : "+
                          settings.Schemas.Count);
        settings.ValidationEventHandler += ValidationCallBack;
        var readItems = XmlReader.Create(xmlFilePath, settings);
        while (readItems.Read()) { }
    }
    private static void ValidationCallBack(object? sender, ValidationEventArgs
        e) {
        if (e.Severity.Equals(XmlSeverityType.Warning)) {
            Console.Write("WARNING: ");
            Console.WriteLine(e.Message);
        }
        else if (e.Severity.Equals(XmlSeverityType.Error)) {
            Console.Write("ERROR: ");
            Console.WriteLine(e.Message);
        }
    }


    // Transformation XSLT simple
    public static void XslTransform(string xmlFilePath, string xsltFilePath, string htmlFilePath)
    {
        XPathDocument xpathDoc = new XPathDocument(xmlFilePath);
        XslCompiledTransform xslt = new XslCompiledTransform();
        
        XsltSettings settings = new XsltSettings();
        settings.EnableDocumentFunction = true;
        XmlUrlResolver resolver = new XmlUrlResolver();
        
        xslt.Load(xsltFilePath, settings, resolver);
        
        XmlTextWriter htmlWriter = new XmlTextWriter(htmlFilePath, Encoding.UTF8);
        htmlWriter.Formatting = Formatting.Indented;
        xslt.Transform(xpathDoc, null, htmlWriter, resolver);
        htmlWriter.Close();
    }

    // Transformation XSLT avec paramètre
    public static void XslTransformParam(
        string xmlFilePath,
        string xsltFilePath,
        string htmlFilePath,
        string paramName,
        string paramValue)
    {
        XPathDocument xpathDoc = new XPathDocument(xmlFilePath);
        XslCompiledTransform xslt = new XslCompiledTransform();
        
        XsltSettings settings = new XsltSettings();
        settings.EnableDocumentFunction = true;
        XmlUrlResolver resolver = new XmlUrlResolver();
        
        xslt.Load(xsltFilePath, settings, resolver);
        
        XsltArgumentList args = new XsltArgumentList();
        args.AddParam(paramName, "", paramValue);
        
        XmlTextWriter htmlWriter = new XmlTextWriter(htmlFilePath, Encoding.UTF8);
        htmlWriter.Formatting = Formatting.Indented;
        xslt.Transform(xpathDoc, args, htmlWriter, resolver);
        htmlWriter.Close();
    }
}