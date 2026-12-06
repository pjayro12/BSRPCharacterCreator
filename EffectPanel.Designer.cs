namespace BSRPCharacterCreator
{
    partial class EffectPanel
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.effectTypeField = new System.Windows.Forms.ComboBox();
            this.label45 = new System.Windows.Forms.Label();
            this.deleteEffectButton = new System.Windows.Forms.Button();
            this.effectIntensityField = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.effectIntensityField)).BeginInit();
            this.SuspendLayout();
            // 
            // effectTypeField
            // 
            this.effectTypeField.FormattingEnabled = true;
            this.effectTypeField.Location = new System.Drawing.Point(86, 13);
            this.effectTypeField.Margin = new System.Windows.Forms.Padding(4);
            this.effectTypeField.Name = "effectTypeField";
            this.effectTypeField.Size = new System.Drawing.Size(211, 24);
            this.effectTypeField.TabIndex = 157;
            this.effectTypeField.Text = "None";
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.BackColor = System.Drawing.SystemColors.ControlDark;
            this.label45.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label45.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label45.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.label45.Location = new System.Drawing.Point(7, 16);
            this.label45.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(75, 16);
            this.label45.TabIndex = 158;
            this.label45.Text = "Effect Type";
            // 
            // deleteEffectButton
            // 
            this.deleteEffectButton.BackColor = System.Drawing.SystemColors.Control;
            this.deleteEffectButton.ForeColor = System.Drawing.SystemColors.InfoText;
            this.deleteEffectButton.Location = new System.Drawing.Point(73, 87);
            this.deleteEffectButton.Margin = new System.Windows.Forms.Padding(4);
            this.deleteEffectButton.Name = "deleteEffectButton";
            this.deleteEffectButton.Size = new System.Drawing.Size(167, 28);
            this.deleteEffectButton.TabIndex = 164;
            this.deleteEffectButton.Text = "Delete Effect";
            this.deleteEffectButton.UseVisualStyleBackColor = false;
            this.deleteEffectButton.Click += new System.EventHandler(this.deleteEffectButton_Click);
            // 
            // effectIntensityField
            // 
            this.effectIntensityField.Location = new System.Drawing.Point(106, 45);
            this.effectIntensityField.Margin = new System.Windows.Forms.Padding(4);
            this.effectIntensityField.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.effectIntensityField.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.effectIntensityField.Name = "effectIntensityField";
            this.effectIntensityField.Size = new System.Drawing.Size(191, 22);
            this.effectIntensityField.TabIndex = 165;
            this.effectIntensityField.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.label1.Location = new System.Drawing.Point(7, 47);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 16);
            this.label1.TabIndex = 166;
            this.label1.Text = "Effect Intensity";
            // 
            // EffectPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.effectIntensityField);
            this.Controls.Add(this.deleteEffectButton);
            this.Controls.Add(this.effectTypeField);
            this.Controls.Add(this.label45);
            this.Name = "EffectPanel";
            this.Size = new System.Drawing.Size(320, 119);
            ((System.ComponentModel.ISupportInitialize)(this.effectIntensityField)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox effectTypeField;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.Button deleteEffectButton;
        private System.Windows.Forms.NumericUpDown effectIntensityField;
        private System.Windows.Forms.Label label1;
    }
}
