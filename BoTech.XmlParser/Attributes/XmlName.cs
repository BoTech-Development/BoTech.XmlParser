namespace BoTech.XmlParser.Attributes;
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class XmlName : Attribute
{   
    public readonly string Name;
    /// <summary>
    /// Defines a new name of this member in the xml string.
    /// Please note that the deserialisation process 
    /// </summary>
    /// <param name="theNameInTheXmlDocumentOfThisMember">The name of the member in the XML document.</param>
    public XmlName(string theNameInTheXmlDocumentOfThisMember)
    {
        Name = theNameInTheXmlDocumentOfThisMember;
    }
}