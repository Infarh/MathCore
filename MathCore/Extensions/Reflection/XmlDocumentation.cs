using System.Xml.Linq;

namespace MathCore.Extensions.Reflection;

public static class TypeXmlDocumentationEx
{
    extension(Type type)
    {


#if NET9_0_OR_GREATER
        public async Task<XmlDocumentationType?> GetXmlDocumentationAsync(CancellationToken Cancel = default)
        {
            var asm = type.Assembly;
            var asm_location = asm?.Location;
            if (File.Exists(asm_location) is not true)
                return null;

            if (new FileInfo(Path.ChangeExtension(asm_location, ".xml")) is not { Exists: true } xml_file_info)
                return null;

            XDocument x_document;
            using (var stream = xml_file_info.OpenRead())
                x_document = await XDocument.LoadAsync(stream, LoadOptions.None, Cancel).ConfigureAwait(false);

            var type_name = type.Name;
            var xml_node_name = $"T:{type_name}";

            if (x_document.Descendants("member").FirstOrDefault(member => member.Attribute("name")?.Value == xml_node_name) is not { } xml_type)
                return null;


            return new XmlDocumentationType
            {
                Summary = xml_type.Element("summary")?.Value?.Trim(),
                Remarks = xml_type.Element("remarks")?.Value?.Trim(),
                Example = xml_type.Element("example")?.Value?.Trim()
            };
        }
#else

#endif
    }
}

public class XmlDocumentationType
{
    public string? Summary { get; init; }

    public string? Remarks { get; init; }

    public string? Example { get; init; }

    public override string ToString() => $"Summary: {Summary}\r\nRemarks: {Remarks}\r\nExample: {Example}";
}