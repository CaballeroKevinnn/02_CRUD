namespace _02_CRUD.Vistas.Usuarios
{
    partial class frm_lista_usuarios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btn_agregar = new Button();
            dgv_lista_usuarios = new DataGridView();
            label1 = new Label();
            btn_editar = new Button();
            btn_eliminar = new Button();
            btn_salir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_lista_usuarios).BeginInit();
            SuspendLayout();
            // 
            // btn_agregar
            // 
            btn_agregar.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            btn_agregar.Location = new Point(32, 111);
            btn_agregar.Name = "btn_agregar";
            btn_agregar.Size = new Size(104, 39);
            btn_agregar.TabIndex = 0;
            btn_agregar.Text = "Agregar";
            btn_agregar.UseVisualStyleBackColor = true;
            btn_agregar.Click += button1_Click;
            // 
            // dgv_lista_usuarios
            // 
            dgv_lista_usuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_lista_usuarios.Location = new Point(369, 81);
            dgv_lista_usuarios.Name = "dgv_lista_usuarios";
            dgv_lista_usuarios.Size = new Size(240, 325);
            dgv_lista_usuarios.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(32, 9);
            label1.Name = "label1";
            label1.Size = new Size(252, 22);
            label1.TabIndex = 2;
            label1.Text = "Centro de control de usuarios";
            // 
            // btn_editar
            // 
            btn_editar.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            btn_editar.Location = new Point(32, 178);
            btn_editar.Name = "btn_editar";
            btn_editar.Size = new Size(104, 39);
            btn_editar.TabIndex = 3;
            btn_editar.Text = "Editar";
            btn_editar.UseVisualStyleBackColor = true;
            btn_editar.Click += button2_Click;
            // 
            // btn_eliminar
            // 
            btn_eliminar.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            btn_eliminar.Location = new Point(32, 245);
            btn_eliminar.Name = "btn_eliminar";
            btn_eliminar.Size = new Size(104, 39);
            btn_eliminar.TabIndex = 4;
            btn_eliminar.Text = "Eliminar";
            btn_eliminar.UseVisualStyleBackColor = true;
            // 
            // btn_salir
            // 
            btn_salir.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            btn_salir.Location = new Point(32, 309);
            btn_salir.Name = "btn_salir";
            btn_salir.Size = new Size(104, 39);
            btn_salir.TabIndex = 5;
            btn_salir.Text = "Salir";
            btn_salir.UseVisualStyleBackColor = true;
            // 
            // frm_lista_usuarios
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(703, 615);
            Controls.Add(btn_salir);
            Controls.Add(btn_eliminar);
            Controls.Add(btn_editar);
            Controls.Add(label1);
            Controls.Add(dgv_lista_usuarios);
            Controls.Add(btn_agregar);
            Font = new Font("Times New Roman", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5, 4, 5, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frm_lista_usuarios";
            Text = "frm_lista_usuarios";
            ((System.ComponentModel.ISupportInitialize)dgv_lista_usuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_agregar;
        private DataGridView dgv_lista_usuarios;
        private Label label1;
        private Button btn_editar;
        private Button btn_eliminar;
        private Button btn_salir;
    }
}