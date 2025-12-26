namespace GTOSapp
{
    partial class HomeForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabOverview = new System.Windows.Forms.TabPage();
            this.tabDistributions = new System.Windows.Forms.TabPage();
            this.chartPlayers = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartMatches = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartDistribution = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tabs.SuspendLayout();
            this.tabOverview.SuspendLayout();
            this.tabDistributions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPlayers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMatches)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDistribution)).BeginInit();
            this.SuspendLayout();
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.tabOverview);
            this.tabs.Controls.Add(this.tabDistributions);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Location = new System.Drawing.Point(0, 0);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(800, 560);
            this.tabs.TabIndex = 1;
            // 
            // tabOverview
            // 
            this.tabOverview.Controls.Add(this.chartMatches);
            this.tabOverview.Controls.Add(this.chartPlayers);
            this.tabOverview.Location = new System.Drawing.Point(4, 25);
            this.tabOverview.Name = "tabOverview";
            this.tabOverview.Padding = new System.Windows.Forms.Padding(3);
            this.tabOverview.Size = new System.Drawing.Size(792, 531);
            this.tabOverview.TabIndex = 0;
            this.tabOverview.Text = "Overview";
            this.tabOverview.UseVisualStyleBackColor = true;
            // 
            // tabDistributions
            // 
            this.tabDistributions.Controls.Add(this.chartDistribution);
            this.tabDistributions.Location = new System.Drawing.Point(4, 25);
            this.tabDistributions.Name = "tabDistributions";
            this.tabDistributions.Padding = new System.Windows.Forms.Padding(3);
            this.tabDistributions.Size = new System.Drawing.Size(792, 531);
            this.tabDistributions.TabIndex = 1;
            this.tabDistributions.Text = "Distributions";
            this.tabDistributions.UseVisualStyleBackColor = true;
            // 
            // chartPlayers
            // 
            chartArea2.Name = "ChartArea1";
            this.chartPlayers.ChartAreas.Add(chartArea2);
            this.chartPlayers.Dock = System.Windows.Forms.DockStyle.Top;
            legend2.Name = "Legend1";
            this.chartPlayers.Legends.Add(legend2);
            this.chartPlayers.Location = new System.Drawing.Point(3, 3);
            this.chartPlayers.MaximumSize = new System.Drawing.Size(0, 250);
            this.chartPlayers.Name = "chartPlayers";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartPlayers.Series.Add(series2);
            this.chartPlayers.Size = new System.Drawing.Size(786, 250);
            this.chartPlayers.TabIndex = 0;
            this.chartPlayers.Text = "chart1";
            // 
            // chartMatches
            // 
            chartArea1.Name = "ChartArea1";
            this.chartMatches.ChartAreas.Add(chartArea1);
            this.chartMatches.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartMatches.Legends.Add(legend1);
            this.chartMatches.Location = new System.Drawing.Point(3, 253);
            this.chartMatches.Name = "chartMatches";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartMatches.Series.Add(series1);
            this.chartMatches.Size = new System.Drawing.Size(786, 275);
            this.chartMatches.TabIndex = 1;
            this.chartMatches.Text = "chart1";
            // 
            // chartDistribution
            // 
            chartArea3.Name = "ChartArea1";
            this.chartDistribution.ChartAreas.Add(chartArea3);
            this.chartDistribution.Dock = System.Windows.Forms.DockStyle.Fill;
            legend3.Name = "Legend1";
            this.chartDistribution.Legends.Add(legend3);
            this.chartDistribution.Location = new System.Drawing.Point(3, 3);
            this.chartDistribution.Name = "chartDistribution";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartDistribution.Series.Add(series3);
            this.chartDistribution.Size = new System.Drawing.Size(786, 525);
            this.chartDistribution.TabIndex = 0;
            this.chartDistribution.Text = "chart1";
            this.chartDistribution.Click += new System.EventHandler(this.chartDistributions_Click);
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 560);
            this.Controls.Add(this.tabs);
            this.Name = "HomeForm";
            this.Text = "HomeForm";
            this.tabs.ResumeLayout(false);
            this.tabOverview.ResumeLayout(false);
            this.tabDistributions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartPlayers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMatches)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDistribution)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabDistributions;
        private System.Windows.Forms.TabPage tabOverview;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPlayers;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMatches;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDistribution;
    }
}