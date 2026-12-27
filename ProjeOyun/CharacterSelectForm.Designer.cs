namespace ProjeOyun
{
    partial class CharacterSelectForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(22, 19, 16);
            ClientSize = new Size(1320, 840);
            DoubleBuffered = true;
            Font = new Font("Georgia", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            ForeColor = Color.FromArgb(239, 229, 206);
            MinimumSize = new Size(1160, 780);
            Name = "CharacterSelectForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RPG Arena — Hero Selection";
            ResumeLayout(false);
        }
    }
}
