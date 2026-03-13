namespace AhmedProductsApp
{
    partial class FormAdd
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
            label1 = new Label();
            label2 = new Label();
            textBoxProductPrice = new TextBox();
            buttonAdd = new Button();
            buttonCancel = new Button();
            textBoxProductName = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 26);
            label1.Name = "label1";
            label1.Size = new Size(94, 15);
            label1.TabIndex = 0;
            label1.Text = "Име на продукт";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 79);
            label2.Name = "label2";
            label2.Size = new Size(35, 15);
            label2.TabIndex = 1;
            label2.Text = "Цена";
            // 
            // textBoxProductPrice
            // 
            textBoxProductPrice.Location = new Point(47, 97);
            textBoxProductPrice.Name = "textBoxProductPrice";
            textBoxProductPrice.Size = new Size(100, 23);
            textBoxProductPrice.TabIndex = 3;
            // 
            // buttonAdd
            // 
            buttonAdd.DialogResult = DialogResult.OK;
            buttonAdd.Location = new Point(47, 139);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(121, 29);
            buttonAdd.TabIndex = 4;
            buttonAdd.Text = "Добави";
            buttonAdd.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(190, 139);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(121, 29);
            buttonCancel.TabIndex = 5;
            buttonCancel.Text = "Отказ";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // textBoxProductName
            // 
            textBoxProductName.Location = new Point(47, 44);
            textBoxProductName.Name = "textBoxProductName";
            textBoxProductName.Size = new Size(264, 23);
            textBoxProductName.TabIndex = 6;
            // 
            // FormAdd
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(370, 195);
            Controls.Add(textBoxProductName);
            Controls.Add(buttonCancel);
            Controls.Add(buttonAdd);
            Controls.Add(textBoxProductPrice);
            Controls.Add(label2);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAdd";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавяне на продукт";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBoxProductPrice;
        private Button buttonAdd;
        private Button buttonCancel;
        private TextBox textBoxProductName;
    }
}