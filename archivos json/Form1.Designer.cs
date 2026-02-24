namespace archivos_json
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
            dataGridView1 = new DataGridView();
            txtboxbuscar = new TextBox();
            txtboxmontopagado = new TextBox();
            txtboxfecha = new TextBox();
            txtboxformapago = new TextBox();
            txtboxMoneda = new TextBox();
            txtboxmonto = new TextBox();
            txtboxRFC = new TextBox();
            txtbodID = new TextBox();
            btnCrearjson = new Button();
            btnAgregar = new Button();
            brnCargarjson = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(353, 184);
            dataGridView1.TabIndex = 0;
            // 
            // txtboxbuscar
            // 
            txtboxbuscar.Location = new Point(643, 74);
            txtboxbuscar.Name = "txtboxbuscar";
            txtboxbuscar.Size = new Size(100, 23);
            txtboxbuscar.TabIndex = 1;
            // 
            // txtboxmontopagado
            // 
            txtboxmontopagado.Location = new Point(643, 28);
            txtboxmontopagado.Name = "txtboxmontopagado";
            txtboxmontopagado.Size = new Size(100, 23);
            txtboxmontopagado.TabIndex = 2;
            // 
            // txtboxfecha
            // 
            txtboxfecha.Location = new Point(391, 28);
            txtboxfecha.Name = "txtboxfecha";
            txtboxfecha.Size = new Size(100, 23);
            txtboxfecha.TabIndex = 3;
            // 
            // txtboxformapago
            // 
            txtboxformapago.Location = new Point(391, 63);
            txtboxformapago.Name = "txtboxformapago";
            txtboxformapago.Size = new Size(100, 23);
            txtboxformapago.TabIndex = 4;
            // 
            // txtboxMoneda
            // 
            txtboxMoneda.Location = new Point(391, 105);
            txtboxMoneda.Name = "txtboxMoneda";
            txtboxMoneda.Size = new Size(100, 23);
            txtboxMoneda.TabIndex = 5;
            // 
            // txtboxmonto
            // 
            txtboxmonto.Location = new Point(391, 146);
            txtboxmonto.Name = "txtboxmonto";
            txtboxmonto.Size = new Size(100, 23);
            txtboxmonto.TabIndex = 6;
            // 
            // txtboxRFC
            // 
            txtboxRFC.Location = new Point(391, 185);
            txtboxRFC.Name = "txtboxRFC";
            txtboxRFC.Size = new Size(100, 23);
            txtboxRFC.TabIndex = 7;
            // 
            // txtbodID
            // 
            txtbodID.Location = new Point(391, 225);
            txtbodID.Name = "txtbodID";
            txtbodID.Size = new Size(100, 23);
            txtbodID.TabIndex = 8;
            // 
            // btnCrearjson
            // 
            btnCrearjson.Location = new Point(47, 285);
            btnCrearjson.Name = "btnCrearjson";
            btnCrearjson.Size = new Size(75, 23);
            btnCrearjson.TabIndex = 9;
            btnCrearjson.Text = "Crear";
            btnCrearjson.UseVisualStyleBackColor = true;
            btnCrearjson.Click += new System.EventHandler(this.BtnCrearjson_Click);
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(162, 285);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 10;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // brnCargarjson
            // 
            brnCargarjson.Location = new Point(47, 330);
            brnCargarjson.Name = "brnCargarjson";
            brnCargarjson.Size = new Size(75, 23);
            brnCargarjson.TabIndex = 11;
            brnCargarjson.Text = "Cargar";
            brnCargarjson.UseVisualStyleBackColor = true;
            brnCargarjson.Click += new System.EventHandler(this.brnCargarjson_Click);
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(162, 330);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 23);
            btnEditar.TabIndex = 12;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(277, 330);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(416, 330);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 14;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(497, 36);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 15;
            label1.Text = "Fecha";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(497, 71);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 16;
            label2.Text = "Forma de pago";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(497, 113);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 17;
            label3.Text = "Moneda";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(497, 154);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 18;
            label4.Text = "Monto";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(497, 193);
            label5.Name = "label5";
            label5.Size = new Size(28, 15);
            label5.TabIndex = 19;
            label5.Text = "RFC";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(497, 233);
            label6.Name = "label6";
            label6.Size = new Size(17, 15);
            label6.TabIndex = 20;
            label6.Text = "Id";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(760, 36);
            label7.Name = "label7";
            label7.Size = new Size(86, 15);
            label7.TabIndex = 21;
            label7.Text = "Monto pagado";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(749, 82);
            label8.Name = "label8";
            label8.Size = new Size(42, 15);
            label8.TabIndex = 22;
            label8.Text = "Buscar";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(886, 450);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(brnCargarjson);
            Controls.Add(btnAgregar);
            Controls.Add(btnCrearjson);
            Controls.Add(txtbodID);
            Controls.Add(txtboxRFC);
            Controls.Add(txtboxmonto);
            Controls.Add(txtboxMoneda);
            Controls.Add(txtboxformapago);
            Controls.Add(txtboxfecha);
            Controls.Add(txtboxmontopagado);
            Controls.Add(txtboxbuscar);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void brnCargarjson_Click(object sender, EventArgs e)
        {
            // Reutiliza el manejador existente que ya implementa la lógica de carga
            btnCargarJSON_Click(sender, e);
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox txtboxbuscar;
        private TextBox txtboxmontopagado;
        private TextBox txtboxfecha;
        private TextBox txtboxformapago;
        private TextBox txtboxMoneda;
        private TextBox txtboxmonto;
        private TextBox txtboxRFC;
        private TextBox txtbodID;
        private Button btnCrearjson;
        private Button btnAgregar;
        private Button brnCargarjson;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnBuscar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        
    }
}
