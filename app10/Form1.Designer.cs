
namespace app10
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtsid = new System.Windows.Forms.TextBox();
            this.txtsname = new System.Windows.Forms.TextBox();
            this.txtsbatch = new System.Windows.Forms.TextBox();
            this.txtscourse = new System.Windows.Forms.TextBox();
            this.txtsaddress = new System.Windows.Forms.TextBox();
            this.btnconnect = new System.Windows.Forms.Button();
            this.btnadd = new System.Windows.Forms.Button();
            this.btnnext = new System.Windows.Forms.Button();
            this.btnprevious = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnfirst = new System.Windows.Forms.Button();
            this.btnlast = new System.Windows.Forms.Button();
            this.btndelet = new System.Windows.Forms.Button();
            this.btngrid = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnRows = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(61, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Student ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(61, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Student Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(61, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Student Batch";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(61, 165);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Student Course";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(61, 219);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(88, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Student  Address";
            // 
            // txtsid
            // 
            this.txtsid.Location = new System.Drawing.Point(171, 32);
            this.txtsid.Name = "txtsid";
            this.txtsid.Size = new System.Drawing.Size(200, 20);
            this.txtsid.TabIndex = 5;
            // 
            // txtsname
            // 
            this.txtsname.Location = new System.Drawing.Point(171, 77);
            this.txtsname.Name = "txtsname";
            this.txtsname.Size = new System.Drawing.Size(200, 20);
            this.txtsname.TabIndex = 6;
            // 
            // txtsbatch
            // 
            this.txtsbatch.Location = new System.Drawing.Point(171, 119);
            this.txtsbatch.Name = "txtsbatch";
            this.txtsbatch.Size = new System.Drawing.Size(200, 20);
            this.txtsbatch.TabIndex = 7;
            // 
            // txtscourse
            // 
            this.txtscourse.Location = new System.Drawing.Point(171, 162);
            this.txtscourse.Name = "txtscourse";
            this.txtscourse.Size = new System.Drawing.Size(200, 20);
            this.txtscourse.TabIndex = 8;
            // 
            // txtsaddress
            // 
            this.txtsaddress.Location = new System.Drawing.Point(171, 212);
            this.txtsaddress.Name = "txtsaddress";
            this.txtsaddress.Size = new System.Drawing.Size(200, 20);
            this.txtsaddress.TabIndex = 9;
            // 
            // btnconnect
            // 
            this.btnconnect.Location = new System.Drawing.Point(61, 274);
            this.btnconnect.Name = "btnconnect";
            this.btnconnect.Size = new System.Drawing.Size(75, 23);
            this.btnconnect.TabIndex = 10;
            this.btnconnect.Text = "Connect";
            this.btnconnect.UseVisualStyleBackColor = true;
            this.btnconnect.Click += new System.EventHandler(this.btnconnect_Click);
            // 
            // btnadd
            // 
            this.btnadd.Location = new System.Drawing.Point(142, 274);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(75, 23);
            this.btnadd.TabIndex = 11;
            this.btnadd.Text = "Add";
            this.btnadd.UseVisualStyleBackColor = true;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // btnnext
            // 
            this.btnnext.Location = new System.Drawing.Point(325, 274);
            this.btnnext.Name = "btnnext";
            this.btnnext.Size = new System.Drawing.Size(75, 23);
            this.btnnext.TabIndex = 12;
            this.btnnext.Text = "Next";
            this.btnnext.UseVisualStyleBackColor = true;
            this.btnnext.Click += new System.EventHandler(this.btnnext_Click);
            // 
            // btnprevious
            // 
            this.btnprevious.Location = new System.Drawing.Point(223, 274);
            this.btnprevious.Name = "btnprevious";
            this.btnprevious.Size = new System.Drawing.Size(75, 23);
            this.btnprevious.TabIndex = 13;
            this.btnprevious.Text = "Previous";
            this.btnprevious.UseVisualStyleBackColor = true;
            this.btnprevious.Click += new System.EventHandler(this.btnprevious_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(61, 303);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(75, 23);
            this.btnupdate.TabIndex = 14;
            this.btnupdate.Text = "Update";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btnfirst
            // 
            this.btnfirst.Location = new System.Drawing.Point(158, 302);
            this.btnfirst.Name = "btnfirst";
            this.btnfirst.Size = new System.Drawing.Size(75, 23);
            this.btnfirst.TabIndex = 15;
            this.btnfirst.Text = "First";
            this.btnfirst.UseVisualStyleBackColor = true;
            // 
            // btnlast
            // 
            this.btnlast.Location = new System.Drawing.Point(222, 302);
            this.btnlast.Name = "btnlast";
            this.btnlast.Size = new System.Drawing.Size(75, 23);
            this.btnlast.TabIndex = 16;
            this.btnlast.Text = "Last";
            this.btnlast.UseVisualStyleBackColor = true;
            // 
            // btndelet
            // 
            this.btndelet.Location = new System.Drawing.Point(325, 301);
            this.btndelet.Name = "btndelet";
            this.btndelet.Size = new System.Drawing.Size(75, 23);
            this.btndelet.TabIndex = 17;
            this.btndelet.Text = "Delete";
            this.btndelet.UseVisualStyleBackColor = true;
            this.btndelet.Click += new System.EventHandler(this.btndelet_Click);
            // 
            // btngrid
            // 
            this.btngrid.Location = new System.Drawing.Point(439, 302);
            this.btngrid.Name = "btngrid";
            this.btngrid.Size = new System.Drawing.Size(75, 23);
            this.btngrid.TabIndex = 19;
            this.btngrid.Text = "To Grid";
            this.btngrid.UseVisualStyleBackColor = true;
            this.btngrid.Click += new System.EventHandler(this.btngrid_Click);
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToResizeColumns = false;
            this.dgv.AllowUserToResizeRows = false;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1});
            this.dgv.Location = new System.Drawing.Point(408, 32);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(308, 221);
            this.dgv.TabIndex = 20;
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            this.dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Select";
            this.Column1.Name = "Column1";
            // 
            // btnRows
            // 
            this.btnRows.Location = new System.Drawing.Point(539, 303);
            this.btnRows.Name = "btnRows";
            this.btnRows.Size = new System.Drawing.Size(75, 36);
            this.btnRows.TabIndex = 21;
            this.btnRows.Text = "Selecte Rows";
            this.btnRows.UseVisualStyleBackColor = true;
            this.btnRows.Click += new System.EventHandler(this.btnRows_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(767, 364);
            this.Controls.Add(this.btnRows);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.btngrid);
            this.Controls.Add(this.btndelet);
            this.Controls.Add(this.btnlast);
            this.Controls.Add(this.btnfirst);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btnprevious);
            this.Controls.Add(this.btnnext);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.btnconnect);
            this.Controls.Add(this.txtsaddress);
            this.Controls.Add(this.txtscourse);
            this.Controls.Add(this.txtsbatch);
            this.Controls.Add(this.txtsname);
            this.Controls.Add(this.txtsid);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtsid;
        private System.Windows.Forms.TextBox txtsname;
        private System.Windows.Forms.TextBox txtsbatch;
        private System.Windows.Forms.TextBox txtscourse;
        private System.Windows.Forms.TextBox txtsaddress;
        private System.Windows.Forms.Button btnconnect;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button btnnext;
        private System.Windows.Forms.Button btnprevious;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btnfirst;
        private System.Windows.Forms.Button btnlast;
        private System.Windows.Forms.Button btndelet;
        private System.Windows.Forms.Button btngrid;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column1;
        private System.Windows.Forms.Button btnRows;
    }
}

