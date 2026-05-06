namespace lab5678
{
    partial class FormLocomotive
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
            pictureBoxLocomotive = new PictureBox();
            buttonRight = new Button();
            buttonDown = new Button();
            buttonUp = new Button();
            buttonLeft = new Button();
            buttonCheckBorders = new Button();
            buttonCreateLocomotive = new Button();
            comboBoxTarget = new ComboBox();
            buttonCreateElectric = new Button();
            buttonStep = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLocomotive).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxLocomotive
            // 
            pictureBoxLocomotive.Dock = DockStyle.Fill;
            pictureBoxLocomotive.Location = new Point(0, 0);
            pictureBoxLocomotive.Name = "pictureBoxLocomotive";
            pictureBoxLocomotive.Size = new Size(882, 453);
            pictureBoxLocomotive.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxLocomotive.TabIndex = 0;
            pictureBoxLocomotive.TabStop = false;
            // 
            // buttonRight
            // 
            buttonRight.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonRight.BackgroundImage = Properties.Resources.keyboard_right;
            buttonRight.BackgroundImageLayout = ImageLayout.Zoom;
            buttonRight.Location = new Point(840, 411);
            buttonRight.Name = "buttonRight";
            buttonRight.Size = new Size(30, 30);
            buttonRight.TabIndex = 1;
            buttonRight.UseVisualStyleBackColor = true;
            buttonRight.Click += buttonMove_Click;
            // 
            // buttonDown
            // 
            buttonDown.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDown.BackgroundImage = Properties.Resources.keyboard_down;
            buttonDown.BackgroundImageLayout = ImageLayout.Zoom;
            buttonDown.Location = new Point(804, 411);
            buttonDown.Name = "buttonDown";
            buttonDown.Size = new Size(30, 30);
            buttonDown.TabIndex = 2;
            buttonDown.UseVisualStyleBackColor = true;
            buttonDown.Click += buttonMove_Click;
            // 
            // buttonUp
            // 
            buttonUp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonUp.BackgroundImage = Properties.Resources.keyboard_up;
            buttonUp.BackgroundImageLayout = ImageLayout.Zoom;
            buttonUp.Location = new Point(804, 375);
            buttonUp.Name = "buttonUp";
            buttonUp.Size = new Size(30, 30);
            buttonUp.TabIndex = 3;
            buttonUp.UseVisualStyleBackColor = true;
            buttonUp.Click += buttonMove_Click;
            // 
            // buttonLeft
            // 
            buttonLeft.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonLeft.BackgroundImage = Properties.Resources.keyboard_left;
            buttonLeft.BackgroundImageLayout = ImageLayout.Zoom;
            buttonLeft.Location = new Point(768, 411);
            buttonLeft.Name = "buttonLeft";
            buttonLeft.Size = new Size(30, 30);
            buttonLeft.TabIndex = 4;
            buttonLeft.UseVisualStyleBackColor = true;
            buttonLeft.Click += buttonMove_Click;
            // 
            // buttonCheckBorders
            // 
            buttonCheckBorders.Location = new Point(12, 12);
            buttonCheckBorders.Name = "buttonCheckBorders";
            buttonCheckBorders.Size = new Size(168, 29);
            buttonCheckBorders.TabIndex = 5;
            buttonCheckBorders.Text = "Проверка границ";
            buttonCheckBorders.UseVisualStyleBackColor = true;
            buttonCheckBorders.Click += buttonCheckBorders_Click;
            // 
            // buttonCreateLocomotive
            // 
            buttonCreateLocomotive.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCreateLocomotive.Location = new Point(12, 412);
            buttonCreateLocomotive.Name = "buttonCreateLocomotive";
            buttonCreateLocomotive.Size = new Size(168, 29);
            buttonCreateLocomotive.TabIndex = 6;
            buttonCreateLocomotive.Text = "Создать локомотив";
            buttonCreateLocomotive.UseVisualStyleBackColor = true;
            buttonCreateLocomotive.Click += buttonCreateLocomotive_Click;
            // 
            // comboBoxTarget
            // 
            comboBoxTarget.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTarget.FormattingEnabled = true;
            comboBoxTarget.Location = new Point(719, 12);
            comboBoxTarget.Name = "comboBoxTarget";
            comboBoxTarget.Size = new Size(151, 28);
            comboBoxTarget.TabIndex = 7;
            comboBoxTarget.SelectedIndexChanged += comboBoxTarget_SelectedIndexChanged;
            comboBoxTarget.Items.AddRange(new object[] { "К центру", "К правому нижнему краю" });
            // 
            // buttonCreateElectric
            // 
            buttonCreateElectric.Location = new Point(186, 411);
            buttonCreateElectric.Name = "buttonCreateElectric";
            buttonCreateElectric.Size = new Size(168, 29);
            buttonCreateElectric.TabIndex = 8;
            buttonCreateElectric.Text = "Создать электровоз";
            buttonCreateElectric.UseVisualStyleBackColor = true;
            buttonCreateElectric.Click += buttonCreateElectric_Click;
            // 
            // buttonStep
            // 
            buttonStep.Location = new Point(804, 46);
            buttonStep.Name = "buttonStep";
            buttonStep.Size = new Size(66, 29);
            buttonStep.TabIndex = 9;
            buttonStep.Text = "Шаг";
            buttonStep.UseVisualStyleBackColor = true;
            buttonStep.Click += buttonStep_Click;
            // 
            // FormLocomotive
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 453);
            Controls.Add(buttonStep);
            Controls.Add(buttonCreateElectric);
            Controls.Add(comboBoxTarget);
            Controls.Add(buttonCreateLocomotive);
            Controls.Add(buttonCheckBorders);
            Controls.Add(buttonLeft);
            Controls.Add(buttonUp);
            Controls.Add(buttonDown);
            Controls.Add(buttonRight);
            Controls.Add(pictureBoxLocomotive);
            Name = "FormLocomotive";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormLocomotive";
            Click += buttonUp_Click;
            ((System.ComponentModel.ISupportInitialize)pictureBoxLocomotive).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxLocomotive;
        private Button buttonRight;
        private Button buttonDown;
        private Button buttonUp;
        private Button buttonLeft;
        private Button buttonCheckBorders;
        private Button buttonCreateLocomotive;
        private ComboBox comboBoxTarget;
        private Button buttonCreateElectric;
        private Button buttonStep;
    }
}