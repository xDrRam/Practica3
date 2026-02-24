using System.Xml.Linq;

namespace Practica3
{
    public partial class FormXML : Form
    {
        bool saved = false;
        string path = "";
        string texto = "";
        public FormXML()
        {
            InitializeComponent();
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbEditor.Clear();
            path = "";
            saved = false;
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (saved == false)
            {
                Guardar();
                saved = true;
            }
            else
            {
                using (StreamWriter sw = new StreamWriter(path))
                {
                    sw.Write(rtbEditor.Text);
                }
            }
        }

        private void guardarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(path))
            {
                Guardar();
            }
            else
            {
                guardarXML(path);
            }

           ;
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ofdEditor.Filter = "Archivo XML (*.xml)|*.xml";
            if (ofdEditor.ShowDialog() == DialogResult.OK)
            {
            path = ofdEditor.FileName;
            XElement root = XElement.Load(path);
            //Pasamos el texto
            rtbEditor.Text = root.Element("Texto").Value;

            //Pasamos la fuente
            XElement fuente = root.Element("Fuente");
            string nombre = fuente.Attribute("Nombre").Value;
            float Tamaño = float.Parse(fuente.Attribute("Tamaño").Value);
            FontStyle estilo = (FontStyle)Enum.Parse(typeof(FontStyle), fuente.Attribute("Estilo").Value);
            rtbEditor.Font = new Font(nombre, Tamaño, estilo);

            //Ahora los colores
            XElement colores = root.Element("Colores");
            rtbEditor.ForeColor = Color.FromArgb(int.Parse(colores.Attribute("Color").Value));
            rtbEditor.BackColor = Color.FromArgb(int.Parse(colores.Attribute("Fondo").Value));
            }
            saved = true;

        }

        private void salirToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void Guardar()
        {
            sfdEditor.Filter = "Archivo XML (*.xml)|*.xml";

            if (sfdEditor.ShowDialog() == DialogResult.OK)
            {
                path = sfdEditor.FileName;
                guardarXML(path);
                saved = true;
                MessageBox.Show("Archivo guardado");

            }
        }

        private void guardarXML(string ruta)
        {
            XElement root = new XElement("RichBox",
                  new XElement("Texto", rtbEditor.Text),
                  new XElement("Fuente",
                  new XAttribute("Nombre", rtbEditor.Font.Name),
                  new XAttribute("Tamaño", rtbEditor.Font.Size),
                  new XAttribute("Estilo", rtbEditor.Font.Style)
                  ),
                  new XElement("Colores",
                  new XAttribute("Color", rtbEditor.ForeColor.ToArgb()),
                  new XAttribute("Fondo", rtbEditor.BackColor.ToArgb())
                  )
                  );

            root.Save(ruta);
            

        }

        private void rtbEditor_TextChanged(object sender, EventArgs e)
        {
            texto = rtbEditor.Text;
            string[] palabras = texto.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            ttsEditor.Text = palabras.Length.ToString() + "palabras";
        }

        private void fuenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fdEditor.ShowDialog() == DialogResult.OK)
            {
                rtbEditor.Font = fdEditor.Font;
            }
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (cldEditor.ShowDialog() == DialogResult.OK)
            {
                rtbEditor.ForeColor = cldEditor.Color;
            }
        }

        private void ttsEditor_Click(object sender, EventArgs e)
        {
            string[] palabras = texto.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            string[] parrafos = texto.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            MessageBox.Show("Estadisticas:\n\nPalabras: "
                + palabras.Length.ToString()
                + "\nLetras: " + texto.Length.ToString()
                + "\nParrafos: "
                + parrafos.Length.ToString(), "Contador de Palabras");
        }
    }
}
