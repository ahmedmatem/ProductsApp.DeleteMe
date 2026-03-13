namespace AhmedProductsApp
{
    partial class FormEdit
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
            buttonEdit = new Button();
            textBoxProductPrice = new TextBox();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // textBoxProductName
            // 
            textBoxProductName.Location = new Point(58, 51);
            textBoxProductName.Name = "textBoxProductName";
            textBoxProductName.Size = new Size(264, 23);
            textBoxProductName.TabIndex = 12;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(201, 146);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(121, 29);
            buttonCancel.TabIndex = 11;
            buttonCancel.Text = "Отказ";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonEdit
            // 
            buttonEdit.DialogResult = DialogResult.OK;
            buttonEdit.Location = new Point(58, 146);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(121, 29);
            buttonEdit.TabIndex = 10;
            buttonEdit.Text = "Редактирай";
            buttonEdit.UseVisualStyleBackColor = true;
            // 
            // textBoxProductPrice
            // 
            textBoxProductPrice.Location = new Point(58, 104);
            textBoxProductPrice.Name = "textBoxProductPrice";
            textBoxProductPrice.Size = new Size(100, 23);
            textBoxProductPrice.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 86);
            label2.Name = "label2";
            label2.Size = new Size(35, 15);
            label2.TabIndex = 8;
            label2.Text = "Цена";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 33);
            label1.Name = "label1";
            label1.Size = new Size(94, 15);
            label1.TabIndex = 7;
            label1.Text = "Име на продукт";
            // 
            // FormEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(395, 218);
            Controls.Add(textBoxProductName);
            Controls.Add(buttonCancel);
            Controls.Add(buttonEdit);
            Controls.Add(textBoxProductPrice);
            Controls.Add(label2);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Редактиране на продукт";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxProductName;
        private Button buttonCancel;
        private Button buttonEdit;
        private TextBox textBoxProductPrice;
        private Label label2;
        private Label label1;
    }
}