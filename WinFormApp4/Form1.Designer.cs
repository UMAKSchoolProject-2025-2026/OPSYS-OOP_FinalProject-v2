namespace WinFormsApp4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            FlowMain = new FlowLayoutPanel();
            btnSubmit = new Button();
            FlowDynamic = new FlowLayoutPanel();
            labelDescription = new Label();
            labelTimeQuantum = new Label();
            numTimeQuantum = new NumericUpDown();
            comboAlgorithm = new ComboBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label1 = new Label();
            panelMain = new Panel();
            flowButtons = new FlowLayoutPanel();
            btnAddProcess = new Button();
            btnClearProcesses = new Button();
            flowProcesses = new FlowLayoutPanel();
            label3 = new Label();
            label2 = new Label();
            panelAdd = new Panel();
            btnClearProcess = new Button();
            btnSubmitProcess = new Button();
            btnPickColor = new Button();
            panelColorPreview = new Panel();
            label6 = new Label();
            numBurstTime = new NumericUpDown();
            label5 = new Label();
            numArrivalTime = new NumericUpDown();
            lblArr = new Label();
            colorDialog1 = new ColorDialog();
            cpuDatagrid = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Arrival = new DataGridViewTextBoxColumn();
            Burst = new DataGridViewTextBoxColumn();
            Start = new DataGridViewTextBoxColumn();
            Finish = new DataGridViewTextBoxColumn();
            Turnaround = new DataGridViewTextBoxColumn();
            Waiting = new DataGridViewTextBoxColumn();
            panelGantt = new Panel();
            lblGantt = new Label();
            lbltxtWT = new Label();
            lbltextTAT = new Label();
            lbltextThrough = new Label();
            lbltxtCPU = new Label();
            lblTAT = new Label();
            lblWT = new Label();
            lblThrough = new Label();
            lblCPU = new Label();
            FlowMain.SuspendLayout();
            FlowDynamic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTimeQuantum).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            panelMain.SuspendLayout();
            flowButtons.SuspendLayout();
            panelAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numBurstTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numArrivalTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cpuDatagrid).BeginInit();
            SuspendLayout();
            // 
            // FlowMain
            // 
            FlowMain.Anchor = AnchorStyles.None;
            FlowMain.AutoSize = true;
            FlowMain.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            FlowMain.Controls.Add(btnSubmit);
            FlowMain.FlowDirection = FlowDirection.TopDown;
            FlowMain.Location = new Point(67, 270);
            FlowMain.Name = "FlowMain";
            FlowMain.Size = new Size(116, 42);
            FlowMain.TabIndex = 0;
            FlowMain.WrapContents = false;
            // 
            // btnSubmit
            // 
            btnSubmit.Anchor = AnchorStyles.None;
            btnSubmit.Font = new Font("Segoe UI", 15F);
            btnSubmit.Location = new Point(3, 3);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(110, 36);
            btnSubmit.TabIndex = 1;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // FlowDynamic
            // 
            FlowDynamic.Anchor = AnchorStyles.None;
            FlowDynamic.AutoSize = true;
            FlowDynamic.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            FlowDynamic.BorderStyle = BorderStyle.FixedSingle;
            FlowDynamic.Controls.Add(labelDescription);
            FlowDynamic.Controls.Add(labelTimeQuantum);
            FlowDynamic.Controls.Add(numTimeQuantum);
            FlowDynamic.FlowDirection = FlowDirection.TopDown;
            FlowDynamic.Location = new Point(26, 115);
            FlowDynamic.Margin = new Padding(3, 3, 3, 14);
            FlowDynamic.Name = "FlowDynamic";
            FlowDynamic.Size = new Size(199, 138);
            FlowDynamic.TabIndex = 0;
            FlowDynamic.WrapContents = false;
            // 
            // labelDescription
            // 
            labelDescription.AutoSize = true;
            labelDescription.Font = new Font("Segoe UI", 10F);
            labelDescription.Location = new Point(10, 10);
            labelDescription.Margin = new Padding(10);
            labelDescription.Name = "labelDescription";
            labelDescription.Padding = new Padding(0, 0, 0, 5);
            labelDescription.Size = new Size(45, 24);
            labelDescription.TabIndex = 0;
            labelDescription.Text = "label1";
            // 
            // labelTimeQuantum
            // 
            labelTimeQuantum.Anchor = AnchorStyles.None;
            labelTimeQuantum.AutoSize = true;
            labelTimeQuantum.Font = new Font("Segoe UI", 15F);
            labelTimeQuantum.Location = new Point(3, 54);
            labelTimeQuantum.Margin = new Padding(3, 10, 3, 0);
            labelTimeQuantum.Name = "labelTimeQuantum";
            labelTimeQuantum.Size = new Size(191, 28);
            labelTimeQuantum.TabIndex = 1;
            labelTimeQuantum.Text = "Enter Time Quantum";
            // 
            // numTimeQuantum
            // 
            numTimeQuantum.Anchor = AnchorStyles.None;
            numTimeQuantum.Font = new Font("Segoe UI", 15F);
            numTimeQuantum.Location = new Point(21, 92);
            numTimeQuantum.Margin = new Padding(3, 10, 3, 10);
            numTimeQuantum.Name = "numTimeQuantum";
            numTimeQuantum.Size = new Size(154, 34);
            numTimeQuantum.TabIndex = 2;
            numTimeQuantum.TextAlign = HorizontalAlignment.Center;
            numTimeQuantum.ValueChanged += numTimeQuantum_ValueChanged;
            // 
            // comboAlgorithm
            // 
            comboAlgorithm.Anchor = AnchorStyles.None;
            comboAlgorithm.Font = new Font("Segoe UI", 15F);
            comboAlgorithm.FormattingEnabled = true;
            comboAlgorithm.Items.AddRange(new object[] { "First Come First Serve", "Round Robin", "Shortest Job First", "Shortest Remaining Time First" });
            comboAlgorithm.Location = new Point(5, 66);
            comboAlgorithm.Margin = new Padding(5, 0, 10, 10);
            comboAlgorithm.Name = "comboAlgorithm";
            comboAlgorithm.Size = new Size(236, 36);
            comboAlgorithm.TabIndex = 1;
            comboAlgorithm.SelectedIndexChanged += comboAlgorithm_SelectedIndexChanged;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Controls.Add(label1);
            flowLayoutPanel1.Controls.Add(comboAlgorithm);
            flowLayoutPanel1.Controls.Add(FlowDynamic);
            flowLayoutPanel1.Controls.Add(FlowMain);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(26, 52);
            flowLayoutPanel1.MaximumSize = new Size(250, 0);
            flowLayoutPanel1.MinimumSize = new Size(130, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(250, 317);
            flowLayoutPanel1.TabIndex = 2;
            flowLayoutPanel1.WrapContents = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(23, 0);
            label1.Name = "label1";
            label1.Padding = new Padding(0, 0, 0, 10);
            label1.Size = new Size(204, 66);
            label1.TabIndex = 2;
            label1.Text = "Select a scheduling algorithm to simulate.";
            // 
            // panelMain
            // 
            panelMain.AutoSize = true;
            panelMain.BorderStyle = BorderStyle.FixedSingle;
            panelMain.Controls.Add(flowButtons);
            panelMain.Controls.Add(flowProcesses);
            panelMain.Controls.Add(label3);
            panelMain.Controls.Add(label2);
            panelMain.Location = new Point(26, 403);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(254, 209);
            panelMain.TabIndex = 3;
            // 
            // flowButtons
            // 
            flowButtons.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowButtons.AutoSize = true;
            flowButtons.Controls.Add(btnAddProcess);
            flowButtons.Controls.Add(btnClearProcesses);
            flowButtons.Location = new Point(3, 58);
            flowButtons.Margin = new Padding(3, 8, 3, 3);
            flowButtons.Name = "flowButtons";
            flowButtons.Size = new Size(238, 44);
            flowButtons.TabIndex = 5;
            flowButtons.WrapContents = false;
            // 
            // btnAddProcess
            // 
            btnAddProcess.Font = new Font("Segoe UI", 13F);
            btnAddProcess.Location = new Point(3, 3);
            btnAddProcess.Name = "btnAddProcess";
            btnAddProcess.Size = new Size(110, 36);
            btnAddProcess.TabIndex = 3;
            btnAddProcess.Text = "Add Process";
            btnAddProcess.UseVisualStyleBackColor = true;
            btnAddProcess.Click += btnAddProcess_Click;
            // 
            // btnClearProcesses
            // 
            btnClearProcesses.Font = new Font("Segoe UI", 15F);
            btnClearProcesses.Location = new Point(119, 3);
            btnClearProcesses.Name = "btnClearProcesses";
            btnClearProcesses.Size = new Size(110, 36);
            btnClearProcesses.TabIndex = 4;
            btnClearProcesses.Text = "Clear All";
            btnClearProcesses.UseVisualStyleBackColor = true;
            btnClearProcesses.Click += btnClearProcesses_Click;
            // 
            // flowProcesses
            // 
            flowProcesses.AutoSize = true;
            flowProcesses.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowProcesses.FlowDirection = FlowDirection.TopDown;
            flowProcesses.Location = new Point(6, 108);
            flowProcesses.MaximumSize = new Size(175, 0);
            flowProcesses.MinimumSize = new Size(150, 90);
            flowProcesses.Name = "flowProcesses";
            flowProcesses.Size = new Size(150, 90);
            flowProcesses.TabIndex = 2;
            flowProcesses.WrapContents = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(5, 29);
            label3.Name = "label3";
            label3.Size = new Size(201, 21);
            label3.TabIndex = 1;
            label3.Text = "Add a process to simulate it";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label2.Location = new Point(3, 1);
            label2.Name = "label2";
            label2.Size = new Size(103, 28);
            label2.TabIndex = 0;
            label2.Text = "Processes";
            // 
            // panelAdd
            // 
            panelAdd.BorderStyle = BorderStyle.FixedSingle;
            panelAdd.Controls.Add(btnClearProcess);
            panelAdd.Controls.Add(btnSubmitProcess);
            panelAdd.Controls.Add(btnPickColor);
            panelAdd.Controls.Add(panelColorPreview);
            panelAdd.Controls.Add(label6);
            panelAdd.Controls.Add(numBurstTime);
            panelAdd.Controls.Add(label5);
            panelAdd.Controls.Add(numArrivalTime);
            panelAdd.Controls.Add(lblArr);
            panelAdd.Location = new Point(311, 52);
            panelAdd.Name = "panelAdd";
            panelAdd.Size = new Size(217, 279);
            panelAdd.TabIndex = 4;
            panelAdd.Visible = false;
            panelAdd.Paint += panelAdd_Paint;
            // 
            // btnClearProcess
            // 
            btnClearProcess.Font = new Font("Segoe UI", 13F);
            btnClearProcess.Location = new Point(114, 229);
            btnClearProcess.Name = "btnClearProcess";
            btnClearProcess.Size = new Size(95, 34);
            btnClearProcess.TabIndex = 6;
            btnClearProcess.Text = "Close";
            btnClearProcess.UseVisualStyleBackColor = true;
            btnClearProcess.Click += btnClearProcess_Click;
            // 
            // btnSubmitProcess
            // 
            btnSubmitProcess.Font = new Font("Segoe UI", 13F);
            btnSubmitProcess.Location = new Point(13, 227);
            btnSubmitProcess.Name = "btnSubmitProcess";
            btnSubmitProcess.Size = new Size(95, 36);
            btnSubmitProcess.TabIndex = 7;
            btnSubmitProcess.Text = "Submit";
            btnSubmitProcess.UseVisualStyleBackColor = true;
            btnSubmitProcess.Click += btnSubmitProcess_Click;
            // 
            // btnPickColor
            // 
            btnPickColor.Font = new Font("Segoe UI", 11F);
            btnPickColor.Location = new Point(69, 176);
            btnPickColor.Name = "btnPickColor";
            btnPickColor.Size = new Size(129, 36);
            btnPickColor.TabIndex = 6;
            btnPickColor.Text = "Pick a Color";
            btnPickColor.UseVisualStyleBackColor = true;
            btnPickColor.Click += btnPickColor_Click;
            // 
            // panelColorPreview
            // 
            panelColorPreview.BorderStyle = BorderStyle.FixedSingle;
            panelColorPreview.Location = new Point(14, 176);
            panelColorPreview.Name = "panelColorPreview";
            panelColorPreview.Size = new Size(39, 36);
            panelColorPreview.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(14, 149);
            label6.Name = "label6";
            label6.Size = new Size(195, 19);
            label6.TabIndex = 4;
            label6.Text = "Choose a color for the process";
            // 
            // numBurstTime
            // 
            numBurstTime.Font = new Font("Segoe UI", 13F);
            numBurstTime.Location = new Point(14, 115);
            numBurstTime.Name = "numBurstTime";
            numBurstTime.Size = new Size(184, 31);
            numBurstTime.TabIndex = 3;
            numBurstTime.TextAlign = HorizontalAlignment.Center;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13F);
            label5.Location = new Point(14, 77);
            label5.Name = "label5";
            label5.Size = new Size(95, 25);
            label5.TabIndex = 2;
            label5.Text = "Burst Time";
            // 
            // numArrivalTime
            // 
            numArrivalTime.Font = new Font("Segoe UI", 13F);
            numArrivalTime.Location = new Point(14, 39);
            numArrivalTime.Name = "numArrivalTime";
            numArrivalTime.Size = new Size(184, 31);
            numArrivalTime.TabIndex = 1;
            numArrivalTime.TextAlign = HorizontalAlignment.Center;
            // 
            // lblArr
            // 
            lblArr.AutoSize = true;
            lblArr.Font = new Font("Segoe UI", 13F);
            lblArr.Location = new Point(13, 5);
            lblArr.Name = "lblArr";
            lblArr.Size = new Size(105, 25);
            lblArr.TabIndex = 0;
            lblArr.Text = "Arrival Time";
            // 
            // cpuDatagrid
            // 
            cpuDatagrid.BackgroundColor = SystemColors.Control;
            cpuDatagrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            cpuDatagrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            cpuDatagrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            cpuDatagrid.Columns.AddRange(new DataGridViewColumn[] { Id, Arrival, Burst, Start, Finish, Turnaround, Waiting });
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = SystemColors.Window;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            cpuDatagrid.DefaultCellStyle = dataGridViewCellStyle9;
            cpuDatagrid.Location = new Point(297, 418);
            cpuDatagrid.Name = "cpuDatagrid";
            cpuDatagrid.Size = new Size(807, 150);
            cpuDatagrid.TabIndex = 5;
            // 
            // Id
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Id.DefaultCellStyle = dataGridViewCellStyle2;
            Id.HeaderText = "Process ID";
            Id.Name = "Id";
            Id.ReadOnly = true;
            // 
            // Arrival
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Arrival.DefaultCellStyle = dataGridViewCellStyle3;
            Arrival.HeaderText = "Arrival Time";
            Arrival.Name = "Arrival";
            Arrival.ReadOnly = true;
            // 
            // Burst
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Burst.DefaultCellStyle = dataGridViewCellStyle4;
            Burst.HeaderText = "Burst Time";
            Burst.Name = "Burst";
            Burst.ReadOnly = true;
            // 
            // Start
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Start.DefaultCellStyle = dataGridViewCellStyle5;
            Start.HeaderText = "Start Time";
            Start.Name = "Start";
            Start.ReadOnly = true;
            // 
            // Finish
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Finish.DefaultCellStyle = dataGridViewCellStyle6;
            Finish.HeaderText = "Finish Time";
            Finish.Name = "Finish";
            Finish.ReadOnly = true;
            // 
            // Turnaround
            // 
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Turnaround.DefaultCellStyle = dataGridViewCellStyle7;
            Turnaround.HeaderText = "Turnaround Time";
            Turnaround.Name = "Turnaround";
            Turnaround.ReadOnly = true;
            // 
            // Waiting
            // 
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Waiting.DefaultCellStyle = dataGridViewCellStyle8;
            Waiting.HeaderText = "Waiting Time";
            Waiting.Name = "Waiting";
            Waiting.ReadOnly = true;
            // 
            // panelGantt
            // 
            panelGantt.Location = new Point(296, 313);
            panelGantt.Name = "panelGantt";
            panelGantt.Size = new Size(745, 85);
            panelGantt.TabIndex = 6;
            // 
            // lblGantt
            // 
            lblGantt.AutoSize = true;
            lblGantt.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGantt.Location = new Point(296, 283);
            lblGantt.Name = "lblGantt";
            lblGantt.Size = new Size(104, 23);
            lblGantt.TabIndex = 7;
            lblGantt.Text = "Gantt Chart";
            // 
            // lbltxtWT
            // 
            lbltxtWT.AutoSize = true;
            lbltxtWT.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltxtWT.Location = new Point(311, 179);
            lbltxtWT.Name = "lbltxtWT";
            lbltxtWT.Size = new Size(207, 25);
            lbltxtWT.TabIndex = 8;
            lbltxtWT.Text = "Average Waiting Time";
            // 
            // lbltextTAT
            // 
            lbltextTAT.AutoSize = true;
            lbltextTAT.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltextTAT.Location = new Point(296, 94);
            lbltextTAT.Name = "lbltextTAT";
            lbltextTAT.Size = new Size(246, 25);
            lbltextTAT.TabIndex = 9;
            lbltextTAT.Text = "Average Turnaround Time";
            // 
            // lbltextThrough
            // 
            lbltextThrough.AutoSize = true;
            lbltextThrough.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltextThrough.Location = new Point(620, 94);
            lbltextThrough.Name = "lbltextThrough";
            lbltextThrough.Size = new Size(120, 25);
            lbltextThrough.TabIndex = 10;
            lbltextThrough.Text = "Throughput";
            // 
            // lbltxtCPU
            // 
            lbltxtCPU.AutoSize = true;
            lbltxtCPU.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltxtCPU.Location = new Point(606, 178);
            lbltxtCPU.Name = "lbltxtCPU";
            lbltxtCPU.Size = new Size(146, 25);
            lbltxtCPU.TabIndex = 11;
            lbltxtCPU.Text = "CPU Utilization";
            // 
            // lblTAT
            // 
            lblTAT.AutoSize = true;
            lblTAT.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTAT.Location = new Point(357, 125);
            lblTAT.Name = "lblTAT";
            lblTAT.Size = new Size(116, 25);
            lblTAT.TabIndex = 12;
            lblTAT.Text = "placeholder";
            // 
            // lblWT
            // 
            lblWT.AutoSize = true;
            lblWT.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWT.Location = new Point(357, 212);
            lblWT.Name = "lblWT";
            lblWT.Size = new Size(116, 25);
            lblWT.TabIndex = 13;
            lblWT.Text = "placeholder";
            // 
            // lblThrough
            // 
            lblThrough.AutoSize = true;
            lblThrough.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThrough.Location = new Point(620, 125);
            lblThrough.Name = "lblThrough";
            lblThrough.Size = new Size(116, 25);
            lblThrough.TabIndex = 14;
            lblThrough.Text = "placeholder";
            // 
            // lblCPU
            // 
            lblCPU.AutoSize = true;
            lblCPU.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCPU.Location = new Point(620, 212);
            lblCPU.Name = "lblCPU";
            lblCPU.Size = new Size(116, 25);
            lblCPU.TabIndex = 15;
            lblCPU.Text = "placeholder";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1383, 902);
            Controls.Add(lblCPU);
            Controls.Add(lblThrough);
            Controls.Add(lblWT);
            Controls.Add(lblTAT);
            Controls.Add(lbltxtCPU);
            Controls.Add(lbltextThrough);
            Controls.Add(lbltextTAT);
            Controls.Add(lbltxtWT);
            Controls.Add(lblGantt);
            Controls.Add(panelGantt);
            Controls.Add(cpuDatagrid);
            Controls.Add(panelMain);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panelAdd);
            Name = "Form1";
            Text = "Form1";
            FlowMain.ResumeLayout(false);
            FlowDynamic.ResumeLayout(false);
            FlowDynamic.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTimeQuantum).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            flowButtons.ResumeLayout(false);
            panelAdd.ResumeLayout(false);
            panelAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numBurstTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)numArrivalTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)cpuDatagrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel FlowMain;
        private Button btnSubmit;
        private FlowLayoutPanel FlowDynamic;
        private Label labelDescription;
        private Label labelTimeQuantum;
        private ComboBox comboAlgorithm;
        private NumericUpDown numTimeQuantum;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label1;
        private Panel panelMain;
        private Label label3;
        private Label label2;
        private FlowLayoutPanel flowProcesses;
        private Button btnClearProcesses;
        private Button btnAddProcess;
        private Panel panelAdd;
        private Label label6;
        private NumericUpDown numBurstTime;
        private Label label5;
        private NumericUpDown numArrivalTime;
        private Label lblArr;
        private Button btnSubmitProcess;
        private Button btnPickColor;
        private Panel panelColorPreview;
        private ColorDialog colorDialog1;
        private FlowLayoutPanel flowButtons;
        private DataGridView cpuDatagrid;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Arrival;
        private DataGridViewTextBoxColumn Burst;
        private DataGridViewTextBoxColumn Start;
        private DataGridViewTextBoxColumn Finish;
        private DataGridViewTextBoxColumn Turnaround;
        private DataGridViewTextBoxColumn Waiting;
        private Button btnClearProcess;
        private Panel panelGantt;
        private Label lblGantt;
        private Label lbltxtWT;
        private Label lbltextTAT;
        private Label lbltextThrough;
        private Label lbltxtCPU;
        private Label lblTAT;
        private Label lblWT;
        private Label lblThrough;
        private Label lblCPU;
    }
}
