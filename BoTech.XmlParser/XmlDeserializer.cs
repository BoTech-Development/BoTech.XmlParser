using System.Reflection;
using System.Runtime.CompilerServices;
using BoTech.XmlParser.Helper.Deserializer;
using BoTech.XmlParser.Models;
using BoTech.XmlParser.Models.Deserializer;
using BoTech.XmlParser.Services;

namespace BoTech.XmlParser;

public class XmlDeserializer
{
    private SemiParsedNodeTypeResolver? _nodeTypeResolver;
    private XmlNodeTypeValidator? _nodeTypeValidator;
    private XmlNodePropertyValidator? _nodePropertyValidator;
    private XmlNodeGenericReferencedTypeGenerator? _nodeGenericTypeGenerator;
    private XmlNodeTypeActivator? _nodeTypeActivator;
    /// <summary>
    /// Deserialize any XML.
    /// </summary>
    /// <param name="xml"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    [Obsolete("This method will be removed in v1.2.0! Please use T? Deserialize<T>(string xml) instead.")]
    public object? Deserialize(string xml)
    {
        return Deserialize(xml, Assembly.GetCallingAssembly());
    }

    /// <summary>
    /// Deserialize XML into the specified type.
    /// </summary>
    /// <param name="xml">The XML string to deserialize.</param>
    /// <typeparam name="T">The type represented by the XML.</typeparam>
    /// <returns>The deserialized value, or <c>null</c> when the XML has no value.</returns>
    public T? Deserialize<T>(string xml)
    {
        return (T?)Deserialize(xml, typeof(T).Assembly);
    }

    private object? Deserialize(string xml, Assembly callingAssembly)
    {
        GroupedXmlStringNode masterParentNode = CreateInitialNestedXmlStructureFromSplitXml(
            SplitXmlStringByLessThanCharAndRemoveSpacesAndNewLineSymbols(xml));
        XmlNode node = new GroupedXmlStringToXmlNodeConverter().ConvertGroupedXmlNodesToXmlNodes(masterParentNode);
        InitializeTypeHelper(callingAssembly);
        CheckResolveAndInstantiateNodesRecursive(node);
        TypeResolver.Clear();
        return node.Children[0].Value;
    }

    /// <summary>
    /// Inits all helper objects.
    /// </summary>
    /// <param name="callingAssembly"></param>
    private void InitializeTypeHelper(Assembly callingAssembly)
    {
        _nodeTypeResolver = new SemiParsedNodeTypeResolver(callingAssembly);
        _nodeTypeValidator = new XmlNodeTypeValidator();
        _nodePropertyValidator = new XmlNodePropertyValidator();
        _nodeGenericTypeGenerator = new XmlNodeGenericReferencedTypeGenerator();
        _nodeTypeActivator = new XmlNodeTypeActivator();
    }
    /// <summary>
    /// Checks the following:
    ///  1. Each type is instantiable via an empty constructor.
    ///  2. Each Property declared in the XmlNode is defined and settable in the referenced type.
    /// Resolves the following:
    ///  1. The referenced type for each XmlNode.
    /// </summary>
    /// <param name="node">The Main node.</param>
    private void CheckResolveAndInstantiateNodesRecursive(XmlNode node)
    {
        _nodeTypeResolver!.TryToResolveNodeTypesAndStoreThemInXmlNodes(node);
        _nodeTypeValidator!.CheckNodeTypeForEmptyConstructors(node);
        _nodePropertyValidator!.CheckIfDeclaredPropertiesAreValid(node);
        node.ReferencedType = _nodeGenericTypeGenerator!.GenerateGenericReferencedTypeFromXmlNode(node);
        node.Value = _nodeTypeActivator!.CreateInstanceAndPopulatePrimitivePropertiesForXmlNode(node);
        foreach (XmlNode childNode in node.Children) CheckResolveAndInstantiateNodesRecursive(childNode);
        _nodeTypeActivator!.PopulateContentPropertiesForXmlNode(node);

    }
    /// <summary>
    /// Splits the string with the smaller than char and removes all spaces and the <c>\n</c> symbol.
    /// </summary>
    /// <param name="xml"></param>
    /// <returns>An array that contains the trimmed / split strings-</returns>
    private string[] SplitXmlStringByLessThanCharAndRemoveSpacesAndNewLineSymbols(string xml)
    {
        string[] splittedXml = xml.Split("<");
        for (int i = 0; i < splittedXml.Length; i++) splittedXml[i] = splittedXml[i].Trim().Replace("\n", "");
        return splittedXml;
    }
    /// <summary>
    /// Creates the <see cref="GroupedXmlStringNode"/> structure. When an Xml Node has a body defined, all item of this body will be inserted as children to the current <see cref="GroupedXmlStringNode"/>.
    /// </summary>
    /// <param name="splitXml">The split xml by the <see cref="SplitXmlStringByLessThanCharAndRemoveSpacesAndNewLineSymbols"/> method. </param>
    /// <returns>The master parent node.</returns>
    private GroupedXmlStringNode CreateInitialNestedXmlStructureFromSplitXml(string[] splitXml)
    {
        GroupedXmlStringNode masterParentNode = new GroupedXmlStringNode(splitXml[1]);
        GroupedXmlStringNode currentParentNode = masterParentNode;
        Stack<GroupedXmlStringNode> nestedNodeStructure = new Stack<GroupedXmlStringNode>();
        bool startsWithEndXmlTag = false;
        bool hasXmlTagABody = false;
        foreach (string xmlPart in splitXml.Skip(2))
        {
            startsWithEndXmlTag = xmlPart.StartsWith("/");
            hasXmlTagABody = xmlPart.EndsWith("/>");
            if (!startsWithEndXmlTag && !hasXmlTagABody)
            {
                GroupedXmlStringNode newNode = GetAndCreateNewGroupedXmlStringNodeAndAddToParentNode(currentParentNode, xmlPart);
                nestedNodeStructure.Push(newNode);
                currentParentNode = newNode;
            }
            else if (!startsWithEndXmlTag && hasXmlTagABody)
            {
                GetAndCreateNewGroupedXmlStringNodeAndAddToParentNode(currentParentNode, xmlPart);
            }
            else if(startsWithEndXmlTag && !hasXmlTagABody && nestedNodeStructure.Count > 1)
            {
                nestedNodeStructure.Pop();
                currentParentNode = nestedNodeStructure.Peek();  
            }
        }
        return masterParentNode;
    }

    private GroupedXmlStringNode GetAndCreateNewGroupedXmlStringNodeAndAddToParentNode(GroupedXmlStringNode parentNode,
        string xmlPart)
    {
        GroupedXmlStringNode newNode = new GroupedXmlStringNode(xmlPart);
        parentNode.Children.Add(newNode);
        return newNode;
    }
}