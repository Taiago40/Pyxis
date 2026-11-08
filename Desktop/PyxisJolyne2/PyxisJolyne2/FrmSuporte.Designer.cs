namespace PyxisJolyne2
{
    partial class FrmSuporte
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.flpConversas = new System.Windows.Forms.FlowLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlConversa = new System.Windows.Forms.Panel();
            this.lblUltMsg = new System.Windows.Forms.Label();
            this.lblNomeCliente = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.timerConversas = new System.Windows.Forms.Timer(this.components);
            this.flpConversas.SuspendLayout();
            this.pnlConversa.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Snow;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(51, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(1205, 92);
            this.label1.TabIndex = 0;
            this.label1.Text = "Suporte ao cliente";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpConversas
            // 
            this.flpConversas.AutoScroll = true;
            this.flpConversas.Controls.Add(this.label2);
            this.flpConversas.Controls.Add(this.pnlConversa);
            this.flpConversas.Controls.Add(this.panel1);
            this.flpConversas.Controls.Add(this.panel2);
            this.flpConversas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpConversas.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpConversas.Location = new System.Drawing.Point(0, 92);
            this.flpConversas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.flpConversas.Name = "flpConversas";
            this.flpConversas.Padding = new System.Windows.Forms.Padding(5);
            this.flpConversas.Size = new System.Drawing.Size(1205, 746);
            this.flpConversas.TabIndex = 1;
            this.flpConversas.WrapContents = false;
            this.flpConversas.SizeChanged += new System.EventHandler(this.flpConversas_SizeChanged);
            this.flpConversas.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Snow;
            this.label2.Location = new System.Drawing.Point(8, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(1041, 54);
            this.label2.TabIndex = 2;
            this.label2.Text = "Chats em andamento";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlConversa
            // 
            this.pnlConversa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlConversa.Controls.Add(this.lblUltMsg);
            this.pnlConversa.Controls.Add(this.lblNomeCliente);
            this.pnlConversa.Location = new System.Drawing.Point(10, 69);
            this.pnlConversa.Margin = new System.Windows.Forms.Padding(5, 10, 5, 10);
            this.pnlConversa.Name = "pnlConversa";
            this.pnlConversa.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.pnlConversa.Size = new System.Drawing.Size(1196, 126);
            this.pnlConversa.TabIndex = 1;
            this.pnlConversa.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlConversa_Paint);
            // 
            // lblUltMsg
            // 
            this.lblUltMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUltMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblUltMsg.Location = new System.Drawing.Point(21, 62);
            this.lblUltMsg.Name = "lblUltMsg";
            this.lblUltMsg.Size = new System.Drawing.Size(499, 41);
            this.lblUltMsg.TabIndex = 4;
            this.lblUltMsg.Text = "descrição";
            this.lblUltMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUltMsg.Click += new System.EventHandler(this.lblUltMsg_Click);
            // 
            // lblNomeCliente
            // 
            this.lblNomeCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblNomeCliente.Location = new System.Drawing.Point(13, 10);
            this.lblNomeCliente.Name = "lblNomeCliente";
            this.lblNomeCliente.Size = new System.Drawing.Size(1041, 41);
            this.lblNomeCliente.TabIndex = 3;
            this.lblNomeCliente.Text = "Painel de Conversa";
            this.lblNomeCliente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNomeCliente.Click += new System.EventHandler(this.label3_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(10, 215);
            this.panel1.Margin = new System.Windows.Forms.Padding(5, 10, 5, 10);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.panel1.Size = new System.Drawing.Size(1196, 126);
            this.panel1.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.label3.Location = new System.Drawing.Point(21, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(1041, 41);
            this.label3.TabIndex = 4;
            this.label3.Text = "descrição";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.label4.Location = new System.Drawing.Point(13, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(1041, 41);
            this.label4.TabIndex = 3;
            this.label4.Text = "Painel de Conversa";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Location = new System.Drawing.Point(10, 361);
            this.panel2.Margin = new System.Windows.Forms.Padding(5, 10, 5, 10);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.panel2.Size = new System.Drawing.Size(1196, 126);
            this.panel2.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.label5.Location = new System.Drawing.Point(21, 62);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(1041, 41);
            this.label5.TabIndex = 4;
            this.label5.Text = "descrição";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.label6.Location = new System.Drawing.Point(13, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(1041, 41);
            this.label6.TabIndex = 3;
            this.label6.Text = "Painel de Conversa";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timerConversas
            // 
            this.timerConversas.Tick += new System.EventHandler(this.timerConversas_Tick);
            // 
            // FrmSuporte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(14)))), ((int)(((byte)(38)))));
            this.ClientSize = new System.Drawing.Size(1205, 838);
            this.Controls.Add(this.flpConversas);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmSuporte";
            this.Text = "FrmSuporte";
            this.Load += new System.EventHandler(this.FrmSuporte_Load);
            this.flpConversas.ResumeLayout(false);
            this.pnlConversa.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flpConversas;
        private System.Windows.Forms.Panel pnlConversa;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblNomeCliente;
        private System.Windows.Forms.Label lblUltMsg;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Timer timerConversas;
    }
}