namespace AhmedProductsApp
{
    partial class FormDelete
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
            textBoxProductName = new TextBox();
            buttonCancel = new Button();
            buttonDelete = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // textBoxProductName
            // 
            textBoxProductName.Enabled = false;
            textBoxProductName.Location = new Point(61, 49);
            textBoxProductName.Name = "textBoxProductName";
            textBoxProductName.Size = new Size(264, 23);
            textBoxProductName.TabIndex = 12;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(204, 94);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(121, 29);
            buttonCancel.TabIndex = 11;
            buttonCancel.Text = "Отказ";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonDelete
            // 
            buttonDelete.DialogResult = DialogResult.OK;
            buttonDelete.Location = new Point(61, 94);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(121, 29);
            buttonDelete.TabIndex = 10;
            buttonDelete.Text = "Изтрий";
            buttonDelete.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(61, 31);
            label1.Name = "label1";
            label1.Size = new Size(94, 15);
            label1.TabIndex = 7;
            label1.Text = "Име на продукт";
            // 
            // FormDelete
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(393, 159);
            Controls.Add(textBoxProductName);
            Controls.Add(buttonCancel);
            Controls.Add(buttonDelete);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDelete";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Изтриване на продукт";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxProductName;
        private Button buttonCancel;
        private Button buttonDelete;
        private Label label1;
    }
}