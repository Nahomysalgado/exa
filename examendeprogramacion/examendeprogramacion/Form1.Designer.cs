namespace examendeprogramacion
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbTiposTour = new System.Windows.Forms.ComboBox();
            this.lblvisitas = new System.Windows.Forms.Label();
            this.lbltour = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.listBox = new System.Windows.Forms.ListBox();
            this.ListBoxTour = new System.Windows.Forms.ListBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.DtmFecha = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbTiposTour
            // 
            this.cmbTiposTour.FormattingEnabled = true;
            this.cmbTiposTour.Location = new System.Drawing.Point(258, 63);
            this.cmbTiposTour.Name = "cmbTiposTour";
            this.cmbTiposTour.Size = new System.Drawing.Size(124, 21);
            this.cmbTiposTour.TabIndex = 0;
            this.cmbTiposTour.SelectedIndexChanged += new System.EventHandler(this.cmbTiposTour_SelectedIndexChanged);
            // 
            // lblvisitas
            // 
            this.lblvisitas.AutoSize = true;
            this.lblvisitas.Location = new System.Drawing.Point(164, 37);
            this.lblvisitas.Name = "lblvisitas";
            this.lblvisitas.Size = new System.Drawing.Size(142, 13);
            this.lblvisitas.TabIndex = 1;
            this.lblvisitas.Text = "Registro de Visitas Túristicas";
            // 
            // lbltour
            // 
            this.lbltour.AutoSize = true;
            this.lbltour.Location = new System.Drawing.Point(163, 66);
            this.lbltour.Name = "lbltour";
            this.lbltour.Size = new System.Drawing.Size(67, 13);
            this.lbltour.TabIndex = 2;
            this.lbltour.Text = "Tipo de tour:";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(164, 114);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(82, 13);
            this.lblFecha.TabIndex = 3;
            this.lblFecha.Text = "Fecha de visita:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(464, 209);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Fecha de visita:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // listBox
            // 
            this.listBox.FormattingEnabled = true;
            this.listBox.Location = new System.Drawing.Point(155, 237);
            this.listBox.Name = "listBox";
            this.listBox.Size = new System.Drawing.Size(160, 95);
            this.listBox.TabIndex = 7;
            this.listBox.SelectedIndexChanged += new System.EventHandler(this.listBox_SelectedIndexChanged);
            // 
            // ListBoxTour
            // 
            this.ListBoxTour.FormattingEnabled = true;
            this.ListBoxTour.Location = new System.Drawing.Point(416, 237);
            this.ListBoxTour.Name = "ListBoxTour";
            this.ListBoxTour.Size = new System.Drawing.Size(185, 95);
            this.ListBoxTour.TabIndex = 8;
            this.ListBoxTour.SelectedIndexChanged += new System.EventHandler(this.ListBoxTour_SelectedIndexChanged);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrar.Location = new System.Drawing.Point(229, 366);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(209, 41);
            this.btnRegistrar.TabIndex = 9;
            this.btnRegistrar.Text = "Registrar Visita";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // DtmFecha
            // 
            this.DtmFecha.Location = new System.Drawing.Point(155, 130);
            this.DtmFecha.Name = "DtmFecha";
            this.DtmFecha.Size = new System.Drawing.Size(176, 20);
            this.DtmFecha.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(164, 209);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Visitas:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::examendeprogramacion.Properties.Resources.tour_extremo1;
            this.pictureBox1.Location = new System.Drawing.Point(445, 99);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(129, 107);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.DtmFecha);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.ListBoxTour);
            this.Controls.Add(this.listBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.lbltour);
            this.Controls.Add(this.lblvisitas);
            this.Controls.Add(this.cmbTiposTour);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbTiposTour;
        private System.Windows.Forms.Label lblvisitas;
        private System.Windows.Forms.Label lbltour;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox listBox;
        private System.Windows.Forms.ListBox ListBoxTour;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.DateTimePicker DtmFecha;
        private System.Windows.Forms.Label label2;
    }
}

