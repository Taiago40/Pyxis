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
            this.flpMensagens = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlEnviar = new System.Windows.Forms.Panel();
            this.txtMensagem = new System.Windows.Forms.TextBox();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnlEnviar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1205, 76);
            this.pnlTopo.TabIndex = 0;
            // 
            // flpMensagens
            // 
            this.flpMensagens.AutoScroll = true;
            this.flpMensagens.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMensagens.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMensagens.Location = new System.Drawing.Point(0, 76);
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
            this.pnlEnviar.Name = "pnlEnviar";
            this.pnlEnviar.Size = new System.Drawing.Size(1205, 103);
            this.pnlEnviar.TabIndex = 2;
            // 
            // txtMensagem
            // 
            this.txtMensagem.Location = new System.Drawing.Point(44, 42);
            this.txtMensagem.Name = "txtMensagem";
            this.txtMensagem.Size = new System.Drawing.Size(946, 22);
            this.txtMensagem.TabIndex = 0;
            // 
            // btnEnviar
            // 
            this.btnEnviar.Location = new System.Drawing.Point(1096, 41);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(75, 23);
            this.btnEnviar.TabIndex = 1;
            this.btnEnviar.Text = "button1";
            this.btnEnviar.UseVisualStyleBackColor = true;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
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
            this.Name = "FrmConversa";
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
    }
}