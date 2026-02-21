namespace XML
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private System.Windows.Forms.FlowLayoutPanel panelButtons;
        private System.Windows.Forms.Button btnCreateXml;
        private System.Windows.Forms.Button btnReadXmlDoc;
        private System.Windows.Forms.Button btnReadLinq;
        private System.Windows.Forms.Button btnXmlReaderWriter;
        private System.Windows.Forms.Button btnSerialize;
        private System.Windows.Forms.Button btnDeserialize;
        private System.Windows.Forms.Button btnDataSet;
        private System.Windows.Forms.Button btnValidate;
        private System.Windows.Forms.Button btnTransform;
        private System.Windows.Forms.Button btnXPath;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;

        private void InitializeComponent()
        {
            this.panelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCreateXml = new System.Windows.Forms.Button();
            this.btnReadXmlDoc = new System.Windows.Forms.Button();
            this.btnReadLinq = new System.Windows.Forms.Button();
            this.btnXmlReaderWriter = new System.Windows.Forms.Button();
            this.btnSerialize = new System.Windows.Forms.Button();
            this.btnDeserialize = new System.Windows.Forms.Button();
            this.btnDataSet = new System.Windows.Forms.Button();
            this.btnValidate = new System.Windows.Forms.Button();
            this.btnTransform = new System.Windows.Forms.Button();
            this.btnXPath = new System.Windows.Forms.Button();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.SuspendLayout();
            // 
            // panelButtons
            // 
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelButtons.Width = 220;
            this.panelButtons.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.panelButtons.Padding = new System.Windows.Forms.Padding(8);
            this.panelButtons.AutoScroll = true;
            // 
            // btnCreateXml
            // 
            this.btnCreateXml.Text = "Crear XML";
            this.btnCreateXml.Width = 200;
            this.btnCreateXml.Height = 30;
            this.btnCreateXml.Click += new System.EventHandler(this.btnCreateXml_Click);
            // 
            // btnReadXmlDoc
            // 
            this.btnReadXmlDoc.Text = "Leer (XmlDocument)";
            this.btnReadXmlDoc.Width = 200;
            this.btnReadXmlDoc.Height = 30;
            this.btnReadXmlDoc.Click += new System.EventHandler(this.btnReadXmlDoc_Click);
            // 
            // btnReadLinq
            // 
            this.btnReadLinq.Text = "Leer (LINQ to XML)";
            this.btnReadLinq.Width = 200;
            this.btnReadLinq.Height = 30;
            this.btnReadLinq.Click += new System.EventHandler(this.btnReadLinq_Click);
            // 
            // btnXmlReaderWriter
            // 
            this.btnXmlReaderWriter.Text = "XmlReader / XmlWriter";
            this.btnXmlReaderWriter.Width = 200;
            this.btnXmlReaderWriter.Height = 30;
            this.btnXmlReaderWriter.Click += new System.EventHandler(this.btnXmlReaderWriter_Click);
            // 
            // btnSerialize
            // 
            this.btnSerialize.Text = "Serializar";
            this.btnSerialize.Width = 200;
            this.btnSerialize.Height = 30;
            this.btnSerialize.Click += new System.EventHandler(this.btnSerialize_Click);
            // 
            // btnDeserialize
            // 
            this.btnDeserialize.Text = "Deserializar";
            this.btnDeserialize.Width = 200;
            this.btnDeserialize.Height = 30;
            this.btnDeserialize.Click += new System.EventHandler(this.btnDeserialize_Click);
            // 
            // btnDataSet
            // 
            this.btnDataSet.Text = "DataSet Read/Write";
            this.btnDataSet.Width = 200;
            this.btnDataSet.Height = 30;
            this.btnDataSet.Click += new System.EventHandler(this.btnDataSet_Click);
            // 
            // btnValidate
            // 
            this.btnValidate.Text = "Validar (XSD)";
            this.btnValidate.Width = 200;
            this.btnValidate.Height = 30;
            this.btnValidate.Click += new System.EventHandler(this.btnValidate_Click);
            // 
            // btnTransform
            // 
            this.btnTransform.Text = "Transformar (XSLT)";
            this.btnTransform.Width = 200;
            this.btnTransform.Height = 30;
            this.btnTransform.Click += new System.EventHandler(this.btnTransform_Click);
            // 
            // btnXPath
            // 
            this.btnXPath.Text = "Consulta XPath";
            this.btnXPath.Width = 200;
            this.btnXPath.Height = 30;
            this.btnXPath.Click += new System.EventHandler(this.btnXPath_Click);
            // 
            // btnClearLog
            // 
            this.btnClearLog.Text = "Limpiar";
            this.btnClearLog.Width = 200;
            this.btnClearLog.Height = 30;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            // 
            // txtLog
            // 
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLog.Multiline = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtLog.ReadOnly = true;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            // 
            // openFileDialog1 / saveFileDialog1
            // 
            this.openFileDialog1.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
            this.saveFileDialog1.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
            // 
            // add controls
            // 
            this.panelButtons.Controls.Add(this.btnCreateXml);
            this.panelButtons.Controls.Add(this.btnReadXmlDoc);
            this.panelButtons.Controls.Add(this.btnReadLinq);
            this.panelButtons.Controls.Add(this.btnXmlReaderWriter);
            this.panelButtons.Controls.Add(this.btnSerialize);
            this.panelButtons.Controls.Add(this.btnDeserialize);
            this.panelButtons.Controls.Add(this.btnDataSet);
            this.panelButtons.Controls.Add(this.btnValidate);
            this.panelButtons.Controls.Add(this.btnTransform);
            this.panelButtons.Controls.Add(this.btnXPath);
            this.panelButtons.Controls.Add(this.btnClearLog);

            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.panelButtons);

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Name = "Form1";
            this.Text = "XML Processing Examples";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}
