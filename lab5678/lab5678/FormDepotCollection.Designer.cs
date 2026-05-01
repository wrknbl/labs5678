namespace lab5678
{
    partial class FormDepotCollection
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
            pictureBoxDepot = new PictureBox();
            panelControls = new Panel();
            maskedTextBoxNameComapny = new MaskedTextBox();
            listBoxDepots = new ListBox();
            buttonDeleteDepot = new Button();
            buttonAddDepot = new Button();
            radioButtonLinkedList = new RadioButton();
            radioButtonList = new RadioButton();
            radioButtonMassive = new RadioButton();
            textBoxDepotName = new TextBox();
            maskedTextBoxPosition = new MaskedTextBox();
            buttonRefresh = new Button();
            buttonSendToTest = new Button();
            buttonRemoveLocomotive = new Button();
            buttonAddElectricLocomotive = new Button();
            buttonAddLocomotive = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDepot).BeginInit();
            panelControls.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBoxDepot
            // 
            pictureBoxDepot.Dock = DockStyle.Fill;
            pictureBoxDepot.Location = new Point(0, 0);
            pictureBoxDepot.Name = "pictureBoxDepot";
            pictureBoxDepot.Size = new Size(807, 626);
            pictureBoxDepot.TabIndex = 0;
            pictureBoxDepot.TabStop = false;
            // 
            // panelControls
            // 
            panelControls.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelControls.BorderStyle = BorderStyle.FixedSingle;
            panelControls.Controls.Add(maskedTextBoxNameComapny);
            panelControls.Controls.Add(listBoxDepots);
            panelControls.Controls.Add(buttonDeleteDepot);
            panelControls.Controls.Add(buttonAddDepot);
            panelControls.Controls.Add(radioButtonLinkedList);
            panelControls.Controls.Add(radioButtonList);
            panelControls.Controls.Add(radioButtonMassive);
            panelControls.Controls.Add(textBoxDepotName);
            panelControls.Controls.Add(maskedTextBoxPosition);
            panelControls.Controls.Add(buttonRefresh);
            panelControls.Controls.Add(buttonSendToTest);
            panelControls.Controls.Add(buttonRemoveLocomotive);
            panelControls.Controls.Add(buttonAddElectricLocomotive);
            panelControls.Controls.Add(buttonAddLocomotive);
            panelControls.Location = new Point(636, 0);
            panelControls.Name = "panelControls";
            panelControls.Size = new Size(171, 626);
            panelControls.TabIndex = 1;
            panelControls.Tag = "Инструменты";
            // 
            // maskedTextBoxNameComapny
            // 
            maskedTextBoxNameComapny.BackColor = SystemColors.Control;
            maskedTextBoxNameComapny.BorderStyle = BorderStyle.None;
            maskedTextBoxNameComapny.Location = new Point(3, 3);
            maskedTextBoxNameComapny.Name = "maskedTextBoxNameComapny";
            maskedTextBoxNameComapny.Size = new Size(160, 20);
            maskedTextBoxNameComapny.TabIndex = 13;
            maskedTextBoxNameComapny.Text = "Название компании:";
            maskedTextBoxNameComapny.TextAlign = HorizontalAlignment.Center;
            // 
            // listBoxDepots
            // 
            listBoxDepots.FormattingEnabled = true;
            listBoxDepots.Location = new Point(3, 154);
            listBoxDepots.Name = "listBoxDepots";
            listBoxDepots.Size = new Size(160, 104);
            listBoxDepots.TabIndex = 12;
            listBoxDepots.Click += ListBoxDepots_SelectedIndexChanged;
            // 
            // buttonDeleteDepot
            // 
            buttonDeleteDepot.Location = new Point(3, 264);
            buttonDeleteDepot.Name = "buttonDeleteDepot";
            buttonDeleteDepot.Size = new Size(160, 29);
            buttonDeleteDepot.TabIndex = 11;
            buttonDeleteDepot.Text = "Удалить депо";
            buttonDeleteDepot.UseVisualStyleBackColor = true;
            buttonDeleteDepot.Click += ButtonDeleteDepot_Click;
            // 
            // buttonAddDepot
            // 
            buttonAddDepot.Location = new Point(3, 119);
            buttonAddDepot.Name = "buttonAddDepot";
            buttonAddDepot.Size = new Size(160, 29);
            buttonAddDepot.TabIndex = 10;
            buttonAddDepot.Text = "Добавить депо";
            buttonAddDepot.UseVisualStyleBackColor = true;
            buttonAddDepot.Click += ButtonAddDepot_Click;
            // 
            // radioButtonLinkedList
            // 
            radioButtonLinkedList.AutoSize = true;
            radioButtonLinkedList.Location = new Point(3, 89);
            radioButtonLinkedList.Name = "radioButtonLinkedList";
            radioButtonLinkedList.Size = new Size(160, 24);
            radioButtonLinkedList.TabIndex = 9;
            radioButtonLinkedList.TabStop = true;
            radioButtonLinkedList.Text = "Связанный список";
            radioButtonLinkedList.UseVisualStyleBackColor = true;
            // 
            // radioButtonList
            // 
            radioButtonList.AutoSize = true;
            radioButtonList.Location = new Point(83, 59);
            radioButtonList.Name = "radioButtonList";
            radioButtonList.Size = new Size(80, 24);
            radioButtonList.TabIndex = 8;
            radioButtonList.TabStop = true;
            radioButtonList.Text = "Список";
            radioButtonList.UseVisualStyleBackColor = true;
            // 
            // radioButtonMassive
            // 
            radioButtonMassive.AutoSize = true;
            radioButtonMassive.Location = new Point(3, 59);
            radioButtonMassive.Name = "radioButtonMassive";
            radioButtonMassive.Size = new Size(82, 24);
            radioButtonMassive.TabIndex = 7;
            radioButtonMassive.TabStop = true;
            radioButtonMassive.Text = "Массив";
            radioButtonMassive.UseVisualStyleBackColor = true;
            // 
            // textBoxDepotName
            // 
            textBoxDepotName.Location = new Point(3, 26);
            textBoxDepotName.Name = "textBoxDepotName";
            textBoxDepotName.Size = new Size(160, 27);
            textBoxDepotName.TabIndex = 6;
            // 
            // maskedTextBoxPosition
            // 
            maskedTextBoxPosition.Location = new Point(3, 437);
            maskedTextBoxPosition.Name = "maskedTextBoxPosition";
            maskedTextBoxPosition.Size = new Size(160, 27);
            maskedTextBoxPosition.TabIndex = 5;
            maskedTextBoxPosition.MaskInputRejected += maskedTextBoxPosition_MaskInputRejected;
            // 
            // buttonRefresh
            // 
            buttonRefresh.Location = new Point(3, 579);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(160, 29);
            buttonRefresh.TabIndex = 4;
            buttonRefresh.Text = "Обновить";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += ButtonRefresh_Click;
            // 
            // buttonSendToTest
            // 
            buttonSendToTest.Location = new Point(3, 544);
            buttonSendToTest.Name = "buttonSendToTest";
            buttonSendToTest.Size = new Size(160, 29);
            buttonSendToTest.TabIndex = 3;
            buttonSendToTest.Text = "Передать в тесты";
            buttonSendToTest.UseVisualStyleBackColor = true;
            buttonSendToTest.Click += ButtonSendToTest_Click;
            // 
            // buttonRemoveLocomotive
            // 
            buttonRemoveLocomotive.Location = new Point(3, 470);
            buttonRemoveLocomotive.Name = "buttonRemoveLocomotive";
            buttonRemoveLocomotive.Size = new Size(160, 50);
            buttonRemoveLocomotive.TabIndex = 2;
            buttonRemoveLocomotive.Text = "Удалить по номеру";
            buttonRemoveLocomotive.UseVisualStyleBackColor = true;
            buttonRemoveLocomotive.Click += ButtonRemoveLocomotive_Click;
            // 
            // buttonAddElectricLocomotive
            // 
            buttonAddElectricLocomotive.Location = new Point(3, 377);
            buttonAddElectricLocomotive.Name = "buttonAddElectricLocomotive";
            buttonAddElectricLocomotive.Size = new Size(160, 54);
            buttonAddElectricLocomotive.TabIndex = 1;
            buttonAddElectricLocomotive.Text = "Добавить электровоз";
            buttonAddElectricLocomotive.UseVisualStyleBackColor = true;
            buttonAddElectricLocomotive.Click += ButtonAddElectricLocomotive_Click;
            // 
            // buttonAddLocomotive
            // 
            buttonAddLocomotive.Location = new Point(3, 314);
            buttonAddLocomotive.Name = "buttonAddLocomotive";
            buttonAddLocomotive.Size = new Size(160, 57);
            buttonAddLocomotive.TabIndex = 0;
            buttonAddLocomotive.Text = "Добавить локомотив";
            buttonAddLocomotive.UseVisualStyleBackColor = true;
            buttonAddLocomotive.Click += ButtonAddLocomotive_Click;
            // 
            // FormDepotCollection
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(807, 626);
            Controls.Add(panelControls);
            Controls.Add(pictureBoxDepot);
            Name = "FormDepotCollection";
            Text = "Коллекция локомотивов";
            ((System.ComponentModel.ISupportInitialize)pictureBoxDepot).EndInit();
            panelControls.ResumeLayout(false);
            panelControls.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxDepot;
        private Panel panelControls;
        private MaskedTextBox maskedTextBoxPosition;
        private Button buttonRefresh;
        private Button buttonSendToTest;
        private Button buttonRemoveLocomotive;
        private Button buttonAddElectricLocomotive;
        private Button buttonAddLocomotive;
        private Button buttonDeleteDepot;
        private Button buttonAddDepot;
        private RadioButton radioButtonLinkedList;
        private RadioButton radioButtonList;
        private RadioButton radioButtonMassive;
        private TextBox textBoxDepotName;
        private ListBox listBoxDepots;
        private MaskedTextBox maskedTextBoxNameComapny;
    }
}