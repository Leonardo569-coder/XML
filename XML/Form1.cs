using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Serialization;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace XML
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AppendLog("Aplicación lista. Use los botones para probar operaciones XML.");
        }

        private void AppendLog(string text)
        {
            var line = $"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}";
            txtLog.AppendText(line);
        }

        private XDocument GetSampleXDocument()
        {
            return new XDocument(
                new XElement("People",
                    new XElement("Person",
                        new XAttribute("Id", 1),
                        new XElement("Name", "Alice"),
                        new XElement("Age", 30),
                        new XElement("Email", "alice@example.com")
                    ),
                    new XElement("Person",
                        new XAttribute("Id", 2),
                        new XElement("Name", "Bob"),
                        new XElement("Age", 42),
                        new XElement("Email", "bob@example.com")
                    ),
                    new XElement("Person",
                        new XAttribute("Id", 3),
                        new XElement("Name", "Carla"),
                        new XElement("Age", 25),
                        new XElement("Email", "carla@example.com")
                    )
                )
            );
        }

        private void btnCreateXml_Click(object sender, EventArgs e)
        {
            try
            {
                var doc = GetSampleXDocument();
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    doc.Save(saveFileDialog1.FileName);
                    AppendLog($"XML guardado en: {saveFileDialog1.FileName}");
                }
                else
                {
                    var tmp = Path.Combine(Path.GetTempPath(), "sample.xml");
                    doc.Save(tmp);
                    AppendLog($"XML guardado temporal: {tmp}");
                }
            }
            catch (Exception ex)
            {
                AppendLog("Error al crear XML: " + ex.Message);
            }
        }

        private void btnReadXmlDoc_Click(object sender, EventArgs e)
        {
            try
            {
                string path = null;
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                    path = openFileDialog1.FileName;

                XmlDocument doc = new XmlDocument();
                if (!string.IsNullOrEmpty(path))
                {
                    doc.Load(path);
                    AppendLog("Cargado XmlDocument desde: " + path);
                }
                else
                {
                    var xml = GetSampleXDocument().ToString();
                    doc.LoadXml(xml);
                    AppendLog("Cargado XmlDocument desde muestra en memoria.");
                }

                var people = doc.SelectNodes("/People/Person");
                AppendLog($"Person nodes: {people?.Count ?? 0}");
                if (people != null)
                {
                    foreach (XmlNode node in people)
                    {
                        var id = node.Attributes?["Id"]?.Value;
                        var name = node.SelectSingleNode("Name")?.InnerText;
                        var email = node.SelectSingleNode("Email")?.InnerText;
                        AppendLog($"Person Id={id}, Name={name}, Email={email}");
                    }
                }
            }
            catch (Exception ex)
            {
                AppendLog("Error al leer con XmlDocument: " + ex.Message);
            }
        }

        private void btnReadLinq_Click(object sender, EventArgs e)
        {
            try
            {
                XDocument doc;
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    doc = XDocument.Load(openFileDialog1.FileName);
                    AppendLog("Cargado XDocument desde archivo.");
                }
                else
                {
                    doc = GetSampleXDocument();
                    AppendLog("Cargado XDocument desde muestra.");
                }

                var query = doc.Root.Elements("Person")
                    .Where(x => (int)x.Element("Age") > 30)
                    .Select(x => new
                    {
                        Id = (int)x.Attribute("Id"),
                        Name = (string)x.Element("Name"),
                        Age = (int)x.Element("Age")
                    });

                foreach (var p in query)
                    AppendLog($"LINQ: Id={p.Id}, Name={p.Name}, Age={p.Age}");
            }
            catch (Exception ex)
            {
                AppendLog("Error al leer con LINQ to XML: " + ex.Message);
            }
        }

        private void btnXmlReaderWriter_Click(object sender, EventArgs e)
        {
            try
            {
                var tmp = Path.Combine(Path.GetTempPath(), "readerwriter.xml");
                var settings = new XmlWriterSettings { Indent = true, Encoding = Encoding.UTF8 };
                using (var w = XmlWriter.Create(tmp, settings))
                {
                    w.WriteStartDocument();
                    w.WriteStartElement("Items");
                    w.WriteStartElement("Item");
                    w.WriteAttributeString("Id", "100");
                    w.WriteElementString("Name", "SampleItem");
                    w.WriteEndElement();
                    w.WriteEndElement();
                    w.WriteEndDocument();
                }
                AppendLog("XmlWriter creó: " + tmp);

                using (var r = XmlReader.Create(tmp))
                {
                    while (r.Read())
                    {
                        AppendLog($"NodeType={r.NodeType}, Name={r.Name}, Value={r.Value}");
                    }
                }
            }
            catch (Exception ex)
            {
                AppendLog("Error XmlReader/Writer: " + ex.Message);
            }
        }

        [Serializable]
        public class Person
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }
            public string Email { get; set; }
        }

        private void btnSerialize_Click(object sender, EventArgs e)
        {
            try
            {
                var people = new[] {
                    new Person { Id = 1, Name = "Alice", Age = 30, Email = "alice@example.com" },
                    new Person { Id = 2, Name = "Bob", Age = 42, Email = "bob@example.com" }
                };

                var ser = new XmlSerializer(typeof(Person[]), new XmlRootAttribute("People"));
                using (var sw = new StringWriter())
                {
                    ser.Serialize(sw, people);
                    var xml = sw.ToString();
                    AppendLog("Serializado:\n" + xml);
                }
            }
            catch (Exception ex)
            {
                AppendLog("Error al serializar: " + ex.Message);
            }
        }

        private void btnDeserialize_Click(object sender, EventArgs e)
        {
            try
            {
                var ser = new XmlSerializer(typeof(Person[]), new XmlRootAttribute("People"));
                var xml = GetSampleXDocument().ToString();
                using (var sr = new StringReader(xml))
                {
                    var arr = (Person[])ser.Deserialize(sr);
                    if (arr != null)
                    {
                        foreach (var p in arr)
                            AppendLog($"Deserializado: Id={p.Id}, Name={p.Name}, Age={p.Age}, Email={p.Email}");
                    }
                }
            }
            catch (InvalidOperationException)
            {
                AppendLog("No se pudo deserializar con el esquema esperado (el XML muestra puede tener estructura distinta). Intentando leer manualmente...");
                // Fallback: parse manually
                var doc = GetSampleXDocument();
                foreach (var x in doc.Root.Elements("Person"))
                {
                    AppendLog($"Manual: Id={(int)x.Attribute("Id")}, Name={(string)x.Element("Name")}");
                }
            }
            catch (Exception ex)
            {
                AppendLog("Error al deserializar: " + ex.Message);
            }
        }

        private void btnDataSet_Click(object sender, EventArgs e)
        {
            try
            {
                var ds = new DataSet("SampleDS");
                var xml = GetSampleXDocument().ToString();
                using (var sr = new StringReader(xml))
                {
                    ds.ReadXml(sr);
                }
                AppendLog($"DataSet tablas: {ds.Tables.Count}");
                foreach (DataTable t in ds.Tables)
                {
                    AppendLog($"Tabla: {t.TableName}, filas: {t.Rows.Count}");
                }
            }
            catch (Exception ex)
            {
                AppendLog("Error DataSet ReadXml: " + ex.Message);
            }
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            try
            {
                var xsd = @"<?xml version='1.0'?>
<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>
  <xs:element name='People'>
    <xs:complexType>
      <xs:sequence>
        <xs:element name='Person' maxOccurs='unbounded'>
          <xs:complexType>
            <xs:sequence>
              <xs:element name='Name' type='xs:string'/>
              <xs:element name='Age' type='xs:int'/>
              <xs:element name='Email' type='xs:string'/>
            </xs:sequence>
            <xs:attribute name='Id' type='xs:int' use='required'/>
          </xs:complexType>
        </xs:element>
      </xs:sequence>
    </xs:complexType>
  </xs:element>
</xs:schema>";

                var settings = new XmlReaderSettings();
                var schemas = new XmlSchemaSet();
                schemas.Add("", XmlReader.Create(new StringReader(xsd)));
                settings.Schemas = schemas;
                settings.ValidationType = ValidationType.Schema;
                settings.ValidationEventHandler += (s, ev) => AppendLog($"Validation {ev.Severity}: {ev.Message}");

                var xml = GetSampleXDocument().ToString();
                using (var r = XmlReader.Create(new StringReader(xml), settings))
                {
                    while (r.Read()) { }
                }
                AppendLog("Validación completada (si no hubo mensajes, es válida según el XSD).");
            }
            catch (Exception ex)
            {
                AppendLog("Error durante validación: " + ex.Message);
            }
        }

        private void btnTransform_Click(object sender, EventArgs e)
        {
            try
            {
                var xslt = @"<?xml version='1.0'?>
<xsl:stylesheet version='1.0' xmlns:xsl='http://www.w3.org/1999/XSL/Transform'>
  <xsl:output method='html' indent='yes'/>
  <xsl:template match='/'>
    <html><body>
      <h2>People</h2>
      <ul>
        <xsl:for-each select='People/Person'>
          <li><xsl:value-of select='Name'/> (<xsl:value-of select='Age'/>)</li>
        </xsl:for-each>
      </ul>
    </body></html>
  </xsl:template>
</xsl:stylesheet>";

                var transform = new XslCompiledTransform();
                using (var xr = XmlReader.Create(new StringReader(xslt)))
                {
                    transform.Load(xr);
                }

                var doc = GetSampleXDocument();
                using (var sr = doc.CreateReader())
                using (var sw = new StringWriter())
                using (var xw = XmlWriter.Create(sw, transform.OutputSettings))
                {
                    transform.Transform(sr, xw);
                    AppendLog("Resultado transform (HTML):\n" + sw.ToString());
                }
            }
            catch (Exception ex)
            {
                AppendLog("Error al transformar: " + ex.Message);
            }
        }

        private void btnXPath_Click(object sender, EventArgs e)
        {
            try
            {
                var doc = GetSampleXDocument();
                var names = doc.XPathSelectElements("/People/Person/Name").Select(x => x.Value).ToArray();
                AppendLog("Nombres (XPath): " + string.Join(", ", names));
                // Buscar persona con nombre 'Bob'
                var bob = doc.XPathSelectElements("/People/Person[Name='Bob']").FirstOrDefault();
                if (bob != null)
                    AppendLog("Encontrado Bob: Age=" + bob.Element("Age")?.Value);
            }
            catch (Exception ex)
            {
                AppendLog("Error XPath: " + ex.Message);
            }
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
        }
    }
}
