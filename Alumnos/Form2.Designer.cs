
namespace Alumnos
{
    partial class Form2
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
            this.flowPanelAlumnos = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flowPanelAlumnos
            // 
            this.flowPanelAlumnos.AutoScroll = true;
            this.flowPanelAlumnos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowPanelAlumnos.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowPanelAlumnos.Location = new System.Drawing.Point(0, 0);
            this.flowPanelAlumnos.Name = "flowPanelAlumnos";
            this.flowPanelAlumnos.Size = new System.Drawing.Size(800, 450);
            this.flowPanelAlumnos.TabIndex = 0;
            this.flowPanelAlumnos.WrapContents = false;
            
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.flowPanelAlumnos);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowPanelAlumnos;
    }
}