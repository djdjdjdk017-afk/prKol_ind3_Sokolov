namespace prKol_ind3_ArrayLINQ_Sokolov
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox_CDname = new System.Windows.Forms.TextBox();
            this.textBox_Artist = new System.Windows.Forms.TextBox();
            this.textBox_NameTrack = new System.Windows.Forms.TextBox();
            this.textBox_SearchArtist = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.listBox_CD = new System.Windows.Forms.ListBox();
            this.listBox_Track = new System.Windows.Forms.ListBox();
            this.button_AddCD = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.button_DelCD = new System.Windows.Forms.Button();
            this.button_AddTrack = new System.Windows.Forms.Button();
            this.button_DelTrack = new System.Windows.Forms.Button();
            this.button_Search = new System.Windows.Forms.Button();
            this.button_ViewAll = new System.Windows.Forms.Button();
            this.listBox_SearchResult = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // textBox_CDname
            // 
            this.textBox_CDname.Location = new System.Drawing.Point(15, 237);
            this.textBox_CDname.Name = "textBox_CDname";
            this.textBox_CDname.Size = new System.Drawing.Size(137, 20);
            this.textBox_CDname.TabIndex = 0;
            // 
            // textBox_Artist
            // 
            this.textBox_Artist.Location = new System.Drawing.Point(294, 237);
            this.textBox_Artist.Name = "textBox_Artist";
            this.textBox_Artist.Size = new System.Drawing.Size(165, 20);
            this.textBox_Artist.TabIndex = 1;
            // 
            // textBox_NameTrack
            // 
            this.textBox_NameTrack.Location = new System.Drawing.Point(294, 281);
            this.textBox_NameTrack.Name = "textBox_NameTrack";
            this.textBox_NameTrack.Size = new System.Drawing.Size(165, 20);
            this.textBox_NameTrack.TabIndex = 2;
            // 
            // textBox_SearchArtist
            // 
            this.textBox_SearchArtist.Location = new System.Drawing.Point(16, 354);
            this.textBox_SearchArtist.Name = "textBox_SearchArtist";
            this.textBox_SearchArtist.Size = new System.Drawing.Size(165, 20);
            this.textBox_SearchArtist.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 221);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Введите название диска";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(291, 221);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(168, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Введите название исполнителя";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(291, 265);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Введите название песни";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 338);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(175, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Поиск по названию исполнителя";
            // 
            // listBox_CD
            // 
            this.listBox_CD.FormattingEnabled = true;
            this.listBox_CD.Location = new System.Drawing.Point(15, 27);
            this.listBox_CD.Name = "listBox_CD";
            this.listBox_CD.Size = new System.Drawing.Size(273, 186);
            this.listBox_CD.TabIndex = 8;
            this.listBox_CD.SelectedIndexChanged += new System.EventHandler(this.listBox_CD_SelectedIndexChanged);
            // 
            // listBox_Track
            // 
            this.listBox_Track.FormattingEnabled = true;
            this.listBox_Track.Location = new System.Drawing.Point(294, 27);
            this.listBox_Track.Name = "listBox_Track";
            this.listBox_Track.Size = new System.Drawing.Size(273, 186);
            this.listBox_Track.TabIndex = 9;
            // 
            // button_AddCD
            // 
            this.button_AddCD.Location = new System.Drawing.Point(158, 219);
            this.button_AddCD.Name = "button_AddCD";
            this.button_AddCD.Size = new System.Drawing.Size(102, 31);
            this.button_AddCD.TabIndex = 10;
            this.button_AddCD.Text = "Создать диск";
            this.button_AddCD.UseVisualStyleBackColor = true;
            this.button_AddCD.Click += new System.EventHandler(this.button_AddCD_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "Список дисков";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(291, 11);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(125, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Список песен на диске";
            // 
            // button_DelCD
            // 
            this.button_DelCD.Location = new System.Drawing.Point(158, 256);
            this.button_DelCD.Name = "button_DelCD";
            this.button_DelCD.Size = new System.Drawing.Size(102, 31);
            this.button_DelCD.TabIndex = 13;
            this.button_DelCD.Text = "Удалить диск";
            this.button_DelCD.UseVisualStyleBackColor = true;
            this.button_DelCD.Click += new System.EventHandler(this.button_DelCD_Click);
            // 
            // button_AddTrack
            // 
            this.button_AddTrack.Location = new System.Drawing.Point(465, 219);
            this.button_AddTrack.Name = "button_AddTrack";
            this.button_AddTrack.Size = new System.Drawing.Size(102, 31);
            this.button_AddTrack.TabIndex = 14;
            this.button_AddTrack.Text = "Создать песню";
            this.button_AddTrack.UseVisualStyleBackColor = true;
            this.button_AddTrack.Click += new System.EventHandler(this.button_AddTrack_Click);
            // 
            // button_DelTrack
            // 
            this.button_DelTrack.Location = new System.Drawing.Point(465, 256);
            this.button_DelTrack.Name = "button_DelTrack";
            this.button_DelTrack.Size = new System.Drawing.Size(102, 31);
            this.button_DelTrack.TabIndex = 15;
            this.button_DelTrack.Text = "Удалить песню";
            this.button_DelTrack.UseVisualStyleBackColor = true;
            this.button_DelTrack.Click += new System.EventHandler(this.button_DelTrack_Click);
            // 
            // button_Search
            // 
            this.button_Search.Location = new System.Drawing.Point(16, 396);
            this.button_Search.Name = "button_Search";
            this.button_Search.Size = new System.Drawing.Size(111, 50);
            this.button_Search.TabIndex = 16;
            this.button_Search.Text = "Найти песни этого исполнителя";
            this.button_Search.UseVisualStyleBackColor = true;
            this.button_Search.Click += new System.EventHandler(this.button_Search_Click);
            // 
            // button_ViewAll
            // 
            this.button_ViewAll.Location = new System.Drawing.Point(133, 396);
            this.button_ViewAll.Name = "button_ViewAll";
            this.button_ViewAll.Size = new System.Drawing.Size(111, 50);
            this.button_ViewAll.TabIndex = 17;
            this.button_ViewAll.Text = "Показать все песни на всех дисках";
            this.button_ViewAll.UseVisualStyleBackColor = true;
            this.button_ViewAll.Click += new System.EventHandler(this.button_ViewAll_Click);
            // 
            // listBox_SearchResult
            // 
            this.listBox_SearchResult.FormattingEnabled = true;
            this.listBox_SearchResult.Location = new System.Drawing.Point(294, 338);
            this.listBox_SearchResult.Name = "listBox_SearchResult";
            this.listBox_SearchResult.Size = new System.Drawing.Size(273, 108);
            this.listBox_SearchResult.TabIndex = 18;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 450);
            this.Controls.Add(this.listBox_SearchResult);
            this.Controls.Add(this.button_ViewAll);
            this.Controls.Add(this.button_Search);
            this.Controls.Add(this.button_DelTrack);
            this.Controls.Add(this.button_AddTrack);
            this.Controls.Add(this.button_DelCD);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button_AddCD);
            this.Controls.Add(this.listBox_Track);
            this.Controls.Add(this.listBox_CD);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox_SearchArtist);
            this.Controls.Add(this.textBox_NameTrack);
            this.Controls.Add(this.textBox_Artist);
            this.Controls.Add(this.textBox_CDname);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_CDname;
        private System.Windows.Forms.TextBox textBox_Artist;
        private System.Windows.Forms.TextBox textBox_NameTrack;
        private System.Windows.Forms.TextBox textBox_SearchArtist;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox listBox_CD;
        private System.Windows.Forms.ListBox listBox_Track;
        private System.Windows.Forms.Button button_AddCD;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button_DelCD;
        private System.Windows.Forms.Button button_AddTrack;
        private System.Windows.Forms.Button button_DelTrack;
        private System.Windows.Forms.Button button_Search;
        private System.Windows.Forms.Button button_ViewAll;
        private System.Windows.Forms.ListBox listBox_SearchResult;
    }
}

