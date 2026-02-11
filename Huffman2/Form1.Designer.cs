namespace Huffman2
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
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.buttonComprimir = new System.Windows.Forms.Button();
            this.textBoxEntrada = new System.Windows.Forms.TextBox();
            this.dataGridViewFrecuencias = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.textBoxInformacion = new System.Windows.Forms.TextBox();
            this.textBoxParidad = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxBitsdeParidadSalida = new System.Windows.Forms.TextBox();
            this.textBoxCadenaEntrada = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.buttonComprobar = new System.Windows.Forms.Button();
            this.textBoxParidadEntrada = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBoxError = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBoxCadenaParidadEntrada = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.labelError = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFrecuencias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonComprimir
            // 
            this.buttonComprimir.Location = new System.Drawing.Point(12, 76);
            this.buttonComprimir.Name = "buttonComprimir";
            this.buttonComprimir.Size = new System.Drawing.Size(90, 30);
            this.buttonComprimir.TabIndex = 0;
            this.buttonComprimir.Text = "Comprimir";
            this.buttonComprimir.UseVisualStyleBackColor = true;
            this.buttonComprimir.Click += new System.EventHandler(this.buttonComprimir_Click);
            // 
            // textBoxEntrada
            // 
            this.textBoxEntrada.Location = new System.Drawing.Point(12, 27);
            this.textBoxEntrada.Name = "textBoxEntrada";
            this.textBoxEntrada.Size = new System.Drawing.Size(700, 23);
            this.textBoxEntrada.TabIndex = 1;
            // 
            // dataGridViewFrecuencias
            // 
            this.dataGridViewFrecuencias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewFrecuencias.Location = new System.Drawing.Point(299, 76);
            this.dataGridViewFrecuencias.Name = "dataGridViewFrecuencias";
            this.dataGridViewFrecuencias.RowTemplate.Height = 25;
            this.dataGridViewFrecuencias.Size = new System.Drawing.Size(404, 271);
            this.dataGridViewFrecuencias.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 15);
            this.label1.TabIndex = 6;
            this.label1.Text = "Codigos Huffman";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-4, 112);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(297, 235);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // textBoxInformacion
            // 
            this.textBoxInformacion.Location = new System.Drawing.Point(14, 398);
            this.textBoxInformacion.Name = "textBoxInformacion";
            this.textBoxInformacion.Size = new System.Drawing.Size(321, 23);
            this.textBoxInformacion.TabIndex = 8;
            // 
            // textBoxParidad
            // 
            this.textBoxParidad.Location = new System.Drawing.Point(14, 442);
            this.textBoxParidad.Name = "textBoxParidad";
            this.textBoxParidad.ReadOnly = true;
            this.textBoxParidad.Size = new System.Drawing.Size(321, 23);
            this.textBoxParidad.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 378);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 15);
            this.label2.TabIndex = 10;
            this.label2.Text = "Cadena de Informacion";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 424);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(235, 15);
            this.label3.TabIndex = 11;
            this.label3.Text = "Cadena de informacion con bits de paridad";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 513);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(135, 15);
            this.label4.TabIndex = 12;
            this.label4.Text = "Bits de paridad de Salida";
            // 
            // textBoxBitsdeParidadSalida
            // 
            this.textBoxBitsdeParidadSalida.Location = new System.Drawing.Point(14, 531);
            this.textBoxBitsdeParidadSalida.Name = "textBoxBitsdeParidadSalida";
            this.textBoxBitsdeParidadSalida.ReadOnly = true;
            this.textBoxBitsdeParidadSalida.Size = new System.Drawing.Size(161, 23);
            this.textBoxBitsdeParidadSalida.TabIndex = 13;
            // 
            // textBoxCadenaEntrada
            // 
            this.textBoxCadenaEntrada.Location = new System.Drawing.Point(420, 398);
            this.textBoxCadenaEntrada.Name = "textBoxCadenaEntrada";
            this.textBoxCadenaEntrada.Size = new System.Drawing.Size(292, 23);
            this.textBoxCadenaEntrada.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(420, 380);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(106, 15);
            this.label5.TabIndex = 14;
            this.label5.Text = "Cadena de Entrada";
            // 
            // buttonComprobar
            // 
            this.buttonComprobar.Location = new System.Drawing.Point(611, 511);
            this.buttonComprobar.Name = "buttonComprobar";
            this.buttonComprobar.Size = new System.Drawing.Size(142, 43);
            this.buttonComprobar.TabIndex = 16;
            this.buttonComprobar.Text = "Comprobar Error";
            this.buttonComprobar.UseVisualStyleBackColor = true;
            this.buttonComprobar.Click += new System.EventHandler(this.buttonComprobar_Click);
            // 
            // textBoxParidadEntrada
            // 
            this.textBoxParidadEntrada.Location = new System.Drawing.Point(202, 531);
            this.textBoxParidadEntrada.Name = "textBoxParidadEntrada";
            this.textBoxParidadEntrada.ReadOnly = true;
            this.textBoxParidadEntrada.Size = new System.Drawing.Size(161, 23);
            this.textBoxParidadEntrada.TabIndex = 18;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(202, 513);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(144, 15);
            this.label6.TabIndex = 17;
            this.label6.Text = "Bits de paridad de Entrada";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(370, 513);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(90, 15);
            this.label7.TabIndex = 19;
            this.label7.Text = "Codigo de Error";
            // 
            // textBoxError
            // 
            this.textBoxError.Location = new System.Drawing.Point(370, 531);
            this.textBoxError.Name = "textBoxError";
            this.textBoxError.ReadOnly = true;
            this.textBoxError.Size = new System.Drawing.Size(161, 23);
            this.textBoxError.TabIndex = 20;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(420, 424);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(235, 15);
            this.label8.TabIndex = 22;
            this.label8.Text = "Cadena de informacion con bits de paridad";
            // 
            // textBoxCadenaParidadEntrada
            // 
            this.textBoxCadenaParidadEntrada.Location = new System.Drawing.Point(420, 442);
            this.textBoxCadenaParidadEntrada.Name = "textBoxCadenaParidadEntrada";
            this.textBoxCadenaParidadEntrada.ReadOnly = true;
            this.textBoxCadenaParidadEntrada.Size = new System.Drawing.Size(321, 23);
            this.textBoxCadenaParidadEntrada.TabIndex = 21;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(537, 511);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(49, 15);
            this.label9.TabIndex = 23;
            this.label9.Text = "Bit Error";
            // 
            // labelError
            // 
            this.labelError.AutoSize = true;
            this.labelError.Location = new System.Drawing.Point(549, 534);
            this.labelError.Name = "labelError";
            this.labelError.Size = new System.Drawing.Size(17, 15);
            this.labelError.TabIndex = 24;
            this.labelError.Text = "--";
            this.labelError.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(794, 584);
            this.Controls.Add(this.labelError);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.textBoxCadenaParidadEntrada);
            this.Controls.Add(this.textBoxError);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBoxParidadEntrada);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.buttonComprobar);
            this.Controls.Add(this.textBoxCadenaEntrada);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBoxBitsdeParidadSalida);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxParidad);
            this.Controls.Add(this.textBoxInformacion);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridViewFrecuencias);
            this.Controls.Add(this.textBoxEntrada);
            this.Controls.Add(this.buttonComprimir);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFrecuencias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button buttonComprimir;
        private TextBox textBoxEntrada;
        private DataGridView dataGridViewFrecuencias;
        private Label label1;
        private PictureBox pictureBox1;
        private TextBox textBoxInformacion;
        private TextBox textBoxParidad;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBoxBitsdeParidadSalida;
        private TextBox textBoxCadenaEntrada;
        private Label label5;
        private Button buttonComprobar;
        private TextBox textBoxParidadEntrada;
        private Label label6;
        private Label label7;
        private TextBox textBoxError;
        private Label label8;
        private TextBox textBoxCadenaParidadEntrada;
        private Label label9;
        private Label labelError;
    }
}