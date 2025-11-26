using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp4
{
    // --- Scheduling abstractions ---
    public interface IScheduler
    {
        ScheduleResult Run(IList<ProcessInfo> processes, int timeQuantum = 1);
    }

    public class ScheduleResult
    {
        public List<ProcessResult> ProcessResults { get; } = new List<ProcessResult>();
        public List<GanttSegment> GanttSegments { get; } = new List<GanttSegment>();
    }

    public class ProcessResult
    {
        public string Id { get; set; }
        public int Arrival { get; set; }
        public int Burst { get; set; }
        public int Start { get; set; }
        public int Finish { get; set; }
        public int TAT { get; set; }
        public int WT { get; set; }
        public Color Color { get; set; }
    }

    public class ProcessInfo
    {
        public string Name { get; set; }
        public int Arrival { get; set; }
        public int Burst { get; set; }
        public Color Color { get; set; }
    }

    public class GanttSegment
    {
        public string Name { get; }
        public int Start { get; }
        public int Finish { get; }
        public Color Color { get; }

        public GanttSegment(string name, int start, int finish, Color color)
        {
            Name = name;
            Start = start;
            Finish = finish;
            Color = color;
        }
    }

    // FCFS implementation
    public class FcfsScheduler : IScheduler
    {
        public ScheduleResult Run(IList<ProcessInfo> processes, int timeQuantum = 1)
        {
            var res = new ScheduleResult();
            var list = processes.OrderBy(p => p.Arrival).ToList();
            int time = 0;
            foreach (var p in list)
            {
                int start = Math.Max(time, p.Arrival);
                int finish = start + p.Burst;
                int tat = finish - p.Arrival;
                int wt = tat - p.Burst;

                res.ProcessResults.Add(new ProcessResult
                {
                    Id = p.Name.Replace("Process ", ""),
                    Arrival = p.Arrival,
                    Burst = p.Burst,
                    Start = start,
                    Finish = finish,
                    TAT = tat,
                    WT = wt,
                    Color = p.Color
                });

                res.GanttSegments.Add(new GanttSegment(p.Name.Replace("Process ", ""), start, finish, p.Color));
                time = finish;
            }
            return res;
        }
    }

    // Non-preemptive SJF
    public class SjfScheduler : IScheduler
    {
        public ScheduleResult Run(IList<ProcessInfo> processes, int timeQuantum = 1)
        {
            var res = new ScheduleResult();
            var list = processes.OrderBy(p => p.Arrival).ToList();
            var ready = new List<ProcessInfo>();
            int time = 0;

            while (list.Count > 0 || ready.Count > 0)
            {
                ready.AddRange(list.Where(p => p.Arrival <= time));
                list.RemoveAll(p => p.Arrival <= time);

                if (ready.Count == 0)
                {
                    time++;
                    continue;
                }

                var p = ready.OrderBy(x => x.Burst).First();
                ready.Remove(p);

                int start = Math.Max(time, p.Arrival);
                int finish = start + p.Burst;
                int tat = finish - p.Arrival;
                int wt = tat - p.Burst;

                res.ProcessResults.Add(new ProcessResult
                {
                    Id = p.Name.Replace("Process ", ""),
                    Arrival = p.Arrival,
                    Burst = p.Burst,
                    Start = start,
                    Finish = finish,
                    TAT = tat,
                    WT = wt,
                    Color = p.Color
                });

                res.GanttSegments.Add(new GanttSegment(p.Name.Replace("Process ", ""), start, finish, p.Color));
                time = finish;
            }

            return res;
        }
    }

    // Preemptive SRTF
    public class SrtfScheduler : IScheduler
    {
        private class SRTFNode
        {
            public ProcessInfo Proc { get; set; }
            public int Remaining { get; set; }
            public SRTFNode(ProcessInfo p) { Proc = p; Remaining = p.Burst; }
        }

        public ScheduleResult Run(IList<ProcessInfo> processes, int timeQuantum = 1)
        {
            var res = new ScheduleResult();
            var list = processes.Select(p => new SRTFNode(p)).OrderBy(p => p.Proc.Arrival).ToList();

            int n = list.Count, completed = 0, time = 0;
            var startTime = processes.ToDictionary(p => p.Name, _ => -1);

            string prevProcName = null;
            int runStart = 0;

            while (completed < n)
            {
                var available = list
                    .Where(p => p.Proc.Arrival <= time && p.Remaining > 0)
                    .OrderBy(p => p.Remaining)
                    .ToList();

                if (available.Count == 0)
                {
                    if (prevProcName != null)
                    {
                        var orig = processes.First(x => x.Name == prevProcName);
                        res.GanttSegments.Add(new GanttSegment(prevProcName.Replace("Process ", ""), runStart, time, orig.Color));
                        prevProcName = null;
                    }
                    time++;
                    continue;
                }

                var current = available.First();

                if (startTime[current.Proc.Name] == -1)
                    startTime[current.Proc.Name] = time;

                if (prevProcName != current.Proc.Name)
                {
                    if (prevProcName != null)
                    {
                        var origPrev = processes.First(x => x.Name == prevProcName);
                        res.GanttSegments.Add(new GanttSegment(prevProcName.Replace("Process ", ""), runStart, time, origPrev.Color));
                    }
                    prevProcName = current.Proc.Name;
                    runStart = time;
                }

                current.Remaining--;

                if (current.Remaining == 0)
                {
                    completed++;
                    int finish = time + 1;
                    int tat = finish - current.Proc.Arrival;
                    int wt = tat - current.Proc.Burst;

                    res.ProcessResults.Add(new ProcessResult
                    {
                        Id = current.Proc.Name.Replace("Process ", ""),
                        Arrival = current.Proc.Arrival,
                        Burst = current.Proc.Burst,
                        Start = startTime[current.Proc.Name],
                        Finish = finish,
                        TAT = tat,
                        WT = wt,
                        Color = current.Proc.Color
                    });

                    res.GanttSegments.Add(new GanttSegment(current.Proc.Name.Replace("Process ", ""), runStart, finish, current.Proc.Color));
                    prevProcName = null;
                    time++;
                    continue;
                }

                time++;
            }

            if (prevProcName != null)
            {
                var orig = processes.First(x => x.Name == prevProcName);
                res.GanttSegments.Add(new GanttSegment(prevProcName.Replace("Process ", ""), runStart, time, orig.Color));
            }

            return res;
        }
    }

    // Round Robin
    public class RrScheduler : IScheduler
    {
        public ScheduleResult Run(IList<ProcessInfo> processes, int timeQuantum = 1)
        {
            var res = new ScheduleResult();
            int quantum = Math.Max(1, timeQuantum);

            var pending = processes.OrderBy(p => p.Arrival).ToList();
            var remaining = processes.ToDictionary(p => p.Name, p => p.Burst);
            var startTimes = processes.ToDictionary(p => p.Name, _ => -1);

            var queue = new Queue<ProcessInfo>();
            int time = 0;

            void EnqueueArrived()
            {
                while (pending.Count > 0 && pending[0].Arrival <= time)
                {
                    queue.Enqueue(pending[0]);
                    pending.RemoveAt(0);
                }
            }

            EnqueueArrived();

            while (queue.Count > 0 || pending.Count > 0)
            {
                if (queue.Count == 0)
                {
                    time = Math.Max(time, pending[0].Arrival);
                    EnqueueArrived();
                    continue;
                }

                var p = queue.Dequeue();

                if (startTimes[p.Name] == -1)
                    startTimes[p.Name] = Math.Max(time, p.Arrival);

                int startRun = Math.Max(time, p.Arrival);
                int run = Math.Min(remaining[p.Name], quantum);
                remaining[p.Name] -= run;
                time = startRun + run;
                int finishRun = time;

                res.GanttSegments.Add(new GanttSegment(p.Name.Replace("Process ", ""), startRun, finishRun, p.Color));

                EnqueueArrived();

                if (remaining[p.Name] > 0)
                {
                    queue.Enqueue(p);
                }
                else
                {
                    int finish = time;
                    int tat = finish - p.Arrival;
                    int wt = tat - p.Burst;

                    res.ProcessResults.Add(new ProcessResult
                    {
                        Id = p.Name.Replace("Process ", ""),
                        Arrival = p.Arrival,
                        Burst = p.Burst,
                        Start = startTimes[p.Name],
                        Finish = finish,
                        TAT = tat,
                        WT = wt,
                        Color = p.Color
                    });
                }
            }

            return res;
        }
    }

    public partial class Form1 : Form
    {
        private int processCounter = 1;
        private int timeQuantum = 1;

        public Form1()
        {
            InitializeComponent();

            // thing that makes it invisible at start
            labelDescription.Visible = false;
            labelTimeQuantum.Visible = false;
            numTimeQuantum.Visible = false;
            cpuDatagrid.Visible = false;
            lblGantt.Visible = false;
            panelGantt.Visible = false;
            this.AutoScroll = true;

            //for lables
            lbltextTAT.Visible = false;
            lbltextThrough.Visible = false;
            lbltxtWT.Visible = false;
            lbltxtCPU.Visible = false;
            lblTAT.Visible = false;
            lblCPU.Visible = false;
            lblWT.Visible = false;
            lblThrough.Visible = false;

            // no blank row for the table
            cpuDatagrid.AllowUserToAddRows = false;
            cpuDatagrid.EnableHeadersVisualStyles = false;
            cpuDatagrid.DefaultCellStyle.SelectionForeColor = Color.Black;

            //removes the autoscroll on both the gantt and datagrid (no im not touching the designer orias, it might break)
            panelGantt.AutoScroll = false;
            cpuDatagrid.ScrollBars = ScrollBars.None;
        }

        private void ColorizeProcessIDCell(int rowIndex, Color color)
        {

            var style = new DataGridViewCellStyle
            {
                BackColor = color
            };

            // a formula to compute brightness for the racist checker
            int brightness = (int)Math.Sqrt(
                color.R * color.R * .241 +
                color.G * color.G * .691 +
                color.B * color.B * .068);

            style.ForeColor = (brightness < 130) ? Color.White : Color.Black;


            style.SelectionBackColor = color;
            style.SelectionForeColor = style.ForeColor;

            var cell = cpuDatagrid.Rows[rowIndex].Cells[0];
            cell.Style = style;              
            cpuDatagrid.InvalidateCell(cell); 
        }

        //Method only calculates the metrics on the labels not the actual stuff
        private void CalculateMetrics()
        {
            int rows = cpuDatagrid.Rows.Count;
            if (rows == 0) return;

            double totalWT = 0;
            double totalTAT = 0;
            int totalBurst = 0;
            int earliestArrival = int.MaxValue;
            int latestFinish = 0;

            for (int i = 0; i < rows; i++)
            {
                int arrival = Convert.ToInt32(cpuDatagrid.Rows[i].Cells[1].Value);
                int burst = Convert.ToInt32(cpuDatagrid.Rows[i].Cells[2].Value);
                int finish = Convert.ToInt32(cpuDatagrid.Rows[i].Cells[4].Value);
                int tat = Convert.ToInt32(cpuDatagrid.Rows[i].Cells[5].Value);
                int wt = Convert.ToInt32(cpuDatagrid.Rows[i].Cells[6].Value);

                totalBurst += burst;
                totalWT += wt;
                totalTAT += tat;

                if (arrival < earliestArrival) earliestArrival = arrival;
                if (finish > latestFinish) latestFinish = finish;
            }

            double avgWT = totalWT / rows;
            double avgTAT = totalTAT / rows;

            double totalTime = latestFinish - earliestArrival;
            double cpuUtil = (totalBurst / totalTime) * 100.0;

            double throughput = rows / totalTime;

            lblWT.Text = avgWT.ToString("0.00");
            lblTAT.Text = avgTAT.ToString("0.00");
            lblCPU.Text = cpuUtil.ToString("0.00") + "%";
            lblThrough.Text = throughput.ToString("0.000");
        }

        private List<ProcessInfo> processes = new List<ProcessInfo>();


        //The method for the combo box
        private void comboAlgorithm_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = comboAlgorithm.SelectedItem.ToString();

            labelDescription.Visible = false;
            labelTimeQuantum.Visible = false;
            numTimeQuantum.Visible = false;

            switch (selected)
            {
                case "First Come First Serve":
                    labelDescription.Text = "Processes run in the order they arrive. No preemption.";
                    labelDescription.Visible = true;
                    break;

                case "Round Robin":
                    labelDescription.Text = "Each process gets a fixed time quantum. Preemptive and fair.";
                    labelDescription.Visible = true;

                    labelTimeQuantum.Visible = true;
                    numTimeQuantum.Visible = true;
                    break;

                case "Shortest Job First":
                    labelDescription.Text = "Runs the process with the shortest CPU burst next. Non-preemptive.";
                    labelDescription.Visible = true;
                    break;

                case "Shortest Remaining Time First":
                    labelDescription.Text = "Preemptive SJF: always picks the process with the smallest remaining time.";
                    labelDescription.Visible = true;
                    break;
            }
        }

        //a missclick im too scared to correct
        private void panelAdd_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAddProcess_Click(object sender, EventArgs e)
        {
            panelAdd.Visible = true;
            panelAdd.BringToFront();

            numArrivalTime.Value = 0;
            numBurstTime.Value = 1;
            panelColorPreview.BackColor = Color.White;
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                panelColorPreview.BackColor = colorDialog1.Color;
            }
        }

        //process maker, 
        private void btnSubmitProcess_Click(object sender, EventArgs e)
        {
            ProcessInfo info = new ProcessInfo()
            {
                Name = $"Process {processCounter}",
                Arrival = (int)numArrivalTime.Value,
                Burst = (int)numBurstTime.Value,
                Color = panelColorPreview.BackColor
            };

            processes.Add(info);

            Panel card = new Panel();
            card.Width = 170;
            card.Height = 70;
            card.Margin = new Padding((flowProcesses.Width - card.Width) / 2, 5, 0, 5);
            card.BorderStyle = BorderStyle.FixedSingle;

            Panel colorBox = new Panel();
            colorBox.BackColor = info.Color;
            colorBox.Width = 40;
            colorBox.Height = 40;
            colorBox.Location = new Point(10, 15);
            card.Controls.Add(colorBox);

            Label lblName = new Label();
            lblName.Text = info.Name;
            lblName.Location = new Point(60, 5);
            card.Controls.Add(lblName);


            Label lblArrival = new Label();
            lblArrival.Text = $"Arrival Time: {info.Arrival}";
            lblArrival.Location = new Point(60, 25);
            card.Controls.Add(lblArrival);

            Label lblBurst = new Label();
            lblBurst.Text = $"Burst Time: {info.Burst}";
            lblBurst.Location = new Point(60, 45);
            card.Controls.Add(lblBurst);


            lblName.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblArrival.Font = new Font("Segoe UI", 10);
            lblBurst.Font = new Font("Segoe UI", 10);

            flowProcesses.Controls.Add(card);

            processCounter++;

            panelAdd.Visible = false;
        }

        //Clears all processes and resets everything
        private void btnClearProcesses_Click(object sender, EventArgs e)
        {
            flowProcesses.Controls.Clear();
            processes.Clear();
            processCounter = 1;
            cpuDatagrid.Rows.Clear();
            AdjustCpuDataGridHeight();   
            cpuDatagrid.Visible = false;
            lblGantt.Visible = false;
            panelGantt.Visible = false;

            lbltextTAT.Visible = false;
            lbltextThrough.Visible = false;
            lbltxtWT.Visible = false;
            lbltxtCPU.Visible = false;
            lblTAT.Visible = false;
            lblCPU.Visible = false;
            lblWT.Visible = false;
            lblThrough.Visible = false;
        }

        private void numTimeQuantum_ValueChanged(object sender, EventArgs e)
        {
            timeQuantum = (int)numTimeQuantum.Value;
        }


        //The everything method
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            cpuDatagrid.Rows.Clear();
            AdjustCpuDataGridHeight();

            if (processes.Count == 0)
            {
                MessageBox.Show("No processes to simulate!");
                return;
            }

            string selected = comboAlgorithm.SelectedItem?.ToString();
            if (selected == null)
            {
                MessageBox.Show("Please select a CPU scheduling algorithm.");
                return;
            }

            IScheduler scheduler = selected switch
            {
                "First Come First Serve" => new FcfsScheduler(),
                "Shortest Job First" => new SjfScheduler(),
                "Shortest Remaining Time First" => new SrtfScheduler(),
                "Round Robin" => new RrScheduler(),
                _ => throw new NotSupportedException("Selected algorithm is not supported")
            };

            var result = scheduler.Run(processes, timeQuantum);

            // Populate datagrid using scheduler results (keeps UI code separated from algorithm)
            cpuDatagrid.Rows.Clear();
            foreach (var pr in result.ProcessResults)
            {
                cpuDatagrid.Rows.Add(
                    pr.Id,
                    pr.Arrival,
                    pr.Burst,
                    pr.Start,
                    pr.Finish,
                    pr.TAT,
                    pr.WT
                );
                int rowIndex = cpuDatagrid.Rows.Count - 1;
                ColorizeProcessIDCell(rowIndex, pr.Color);
            }

            DrawGantt(result.GanttSegments);

            AdjustCpuDataGridHeight();

            cpuDatagrid.Visible = true;
            lblGantt.Visible = true;
            panelGantt.Visible = true;

            CalculateMetrics();

            lbltextTAT.Visible = true;
            lbltextThrough.Visible = true;
            lbltxtWT.Visible = true;
            lbltxtCPU.Visible = true;
            lblTAT.Visible = true;
            lblCPU.Visible = true;
            lblWT.Visible = true;
            lblThrough.Visible = true;
        }

        private void btnClearProcess_Click(object sender, EventArgs e)
        {
            panelAdd.Visible = false;

        }

        private void DrawGantt(List<GanttSegment> segments)
        {
            panelGantt.Controls.Clear();
            panelGantt.Refresh();

            if (segments == null || segments.Count == 0)
                return;

            var ordered = segments.OrderBy(s => s.Start).ToList();
            int totalTime = Math.Max(1, ordered.Max(s => s.Finish));

            var segmentsWithIdle = new List<GanttSegment>();
            int cursor = 0;
            foreach (var s in ordered)
            {
                if (s.Start > cursor)
                    segmentsWithIdle.Add(new GanttSegment("Idle", cursor, s.Start, Color.DarkGray));

                segmentsWithIdle.Add(s);
                cursor = Math.Max(cursor, s.Finish);
            }
            if (cursor < totalTime)
                segmentsWithIdle.Add(new GanttSegment("Idle", cursor, totalTime, Color.DarkGray));

            //layout parameters for the Gantt Chart
            int leftMargin = 10;
            int rightMargin = 20;
            int trackTop = 10;
            int trackHeight = 40;

            double availableWidth = Math.Max(1, panelGantt.ClientSize.Width - leftMargin - rightMargin);
            double scale = Math.Max(1.0, availableWidth / (double)totalTime);

            // Add each segment panel
            foreach (var seg in segmentsWithIdle)
            {
                int left = leftMargin + (int)Math.Round(seg.Start * scale);
                int width = Math.Max(1, (int)Math.Round((seg.Finish - seg.Start) * scale));

                var segPanel = new Panel
                {
                    Left = left,
                    Top = trackTop,
                    Width = width,
                    Height = trackHeight,
                    BackColor = seg.Color,
                    BorderStyle = BorderStyle.FixedSingle
                };

                var lbl = new Label
                {
                    Text = seg.Name,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent,
                    AutoEllipsis = true
                };

                int brightness = (int)Math.Sqrt(
                    seg.Color.R * seg.Color.R * .241 +
                    seg.Color.G * seg.Color.G * .691 +
                    seg.Color.B * seg.Color.B * .068);
                lbl.ForeColor = (brightness < 130) ? Color.White : Color.Black;

                segPanel.Controls.Add(lbl);
                panelGantt.Controls.Add(segPanel);
            }
            
            //Time slices adder
            var placedTicks = new HashSet<int>();
            int tickTop = trackTop + trackHeight + 6;

            foreach (var seg in segmentsWithIdle)
            {
                if (placedTicks.Add(seg.Start))
                {
                    var tick = new Label
                    {
                        Text = seg.Start.ToString(),
                        AutoSize = true,
                        Top = tickTop,
                        Left = leftMargin + (int)Math.Round(seg.Start * scale) - 6,
                        ForeColor = Color.Black,
                        BackColor = Color.Transparent
                    };
                    panelGantt.Controls.Add(tick);
                }
            }

            if (placedTicks.Add(totalTime))
            {
                var tickEnd = new Label
                {
                    Text = totalTime.ToString(),
                    AutoSize = true,
                    Top = tickTop,
                    Left = leftMargin + (int)Math.Round(totalTime * scale) - 6,
                    ForeColor = Color.Black,
                    BackColor = Color.Transparent
                };
                panelGantt.Controls.Add(tickEnd);
            }
        }

        private void AdjustCpuDataGridHeight()
        {
            int headerHeight = cpuDatagrid.ColumnHeadersVisible ? cpuDatagrid.ColumnHeadersHeight : 0;

            int rows = cpuDatagrid.Rows.Count;
            int rowHeight = cpuDatagrid.RowTemplate?.Height ?? 22;

            int totalRowsHeight = 0;
            foreach (DataGridViewRow r in cpuDatagrid.Rows)
            {
                totalRowsHeight += (r.Height > 0 ? r.Height : rowHeight);
            }

            int padding = 4;

            cpuDatagrid.Height = headerHeight + totalRowsHeight + padding;

            cpuDatagrid.ScrollBars = ScrollBars.None;
        }
    }
}

