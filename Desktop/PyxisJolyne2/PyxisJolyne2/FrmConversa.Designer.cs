namespace PyxisJolyne2
{
    partial class FrmConversa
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
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblNomeCliente = new System.Windows.Forms.Label();
            this.flpMensagens = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlEnviar = new System.Windows.Forms.Panel();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.txtMensagem = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnlTopo.SuspendLayout();
            this.pnlEnviar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnlTopo.Controls.Add(this.lblNomeCliente);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1205, 76);
            this.pnlTopo.TabIndex = 0;
            // 
            // lblNomeCliente
            // 
            this.lblNomeCliente.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNomeCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeCliente.ForeColor = System.Drawing.Color.White;
            this.lblNomeCliente.Location = new System.Drawing.Point(0, 0);
            this.lblNomeCliente.Name = "lblNomeCliente";
            this.lblNomeCliente.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblNomeCliente.Size = new System.Drawing.Size(1205, 74);
            this.lblNomeCliente.TabIndex = 0;
            this.lblNomeCliente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpMensagens
            // 
            this.flpMensagens.AutoScroll = true;
            this.flpMensagens.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMensagens.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMensagens.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.flpMensagens.Location = new System.Drawing.Point(0, 76);
            this.flpMensagens.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.flpMensagens.Name = "flpMensagens";
            this.flpMensagens.Size = new System.Drawing.Size(1205, 659);
            this.flpMensagens.TabIndex = 1;
            this.flpMensagens.WrapContents = false;
            this.flpMensagens.Paint += new System.Windows.Forms.PaintEventHandler(this.flpMensagens_Paint);
            // 
            // pnlEnviar
            // 
            this.pnlEnviar.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnlEnviar.Controls.Add(this.btnEnviar);
            this.pnlEnviar.Controls.Add(this.txtMensagem);
            this.pnlEnviar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlEnviar.Location = new System.Drawing.Point(0, 735);
            this.pnlEnviar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlEnviar.Name = "pnlEnviar";
            this.pnlEnviar.Size = new System.Drawing.Size(1205, 103);
            this.pnlEnviar.TabIndex = 2;
            // 
            // btnEnviar
            // 
            this.btnEnviar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEnviar.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnEnviar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnviar.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnEnviar.Location = new System.Drawing.Point(1079, 31);
            this.btnEnviar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(96, 39);
            this.btnEnviar.TabIndex = 1;
            this.btnEnviar.Text = "Enviar";
            this.btnEnviar.UseVisualStyleBackColor = false;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // txtMensagem
            // 
            this.txtMensagem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMensagem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(47)))));
            this.txtMensagem.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMensagem.Location = new System.Drawing.Point(29, 34);
            this.txtMensagem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMensagem.Name = "txtMensagem";
            this.txtMensagem.Size = new System.Drawing.Size(1025, 34);
            this.txtMensagem.TabIndex = 0;
            // 
            // timer1
            // 
            this.timer1.Interval = 2000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // FrmConversa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(14)))), ((int)(((byte)(38)))));
            this.ClientSize = new System.Drawing.Size(1205, 838);
            this.Controls.Add(this.flpMensagens);
            this.Controls.Add(this.pnlEnviar);
            this.Controls.Add(this.pnlTopo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FrmConversa";
            this.pnlTopo.ResumeLayout(false);
            this.pnlEnviar.ResumeLayout(false);
            this.pnlEnviar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.FlowLayoutPanel flpMensagens;
        private System.Windows.Forms.Panel pnlEnviar;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.TextBox txtMensagem;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblNomeCliente;
    }
}