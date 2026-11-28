using System.Windows.Forms;

namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        public Panel topBanner, toolbarPanel;
        public Button btnStartCamera, btnStopCamera, btnLoadImage, btnSaveFaces;
        public Label lblStatusBadge;
        public SplitContainer splitContainer;
        public PictureBox pbView;
        public ListView lvFaces;
        public Label lblFacesTitle;
        public StatusStrip statusStrip;
        public ToolStripStatusLabel statusText, statusCount, statusStudent;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.topBanner = new Panel();
            this.toolbarPanel = new Panel();
            this.splitContainer = new SplitContainer();
            this.pbView = new PictureBox();
            this.lvFaces = new ListView();
            this.statusStrip = new StatusStrip();
            this.statusText = new ToolStripStatusLabel();
            this.statusCount = new ToolStripStatusLabel();
            this.statusStudent = new ToolStripStatusLabel();

            BuildTopPanels();
            BuildMainSplit();

            this.statusStrip.Items.AddRange(new ToolStripItem[] { this.statusText, this.statusCount, this.statusStudent });
            this.statusText.Spring = true;
            this.statusText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusText.Text = "Hazır | Kamera başlatabilir veya analiz için resim yükleyebilirsiniz.";
            this.statusCount.Text = "Algılanan Yüz: 0";
            this.statusStudent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.statusStudent.Text = "Mustafa Murat Hilaloğlu (240541025) - YMH219";

            this.ClientSize = new System.Drawing.Size(960, 640);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.toolbarPanel);
            this.Controls.Add(this.topBanner);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(860, 520);
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "YMH219 - OpenCV ile Yüz Algılama ve Tanıma (Mustafa Murat Hilaloğlu)";
            this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);
        }
    }
}
