namespace CyberChatbotGUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtChatDisplay;
        private System.Windows.Forms.TextBox txtUserInput;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Label lblSentiment;
        private System.Windows.Forms.Label lblAsciiArt;

        private void InitializeComponent()
        {
            this.txtChatDisplay = new System.Windows.Forms.TextBox();
            this.txtUserInput = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.lblSentiment = new System.Windows.Forms.Label();
            this.lblAsciiArt = new System.Windows.Forms.Label();
            this.SuspendLayout();
            
            // Form settings - Task 1: User friendly design + colors + spacing
            this.BackColor = Color.FromArgb(240, 248, 255);
            this.ClientSize = new System.Drawing.Size(600, 700);
            this.Text = "Cybersecurity Awareness Chatbot";
            this.StartPosition = FormStartPosition.CenterScreen;

            // ASCII Art Label
            this.lblAsciiArt.Location = new System.Drawing.Point(20, 10);
            this.lblAsciiArt.Size = new System.Drawing.Size(560, 100);
            this.lblAsciiArt.TextAlign = ContentAlignment.MiddleCenter;

            // Chat Display
            this.txtChatDisplay.Location = new System.Drawing.Point(20, 120);
            this.txtChatDisplay.Multiline = true;
            this.txtChatDisplay.ReadOnly = true;
            this.txtChatDisplay.ScrollBars = ScrollBars.Vertical;
            this.txtChatDisplay.Size = new System.Drawing.Size(560, 400);
            this.txtChatDisplay.Font = new Font("Segoe UI", 10);
            this.txtChatDisplay.BackColor = Color.White;

            // Sentiment Label
            this.lblSentiment.Location = new System.Drawing.Point(20, 530);
            this.lblSentiment.Size = new System.Drawing.Size(200, 20);
            this.lblSentiment.Text = "Mood: neutral";
            this.lblSentiment.ForeColor = Color.Gray;

            // User Input
            this.txtUserInput.Location = new System.Drawing.Point(20, 560);
            this.txtUserInput.Size = new System.Drawing.Size(460, 30);
            this.txtUserInput.Font = new Font("Segoe UI", 11);
            this.txtUserInput.KeyDown += new KeyEventHandler(this.txtUserInput_KeyDown);

            // Send Button
            this.btnSend.Location = new System.Drawing.Point(490, 560);
            this.btnSend.Size = new System.Drawing.Size(90, 30);
            this.btnSend.Text = "Send";
            this.btnSend.BackColor = Color.FromArgb(0, 120, 215);
            this.btnSend.ForeColor = Color.White;
            this.btnSend.FlatStyle = FlatStyle.Flat;
            this.btnSend.Click += new EventHandler(this.btnSend_Click);

            this.Controls.Add(this.lblAsciiArt);
            this.Controls.Add(this.txtChatDisplay);
            this.Controls.Add(this.lblSentiment);
            this.Controls.Add(this.txtUserInput);
            this.Controls.Add(this.btnSend);
            this.ResumeLayout(false);
        }
    }
}