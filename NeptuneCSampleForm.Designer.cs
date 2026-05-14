namespace NeptuneCSample_CSharp
{
    partial class NeptuneCSampleForm
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NeptuneCSampleForm));
            this.m_btnPlay = new System.Windows.Forms.Button();
            this.m_btnStop = new System.Windows.Forms.Button();
            this.m_btnCapture = new System.Windows.Forms.Button();
            this.m_TimerReceiveFPS = new System.Windows.Forms.Timer(this.components);
            this.m_TimerReceiveFrame = new System.Windows.Forms.Timer(this.components);
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.ffff = new System.Windows.Forms.PictureBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel_WorkCood = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel_RunIdle = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelOK = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerStatus = new System.Windows.Forms.Timer(this.components);
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.radio100 = new System.Windows.Forms.RadioButton();
            this.radio200 = new System.Windows.Forms.RadioButton();
            this.radio400 = new System.Windows.Forms.RadioButton();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.radioFull = new System.Windows.Forms.RadioButton();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.Cam1 = new System.Windows.Forms.PictureBox();
            this.imageBox1 = new Emgu.CV.UI.ImageBox();
            this.Cam2 = new Emgu.CV.UI.ImageBox();
            this.MainCameraPictureBox = new Emgu.CV.UI.ImageBox();
            this.trackBar1 = new System.Windows.Forms.TrackBar();
            this.label18 = new System.Windows.Forms.Label();
            this.checkBoxCircleDectect = new System.Windows.Forms.CheckBox();
            this.trackBarCanny = new System.Windows.Forms.TrackBar();
            this.trackBarMinRadi = new System.Windows.Forms.TrackBar();
            this.trackBarDeltaRadi = new System.Windows.Forms.TrackBar();
            this.button4 = new System.Windows.Forms.Button();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.chkYoloTest = new System.Windows.Forms.CheckBox();
            this.btn_SwitchImage = new System.Windows.Forms.Button();
            this.timerYolo = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.YoloRepeat = new System.Windows.Forms.CheckBox();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.chkboxLuuvitrichong = new System.Windows.Forms.CheckBox();
            this.bntSaveData = new System.Windows.Forms.Button();
            this.combONNXFile = new System.Windows.Forms.ComboBox();
            this.button11 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.button16 = new System.Windows.Forms.Button();
            this.button17 = new System.Windows.Forms.Button();
            this.button18 = new System.Windows.Forms.Button();
            this.button19 = new System.Windows.Forms.Button();
            this.button20 = new System.Windows.Forms.Button();
            this.button21 = new System.Windows.Forms.Button();
            this.button22 = new System.Windows.Forms.Button();
            this.button23 = new System.Windows.Forms.Button();
            this.button24 = new System.Windows.Forms.Button();
            this.button25 = new System.Windows.Forms.Button();
            this.button26 = new System.Windows.Forms.Button();
            this.button27 = new System.Windows.Forms.Button();
            this.button28 = new System.Windows.Forms.Button();
            this.button29 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Descri = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.XX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.YY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ZZ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.goToToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.savePositionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addPositionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DeletetoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button10 = new System.Windows.Forms.Button();
            this.btnVetebao = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label28 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.tb_Zsoitot = new System.Windows.Forms.TextBox();
            this.tb_Zchuanbicam = new System.Windows.Forms.TextBox();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.checkBoxBuKim = new System.Windows.Forms.CheckBox();
            this.buttonToCam = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.buttonHome = new System.Windows.Forms.Button();
            this.label27 = new System.Windows.Forms.Label();
            this.A = new System.Windows.Forms.Label();
            this.buttonNha = new System.Windows.Forms.Button();
            this.buttonHut = new System.Windows.Forms.Button();
            this.chkboxAnnotaion = new System.Windows.Forms.CheckBox();
            this.checkBoxLuuViTri = new System.Windows.Forms.CheckBox();
            this.label26 = new System.Windows.Forms.Label();
            this.LuuViTriBanChong = new System.Windows.Forms.Label();
            this.buttonLuuViTriTeBao = new System.Windows.Forms.Button();
            this.buttonLuuViTriBanChong = new System.Windows.Forms.Button();
            this.textBoxViTriTeBao = new System.Windows.Forms.TextBox();
            this.textBoxViTriBanChong = new System.Windows.Forms.TextBox();
            this.checkBoxRepeatFindCenter = new System.Windows.Forms.CheckBox();
            this.button2 = new System.Windows.Forms.Button();
            this.buttonProbZ = new System.Windows.Forms.Button();
            this.labelCameraTiltCorrectionY = new System.Windows.Forms.Label();
            this.comboBoxSendText = new System.Windows.Forms.ComboBox();
            this.labelCameraTiltCorrectionX = new System.Windows.Forms.Label();
            this.radio20 = new System.Windows.Forms.RadioButton();
            this.buttonGetText = new System.Windows.Forms.Button();
            this.checkBoxMoveCross = new System.Windows.Forms.CheckBox();
            this.buttonWorkHome = new System.Windows.Forms.Button();
            this.buttonSoiLo = new System.Windows.Forms.Button();
            this.buttonSetHome = new System.Windows.Forms.Button();
            this.buttonUnlock = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.radioButton6 = new System.Windows.Forms.RadioButton();
            this.radioButton5 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.label23 = new System.Windows.Forms.Label();
            this.ZpButon = new System.Windows.Forms.Button();
            this.ZnButon = new System.Windows.Forms.Button();
            this.label22 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.radio001 = new System.Windows.Forms.RadioButton();
            this.label20 = new System.Windows.Forms.Label();
            this.radio005 = new System.Windows.Forms.RadioButton();
            this.label21 = new System.Windows.Forms.Label();
            this.MotionModeLabel = new System.Windows.Forms.Label();
            this.radio05 = new System.Windows.Forms.RadioButton();
            this.radio02 = new System.Windows.Forms.RadioButton();
            this.radio01 = new System.Windows.Forms.RadioButton();
            this.radio10 = new System.Windows.Forms.RadioButton();
            this.radio1 = new System.Windows.Forms.RadioButton();
            this.XnButon = new System.Windows.Forms.Button();
            this.YpButon = new System.Windows.Forms.Button();
            this.YnButon = new System.Windows.Forms.Button();
            this.XpButon = new System.Windows.Forms.Button();
            this.OpenComButton = new System.Windows.Forms.Button();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.m_ckAutoScroll = new System.Windows.Forms.CheckBox();
            this.m_btnClearList = new System.Windows.Forms.Button();
            this.m_listLog = new System.Windows.Forms.ListView();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.m_btnShot = new System.Windows.Forms.Button();
            this.m_edMultiShotCnt = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.m_cbAcquisitionMode = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.m_btnStackedROI = new System.Windows.Forms.Button();
            this.m_btnATLLedControl = new System.Windows.Forms.Button();
            this.m_btnThermalControl = new System.Windows.Forms.Button();
            this.m_btnLUT = new System.Windows.Forms.Button();
            this.m_btnAutoFocus = new System.Windows.Forms.Button();
            this.m_btnGrab = new System.Windows.Forms.Button();
            this.m_btnUserSet = new System.Windows.Forms.Button();
            this.m_btnSIOControl = new System.Windows.Forms.Button();
            this.m_btnFrameSave = new System.Windows.Forms.Button();
            this.m_btnResolution = new System.Windows.Forms.Button();
            this.m_btnControl = new System.Windows.Forms.Button();
            this.m_btnStrobe = new System.Windows.Forms.Button();
            this.m_btnTrigger = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.m_edFPS = new System.Windows.Forms.TextBox();
            this.m_stcReceiveFrame = new System.Windows.Forms.Label();
            this.m_btnFpsApply = new System.Windows.Forms.Button();
            this.m_cb1394FPS = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.m_stcReceiveFps = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.m_ckMirror = new System.Windows.Forms.CheckBox();
            this.m_ckFlip = new System.Windows.Forms.CheckBox();
            this.m_ckFit = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.m_cbBayerLayout = new System.Windows.Forms.ComboBox();
            this.m_cbPixelFormat = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.m_cbBayerConvert = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.m_btnRefresh = new System.Windows.Forms.Button();
            this.m_cbCameraList = new System.Windows.Forms.ComboBox();
            this.m_btnFeature = new System.Windows.Forms.Button();
            this.tabControlAnotation = new System.Windows.Forms.TabControl();
            this.button30 = new System.Windows.Forms.Button();
            this.chkBoxRealTimeYolo = new System.Windows.Forms.CheckBox();
            this.Cam3 = new Emgu.CV.UI.ImageBox();
            this.tb_CameraOrder = new System.Windows.Forms.TextBox();
            this.label29 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button31 = new System.Windows.Forms.Button();
            this.button32 = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.button33 = new System.Windows.Forms.Button();
            this.button34 = new System.Windows.Forms.Button();
            this.button35 = new System.Windows.Forms.Button();
            this.label32 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ffff)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.groupBox8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Cam1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cam2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MainCameraPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarCanny)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMinRadi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarDeltaRadi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox10.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.m_edMultiShotCnt)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabControlAnotation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Cam3)).BeginInit();
            this.SuspendLayout();
            // 
            // m_btnPlay
            // 
            this.m_btnPlay.Location = new System.Drawing.Point(542, 618);
            this.m_btnPlay.Name = "m_btnPlay";
            this.m_btnPlay.Size = new System.Drawing.Size(64, 25);
            this.m_btnPlay.TabIndex = 1;
            this.m_btnPlay.Text = "Start";
            this.m_btnPlay.UseVisualStyleBackColor = true;
            this.m_btnPlay.Click += new System.EventHandler(this.m_btnPlay_Click);
            // 
            // m_btnStop
            // 
            this.m_btnStop.Location = new System.Drawing.Point(621, 618);
            this.m_btnStop.Name = "m_btnStop";
            this.m_btnStop.Size = new System.Drawing.Size(64, 25);
            this.m_btnStop.TabIndex = 2;
            this.m_btnStop.Text = "Stop";
            this.m_btnStop.UseVisualStyleBackColor = true;
            this.m_btnStop.Click += new System.EventHandler(this.m_btnStop_Click);
            // 
            // m_btnCapture
            // 
            this.m_btnCapture.Location = new System.Drawing.Point(5, 107);
            this.m_btnCapture.Name = "m_btnCapture";
            this.m_btnCapture.Size = new System.Drawing.Size(105, 25);
            this.m_btnCapture.TabIndex = 2;
            this.m_btnCapture.Text = "Capture";
            this.m_btnCapture.UseVisualStyleBackColor = true;
            this.m_btnCapture.Click += new System.EventHandler(this.m_btnCapture_Click);
            // 
            // m_TimerReceiveFPS
            // 
            this.m_TimerReceiveFPS.Enabled = true;
            this.m_TimerReceiveFPS.Interval = 1000;
            this.m_TimerReceiveFPS.Tick += new System.EventHandler(this.m_TimerReceiveFPS_Tick);
            // 
            // m_TimerReceiveFrame
            // 
            this.m_TimerReceiveFrame.Tick += new System.EventHandler(this.m_TimerReceiveFrame_Tick);
            // 
            // serialPort1
            // 
            this.serialPort1.BaudRate = 115200;
            this.serialPort1.PortName = "COM3";
            this.serialPort1.WriteTimeout = 1000;
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived_1);
            // 
            // ffff
            // 
            this.ffff.Location = new System.Drawing.Point(12, 12);
            this.ffff.Name = "ffff";
            this.ffff.Size = new System.Drawing.Size(400, 300);
            this.ffff.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ffff.TabIndex = 0;
            this.ffff.TabStop = false;
            this.ffff.LoadCompleted += new System.ComponentModel.AsyncCompletedEventHandler(this.m_stcDisplayWnd_LoadCompleted);
            this.ffff.BackgroundImageChanged += new System.EventHandler(this.m_stcDisplayWnd_BackgroundImageChanged);
            this.ffff.VisibleChanged += new System.EventHandler(this.m_stcDisplayWnd_VisibleChanged);
            this.ffff.Paint += new System.Windows.Forms.PaintEventHandler(this.m_stcDisplayWnd_Paint);
            this.ffff.Validated += new System.EventHandler(this.m_stcDisplayWnd_Validated);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel_WorkCood,
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel_RunIdle,
            this.toolStripStatusLabel2,
            this.toolStripStatusLabelOK});
            this.statusStrip1.Location = new System.Drawing.Point(0, 840);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1665, 22);
            this.statusStrip1.TabIndex = 17;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel_WorkCood
            // 
            this.toolStripStatusLabel_WorkCood.Name = "toolStripStatusLabel_WorkCood";
            this.toolStripStatusLabel_WorkCood.Size = new System.Drawing.Size(28, 17);
            this.toolStripStatusLabel_WorkCood.Text = "XYZ";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(10, 17);
            this.toolStripStatusLabel1.Text = "|";
            // 
            // toolStripStatusLabel_RunIdle
            // 
            this.toolStripStatusLabel_RunIdle.Name = "toolStripStatusLabel_RunIdle";
            this.toolStripStatusLabel_RunIdle.Size = new System.Drawing.Size(17, 17);
            this.toolStripStatusLabel_RunIdle.Text = "Id";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(10, 17);
            this.toolStripStatusLabel2.Text = "|";
            // 
            // toolStripStatusLabelOK
            // 
            this.toolStripStatusLabelOK.Name = "toolStripStatusLabelOK";
            this.toolStripStatusLabelOK.Size = new System.Drawing.Size(28, 17);
            this.toolStripStatusLabelOK.Text = "OK?";
            // 
            // timerStatus
            // 
            this.timerStatus.Enabled = true;
            this.timerStatus.Interval = 200;
            this.timerStatus.Tick += new System.EventHandler(this.timerStatus_Tick);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(12, 621);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(400, 57);
            this.richTextBox1.TabIndex = 18;
            this.richTextBox1.Text = "";
            // 
            // radio100
            // 
            this.radio100.AutoSize = true;
            this.radio100.Location = new System.Drawing.Point(11, 19);
            this.radio100.Name = "radio100";
            this.radio100.Size = new System.Drawing.Size(43, 17);
            this.radio100.TabIndex = 21;
            this.radio100.Text = "100";
            this.radio100.UseVisualStyleBackColor = true;
            // 
            // radio200
            // 
            this.radio200.AutoSize = true;
            this.radio200.Checked = true;
            this.radio200.Location = new System.Drawing.Point(56, 19);
            this.radio200.Name = "radio200";
            this.radio200.Size = new System.Drawing.Size(43, 17);
            this.radio200.TabIndex = 20;
            this.radio200.TabStop = true;
            this.radio200.Text = "200";
            this.radio200.UseVisualStyleBackColor = true;
            this.radio200.CheckedChanged += new System.EventHandler(this.radio200_CheckedChanged);
            // 
            // radio400
            // 
            this.radio400.AutoSize = true;
            this.radio400.Location = new System.Drawing.Point(102, 19);
            this.radio400.Name = "radio400";
            this.radio400.Size = new System.Drawing.Size(43, 17);
            this.radio400.TabIndex = 19;
            this.radio400.Text = "400";
            this.radio400.UseVisualStyleBackColor = true;
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.radioFull);
            this.groupBox8.Controls.Add(this.radio400);
            this.groupBox8.Controls.Add(this.radio100);
            this.groupBox8.Controls.Add(this.radio200);
            this.groupBox8.Location = new System.Drawing.Point(987, 527);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(204, 49);
            this.groupBox8.TabIndex = 22;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Zoom Scale";
            // 
            // radioFull
            // 
            this.radioFull.AutoSize = true;
            this.radioFull.Location = new System.Drawing.Point(145, 19);
            this.radioFull.Name = "radioFull";
            this.radioFull.Size = new System.Drawing.Size(41, 17);
            this.radioFull.TabIndex = 22;
            this.radioFull.Text = "Full";
            this.radioFull.UseVisualStyleBackColor = true;
            // 
            // timer1
            // 
            this.timer1.Interval = 5000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(1162, 579);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(41, 13);
            this.label17.TabIndex = 28;
            this.label17.Text = "label17";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(1115, 579);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(41, 13);
            this.label16.TabIndex = 27;
            this.label16.Text = "label16";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(1068, 579);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(41, 13);
            this.label15.TabIndex = 26;
            this.label15.Text = "label15";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(1012, 579);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(41, 13);
            this.label14.TabIndex = 25;
            this.label14.Text = "label14";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(965, 579);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(41, 13);
            this.label13.TabIndex = 24;
            this.label13.Text = "label13";
            // 
            // Cam1
            // 
            this.Cam1.Location = new System.Drawing.Point(12, 12);
            this.Cam1.Name = "Cam1";
            this.Cam1.Size = new System.Drawing.Size(400, 300);
            this.Cam1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Cam1.TabIndex = 29;
            this.Cam1.TabStop = false;
            // 
            // imageBox1
            // 
            this.imageBox1.Location = new System.Drawing.Point(12, 12);
            this.imageBox1.Name = "imageBox1";
            this.imageBox1.Size = new System.Drawing.Size(400, 305);
            this.imageBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imageBox1.TabIndex = 2;
            this.imageBox1.TabStop = false;
            // 
            // Cam2
            // 
            this.Cam2.Location = new System.Drawing.Point(12, 318);
            this.Cam2.Name = "Cam2";
            this.Cam2.Size = new System.Drawing.Size(400, 305);
            this.Cam2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Cam2.TabIndex = 30;
            this.Cam2.TabStop = false;
            // 
            // MainCameraPictureBox
            // 
            this.MainCameraPictureBox.InitialImage = null;
            this.MainCameraPictureBox.Location = new System.Drawing.Point(836, 22);
            this.MainCameraPictureBox.Name = "MainCameraPictureBox";
            this.MainCameraPictureBox.Size = new System.Drawing.Size(500, 500);
            this.MainCameraPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.MainCameraPictureBox.TabIndex = 31;
            this.MainCameraPictureBox.TabStop = false;
            this.MainCameraPictureBox.Click += new System.EventHandler(this.MainCameraPictureBox_Click_1);
            // 
            // trackBar1
            // 
            this.trackBar1.Location = new System.Drawing.Point(836, 531);
            this.trackBar1.Maximum = 20;
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(104, 45);
            this.trackBar1.TabIndex = 32;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(840, 563);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(41, 13);
            this.label18.TabIndex = 33;
            this.label18.Text = "label18";
            // 
            // checkBoxCircleDectect
            // 
            this.checkBoxCircleDectect.AutoSize = true;
            this.checkBoxCircleDectect.Location = new System.Drawing.Point(843, 606);
            this.checkBoxCircleDectect.Name = "checkBoxCircleDectect";
            this.checkBoxCircleDectect.Size = new System.Drawing.Size(85, 17);
            this.checkBoxCircleDectect.TabIndex = 34;
            this.checkBoxCircleDectect.Text = "Apply Canny";
            this.checkBoxCircleDectect.UseVisualStyleBackColor = true;
            // 
            // trackBarCanny
            // 
            this.trackBarCanny.Location = new System.Drawing.Point(843, 629);
            this.trackBarCanny.Maximum = 20;
            this.trackBarCanny.Name = "trackBarCanny";
            this.trackBarCanny.Size = new System.Drawing.Size(104, 45);
            this.trackBarCanny.TabIndex = 35;
            this.trackBarCanny.Value = 4;
            // 
            // trackBarMinRadi
            // 
            this.trackBarMinRadi.Location = new System.Drawing.Point(937, 629);
            this.trackBarMinRadi.Maximum = 20;
            this.trackBarMinRadi.Name = "trackBarMinRadi";
            this.trackBarMinRadi.Size = new System.Drawing.Size(104, 45);
            this.trackBarMinRadi.TabIndex = 36;
            this.trackBarMinRadi.Value = 4;
            // 
            // trackBarDeltaRadi
            // 
            this.trackBarDeltaRadi.Location = new System.Drawing.Point(1028, 629);
            this.trackBarDeltaRadi.Maximum = 20;
            this.trackBarDeltaRadi.Name = "trackBarDeltaRadi";
            this.trackBarDeltaRadi.Size = new System.Drawing.Size(104, 45);
            this.trackBarDeltaRadi.TabIndex = 37;
            this.trackBarDeltaRadi.Value = 4;
            // 
            // button4
            // 
            this.button4.Image = ((System.Drawing.Image)(resources.GetObject("button4.Image")));
            this.button4.Location = new System.Drawing.Point(1315, 542);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(21, 24);
            this.button4.TabIndex = 25;
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(12, 427);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(30, 24);
            this.label24.TabIndex = 31;
            this.label24.Text = "X-";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(12, 139);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(33, 24);
            this.label25.TabIndex = 31;
            this.label25.Text = "Y+";
            // 
            // chkYoloTest
            // 
            this.chkYoloTest.AutoSize = true;
            this.chkYoloTest.Location = new System.Drawing.Point(1196, 605);
            this.chkYoloTest.Name = "chkYoloTest";
            this.chkYoloTest.Size = new System.Drawing.Size(67, 17);
            this.chkYoloTest.TabIndex = 38;
            this.chkYoloTest.Text = "Yolo test";
            this.chkYoloTest.UseVisualStyleBackColor = true;
            this.chkYoloTest.CheckedChanged += new System.EventHandler(this.chkYoloTest_CheckedChanged);
            // 
            // btn_SwitchImage
            // 
            this.btn_SwitchImage.Location = new System.Drawing.Point(1229, 629);
            this.btn_SwitchImage.Name = "btn_SwitchImage";
            this.btn_SwitchImage.Size = new System.Drawing.Size(75, 23);
            this.btn_SwitchImage.TabIndex = 39;
            this.btn_SwitchImage.Text = "button5";
            this.btn_SwitchImage.UseVisualStyleBackColor = true;
            this.btn_SwitchImage.Click += new System.EventHandler(this.SwitchImage_Click);
            // 
            // timerYolo
            // 
            this.timerYolo.Interval = 1000;
            this.timerYolo.Tick += new System.EventHandler(this.timerYolo_Tick);
            // 
            // timer2
            // 
            this.timer2.Interval = 1000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // YoloRepeat
            // 
            this.YoloRepeat.AutoSize = true;
            this.YoloRepeat.Location = new System.Drawing.Point(1269, 606);
            this.YoloRepeat.Name = "YoloRepeat";
            this.YoloRepeat.Size = new System.Drawing.Size(85, 17);
            this.YoloRepeat.TabIndex = 40;
            this.YoloRepeat.Text = "Yolo Repeat";
            this.YoloRepeat.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(1381, 49);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(27, 28);
            this.button5.TabIndex = 41;
            this.button5.Text = "01";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button9_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(1414, 49);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(27, 28);
            this.button6.TabIndex = 42;
            this.button6.Text = "02";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button9_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(1447, 49);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(27, 28);
            this.button7.TabIndex = 43;
            this.button7.Text = "03";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button9_Click);
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(1480, 49);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(27, 28);
            this.button8.TabIndex = 44;
            this.button8.Text = "04";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button9_Click);
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(1513, 49);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(27, 28);
            this.button9.TabIndex = 45;
            this.button9.Text = "05";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // chkboxLuuvitrichong
            // 
            this.chkboxLuuvitrichong.AutoSize = true;
            this.chkboxLuuvitrichong.Checked = true;
            this.chkboxLuuvitrichong.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkboxLuuvitrichong.Location = new System.Drawing.Point(1381, 22);
            this.chkboxLuuvitrichong.Name = "chkboxLuuvitrichong";
            this.chkboxLuuvitrichong.Size = new System.Drawing.Size(99, 17);
            this.chkboxLuuvitrichong.TabIndex = 47;
            this.chkboxLuuvitrichong.Text = "Luu vi tri chong";
            this.chkboxLuuvitrichong.UseVisualStyleBackColor = true;
            // 
            // bntSaveData
            // 
            this.bntSaveData.Location = new System.Drawing.Point(1381, 191);
            this.bntSaveData.Name = "bntSaveData";
            this.bntSaveData.Size = new System.Drawing.Size(75, 23);
            this.bntSaveData.TabIndex = 48;
            this.bntSaveData.Text = "Save";
            this.bntSaveData.UseVisualStyleBackColor = true;
            this.bntSaveData.Click += new System.EventHandler(this.button10_Click);
            // 
            // combONNXFile
            // 
            this.combONNXFile.FormattingEnabled = true;
            this.combONNXFile.Location = new System.Drawing.Point(856, 668);
            this.combONNXFile.Name = "combONNXFile";
            this.combONNXFile.Size = new System.Drawing.Size(289, 21);
            this.combONNXFile.TabIndex = 31;
            this.combONNXFile.SelectedIndexChanged += new System.EventHandler(this.combONNXFile_SelectedIndexChanged);
            // 
            // button11
            // 
            this.button11.Location = new System.Drawing.Point(1546, 49);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(27, 28);
            this.button11.TabIndex = 49;
            this.button11.Text = "06";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.button9_Click);
            // 
            // button12
            // 
            this.button12.Location = new System.Drawing.Point(1381, 83);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(27, 28);
            this.button12.TabIndex = 50;
            this.button12.Text = "07";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.button9_Click);
            // 
            // button13
            // 
            this.button13.Location = new System.Drawing.Point(1414, 83);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(27, 28);
            this.button13.TabIndex = 51;
            this.button13.Text = "08";
            this.button13.UseVisualStyleBackColor = true;
            this.button13.Click += new System.EventHandler(this.button9_Click);
            // 
            // button14
            // 
            this.button14.Location = new System.Drawing.Point(1447, 83);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(27, 28);
            this.button14.TabIndex = 52;
            this.button14.Text = "09";
            this.button14.UseVisualStyleBackColor = true;
            this.button14.Click += new System.EventHandler(this.button9_Click);
            // 
            // button15
            // 
            this.button15.Location = new System.Drawing.Point(1480, 83);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(27, 28);
            this.button15.TabIndex = 53;
            this.button15.Text = "10";
            this.button15.UseVisualStyleBackColor = true;
            this.button15.Click += new System.EventHandler(this.button9_Click);
            // 
            // button16
            // 
            this.button16.Location = new System.Drawing.Point(1513, 83);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(27, 28);
            this.button16.TabIndex = 54;
            this.button16.Text = "11";
            this.button16.UseVisualStyleBackColor = true;
            this.button16.Click += new System.EventHandler(this.button9_Click);
            // 
            // button17
            // 
            this.button17.Location = new System.Drawing.Point(1546, 83);
            this.button17.Name = "button17";
            this.button17.Size = new System.Drawing.Size(27, 28);
            this.button17.TabIndex = 55;
            this.button17.Text = "12";
            this.button17.UseVisualStyleBackColor = true;
            this.button17.Click += new System.EventHandler(this.button9_Click);
            // 
            // button18
            // 
            this.button18.Location = new System.Drawing.Point(1381, 118);
            this.button18.Name = "button18";
            this.button18.Size = new System.Drawing.Size(27, 28);
            this.button18.TabIndex = 56;
            this.button18.Text = "13";
            this.button18.UseVisualStyleBackColor = true;
            this.button18.Click += new System.EventHandler(this.button9_Click);
            // 
            // button19
            // 
            this.button19.Location = new System.Drawing.Point(1414, 117);
            this.button19.Name = "button19";
            this.button19.Size = new System.Drawing.Size(27, 28);
            this.button19.TabIndex = 57;
            this.button19.Text = "14";
            this.button19.UseVisualStyleBackColor = true;
            this.button19.Click += new System.EventHandler(this.button9_Click);
            // 
            // button20
            // 
            this.button20.Location = new System.Drawing.Point(1447, 118);
            this.button20.Name = "button20";
            this.button20.Size = new System.Drawing.Size(27, 28);
            this.button20.TabIndex = 58;
            this.button20.Text = "15";
            this.button20.UseVisualStyleBackColor = true;
            this.button20.Click += new System.EventHandler(this.button9_Click);
            // 
            // button21
            // 
            this.button21.Location = new System.Drawing.Point(1480, 118);
            this.button21.Name = "button21";
            this.button21.Size = new System.Drawing.Size(27, 28);
            this.button21.TabIndex = 59;
            this.button21.Text = "16";
            this.button21.UseVisualStyleBackColor = true;
            this.button21.Click += new System.EventHandler(this.button9_Click);
            // 
            // button22
            // 
            this.button22.Location = new System.Drawing.Point(1513, 118);
            this.button22.Name = "button22";
            this.button22.Size = new System.Drawing.Size(27, 28);
            this.button22.TabIndex = 60;
            this.button22.Text = "17";
            this.button22.UseVisualStyleBackColor = true;
            this.button22.Click += new System.EventHandler(this.button9_Click);
            // 
            // button23
            // 
            this.button23.Location = new System.Drawing.Point(1546, 118);
            this.button23.Name = "button23";
            this.button23.Size = new System.Drawing.Size(27, 28);
            this.button23.TabIndex = 61;
            this.button23.Text = "18";
            this.button23.UseVisualStyleBackColor = true;
            this.button23.Click += new System.EventHandler(this.button9_Click);
            // 
            // button24
            // 
            this.button24.Location = new System.Drawing.Point(1381, 154);
            this.button24.Name = "button24";
            this.button24.Size = new System.Drawing.Size(27, 28);
            this.button24.TabIndex = 62;
            this.button24.Text = "19";
            this.button24.UseVisualStyleBackColor = true;
            this.button24.Click += new System.EventHandler(this.button9_Click);
            // 
            // button25
            // 
            this.button25.Location = new System.Drawing.Point(1414, 154);
            this.button25.Name = "button25";
            this.button25.Size = new System.Drawing.Size(27, 28);
            this.button25.TabIndex = 63;
            this.button25.Text = "20";
            this.button25.UseVisualStyleBackColor = true;
            this.button25.Click += new System.EventHandler(this.button9_Click);
            // 
            // button26
            // 
            this.button26.Location = new System.Drawing.Point(1447, 154);
            this.button26.Name = "button26";
            this.button26.Size = new System.Drawing.Size(27, 28);
            this.button26.TabIndex = 64;
            this.button26.Text = "21";
            this.button26.UseVisualStyleBackColor = true;
            this.button26.Click += new System.EventHandler(this.button9_Click);
            // 
            // button27
            // 
            this.button27.Location = new System.Drawing.Point(1480, 154);
            this.button27.Name = "button27";
            this.button27.Size = new System.Drawing.Size(27, 28);
            this.button27.TabIndex = 65;
            this.button27.Text = "22";
            this.button27.UseVisualStyleBackColor = true;
            this.button27.Click += new System.EventHandler(this.button9_Click);
            // 
            // button28
            // 
            this.button28.Location = new System.Drawing.Point(1513, 154);
            this.button28.Name = "button28";
            this.button28.Size = new System.Drawing.Size(27, 28);
            this.button28.TabIndex = 66;
            this.button28.Text = "23";
            this.button28.UseVisualStyleBackColor = true;
            this.button28.Click += new System.EventHandler(this.button9_Click);
            // 
            // button29
            // 
            this.button29.Location = new System.Drawing.Point(1546, 154);
            this.button29.Name = "button29";
            this.button29.Size = new System.Drawing.Size(27, 28);
            this.button29.TabIndex = 67;
            this.button29.Text = "24";
            this.button29.UseVisualStyleBackColor = true;
            this.button29.Click += new System.EventHandler(this.button9_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Descri,
            this.XX,
            this.YY,
            this.ZZ});
            this.dataGridView1.Location = new System.Drawing.Point(1381, 220);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(312, 432);
            this.dataGridView1.TabIndex = 60;
            this.dataGridView1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dataGridView1_MouseClick);
            // 
            // Descri
            // 
            this.Descri.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
            this.Descri.HeaderText = "Descri.";
            this.Descri.MinimumWidth = 8;
            this.Descri.Name = "Descri";
            this.Descri.Width = 21;
            // 
            // XX
            // 
            this.XX.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
            this.XX.HeaderText = "X";
            this.XX.MinimumWidth = 6;
            this.XX.Name = "XX";
            this.XX.Width = 21;
            // 
            // YY
            // 
            this.YY.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
            this.YY.HeaderText = "Y";
            this.YY.MinimumWidth = 6;
            this.YY.Name = "YY";
            this.YY.Width = 21;
            // 
            // ZZ
            // 
            this.ZZ.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
            this.ZZ.HeaderText = "Z";
            this.ZZ.MinimumWidth = 6;
            this.ZZ.Name = "ZZ";
            this.ZZ.Width = 21;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.goToToolStripMenuItem,
            this.savePositionToolStripMenuItem,
            this.addPositionToolStripMenuItem,
            this.DeletetoolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(145, 92);
            // 
            // goToToolStripMenuItem
            // 
            this.goToToolStripMenuItem.Name = "goToToolStripMenuItem";
            this.goToToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.goToToolStripMenuItem.Text = "Go to";
            this.goToToolStripMenuItem.Click += new System.EventHandler(this.goToToolStripMenuItem_Click);
            // 
            // savePositionToolStripMenuItem
            // 
            this.savePositionToolStripMenuItem.Name = "savePositionToolStripMenuItem";
            this.savePositionToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.savePositionToolStripMenuItem.Text = "Save Position";
            this.savePositionToolStripMenuItem.Click += new System.EventHandler(this.savePositionToolStripMenuItem_Click);
            // 
            // addPositionToolStripMenuItem
            // 
            this.addPositionToolStripMenuItem.Name = "addPositionToolStripMenuItem";
            this.addPositionToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.addPositionToolStripMenuItem.Text = "Add Position";
            this.addPositionToolStripMenuItem.Click += new System.EventHandler(this.addPositionToolStripMenuItem_Click);
            // 
            // DeletetoolStripMenuItem
            // 
            this.DeletetoolStripMenuItem.Name = "DeletetoolStripMenuItem";
            this.DeletetoolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.DeletetoolStripMenuItem.Text = "Delete Row";
            this.DeletetoolStripMenuItem.Click += new System.EventHandler(this.DeletetoolStripMenuItem_Click);
            // 
            // button10
            // 
            this.button10.Location = new System.Drawing.Point(1579, 86);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(75, 23);
            this.button10.TabIndex = 68;
            this.button10.Text = "HutTeBao";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.button10_Click_1);
            // 
            // btnVetebao
            // 
            this.btnVetebao.Location = new System.Drawing.Point(1579, 53);
            this.btnVetebao.Name = "btnVetebao";
            this.btnVetebao.Size = new System.Drawing.Size(75, 23);
            this.btnVetebao.TabIndex = 69;
            this.btnVetebao.Text = "Ve Te Bao";
            this.btnVetebao.UseVisualStyleBackColor = true;
            this.btnVetebao.Click += new System.EventHandler(this.btnVeTebao_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label28);
            this.tabPage2.Controls.Add(this.label31);
            this.tabPage2.Controls.Add(this.tb_Zsoitot);
            this.tabPage2.Controls.Add(this.tb_Zchuanbicam);
            this.tabPage2.Controls.Add(this.groupBox9);
            this.tabPage2.Controls.Add(this.label27);
            this.tabPage2.Controls.Add(this.A);
            this.tabPage2.Controls.Add(this.buttonNha);
            this.tabPage2.Controls.Add(this.buttonHut);
            this.tabPage2.Controls.Add(this.chkboxAnnotaion);
            this.tabPage2.Controls.Add(this.checkBoxLuuViTri);
            this.tabPage2.Controls.Add(this.label26);
            this.tabPage2.Controls.Add(this.LuuViTriBanChong);
            this.tabPage2.Controls.Add(this.buttonLuuViTriTeBao);
            this.tabPage2.Controls.Add(this.buttonLuuViTriBanChong);
            this.tabPage2.Controls.Add(this.textBoxViTriTeBao);
            this.tabPage2.Controls.Add(this.textBoxViTriBanChong);
            this.tabPage2.Controls.Add(this.checkBoxRepeatFindCenter);
            this.tabPage2.Controls.Add(this.button2);
            this.tabPage2.Controls.Add(this.buttonProbZ);
            this.tabPage2.Controls.Add(this.labelCameraTiltCorrectionY);
            this.tabPage2.Controls.Add(this.comboBoxSendText);
            this.tabPage2.Controls.Add(this.labelCameraTiltCorrectionX);
            this.tabPage2.Controls.Add(this.radio20);
            this.tabPage2.Controls.Add(this.buttonGetText);
            this.tabPage2.Controls.Add(this.checkBoxMoveCross);
            this.tabPage2.Controls.Add(this.buttonWorkHome);
            this.tabPage2.Controls.Add(this.buttonSoiLo);
            this.tabPage2.Controls.Add(this.buttonSetHome);
            this.tabPage2.Controls.Add(this.buttonUnlock);
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Controls.Add(this.groupBox7);
            this.tabPage2.Controls.Add(this.OpenComButton);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(399, 585);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Move";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(108, 340);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(64, 13);
            this.label28.TabIndex = 32;
            this.label28.Text = "Z soi kim tot";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(108, 370);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(61, 13);
            this.label31.TabIndex = 54;
            this.label31.Text = "Z Kim Cam ";
            // 
            // tb_Zsoitot
            // 
            this.tb_Zsoitot.Location = new System.Drawing.Point(3, 337);
            this.tb_Zsoitot.Name = "tb_Zsoitot";
            this.tb_Zsoitot.Size = new System.Drawing.Size(100, 20);
            this.tb_Zsoitot.TabIndex = 31;
            this.tb_Zsoitot.Text = "-14";
            // 
            // tb_Zchuanbicam
            // 
            this.tb_Zchuanbicam.Location = new System.Drawing.Point(6, 363);
            this.tb_Zchuanbicam.Name = "tb_Zchuanbicam";
            this.tb_Zchuanbicam.Size = new System.Drawing.Size(100, 20);
            this.tb_Zchuanbicam.TabIndex = 53;
            this.tb_Zchuanbicam.Text = "-16";
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.checkBoxBuKim);
            this.groupBox9.Controls.Add(this.buttonToCam);
            this.groupBox9.Controls.Add(this.button3);
            this.groupBox9.Controls.Add(this.buttonHome);
            this.groupBox9.Location = new System.Drawing.Point(201, 328);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new System.Drawing.Size(195, 115);
            this.groupBox9.TabIndex = 53;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "Buoc Setup";
            // 
            // checkBoxBuKim
            // 
            this.checkBoxBuKim.AutoSize = true;
            this.checkBoxBuKim.Location = new System.Drawing.Point(10, 77);
            this.checkBoxBuKim.Name = "checkBoxBuKim";
            this.checkBoxBuKim.Size = new System.Drawing.Size(56, 17);
            this.checkBoxBuKim.TabIndex = 28;
            this.checkBoxBuKim.Text = "BuKim";
            this.checkBoxBuKim.UseVisualStyleBackColor = true;
            this.checkBoxBuKim.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // buttonToCam
            // 
            this.buttonToCam.Location = new System.Drawing.Point(120, 0);
            this.buttonToCam.Name = "buttonToCam";
            this.buttonToCam.Size = new System.Drawing.Size(50, 50);
            this.buttonToCam.TabIndex = 25;
            this.buttonToCam.Text = "Cam";
            this.buttonToCam.UseVisualStyleBackColor = true;
            this.buttonToCam.Click += new System.EventHandler(this.buttonToCam_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(118, 56);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(50, 50);
            this.button3.TabIndex = 26;
            this.button3.Text = "Ve Soi";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.buttonVeSoi_Click);
            // 
            // buttonHome
            // 
            this.buttonHome.Image = ((System.Drawing.Image)(resources.GetObject("buttonHome.Image")));
            this.buttonHome.Location = new System.Drawing.Point(6, 19);
            this.buttonHome.Name = "buttonHome";
            this.buttonHome.Size = new System.Drawing.Size(50, 50);
            this.buttonHome.TabIndex = 7;
            this.buttonHome.UseVisualStyleBackColor = true;
            this.buttonHome.Click += new System.EventHandler(this.buttonHome_Click);
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(331, 62);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(27, 13);
            this.label27.TabIndex = 52;
            this.label27.Text = "Nha";
            this.label27.Click += new System.EventHandler(this.label27_Click);
            // 
            // A
            // 
            this.A.AutoSize = true;
            this.A.Location = new System.Drawing.Point(336, 16);
            this.A.Name = "A";
            this.A.Size = new System.Drawing.Size(24, 13);
            this.A.TabIndex = 51;
            this.A.Text = "Hut";
            // 
            // buttonNha
            // 
            this.buttonNha.AutoEllipsis = true;
            this.buttonNha.Image = ((System.Drawing.Image)(resources.GetObject("buttonNha.Image")));
            this.buttonNha.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.buttonNha.Location = new System.Drawing.Point(359, 6);
            this.buttonNha.Name = "buttonNha";
            this.buttonNha.Size = new System.Drawing.Size(31, 33);
            this.buttonNha.TabIndex = 50;
            this.buttonNha.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.buttonNha.UseVisualStyleBackColor = true;
            this.buttonNha.Click += new System.EventHandler(this.buttonNha_Click);
            // 
            // buttonHut
            // 
            this.buttonHut.AutoEllipsis = true;
            this.buttonHut.Image = ((System.Drawing.Image)(resources.GetObject("buttonHut.Image")));
            this.buttonHut.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.buttonHut.Location = new System.Drawing.Point(359, 52);
            this.buttonHut.Name = "buttonHut";
            this.buttonHut.Size = new System.Drawing.Size(31, 33);
            this.buttonHut.TabIndex = 32;
            this.buttonHut.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.buttonHut.UseVisualStyleBackColor = true;
            this.buttonHut.Click += new System.EventHandler(this.buttonHut_Click);
            // 
            // chkboxAnnotaion
            // 
            this.chkboxAnnotaion.AutoSize = true;
            this.chkboxAnnotaion.Location = new System.Drawing.Point(70, 441);
            this.chkboxAnnotaion.Name = "chkboxAnnotaion";
            this.chkboxAnnotaion.Size = new System.Drawing.Size(77, 17);
            this.chkboxAnnotaion.TabIndex = 49;
            this.chkboxAnnotaion.Text = "Annotation";
            this.chkboxAnnotaion.UseVisualStyleBackColor = true;
            // 
            // checkBoxLuuViTri
            // 
            this.checkBoxLuuViTri.AutoSize = true;
            this.checkBoxLuuViTri.Checked = true;
            this.checkBoxLuuViTri.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxLuuViTri.Location = new System.Drawing.Point(286, 477);
            this.checkBoxLuuViTri.Name = "checkBoxLuuViTri";
            this.checkBoxLuuViTri.Size = new System.Drawing.Size(99, 17);
            this.checkBoxLuuViTri.TabIndex = 48;
            this.checkBoxLuuViTri.Text = "Luu vi tri chong";
            this.checkBoxLuuViTri.UseVisualStyleBackColor = true;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(158, 508);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(90, 13);
            this.label26.TabIndex = 36;
            this.label26.Text = "Luu Vi Tri Te Bao";
            // 
            // LuuViTriBanChong
            // 
            this.LuuViTriBanChong.AutoSize = true;
            this.LuuViTriBanChong.Location = new System.Drawing.Point(160, 478);
            this.LuuViTriBanChong.Name = "LuuViTriBanChong";
            this.LuuViTriBanChong.Size = new System.Drawing.Size(108, 13);
            this.LuuViTriBanChong.TabIndex = 35;
            this.LuuViTriBanChong.Text = "Luu Vi Tri Ban Chong";
            // 
            // buttonLuuViTriTeBao
            // 
            this.buttonLuuViTriTeBao.Location = new System.Drawing.Point(120, 504);
            this.buttonLuuViTriTeBao.Name = "buttonLuuViTriTeBao";
            this.buttonLuuViTriTeBao.Size = new System.Drawing.Size(21, 20);
            this.buttonLuuViTriTeBao.TabIndex = 34;
            this.buttonLuuViTriTeBao.UseVisualStyleBackColor = true;
            this.buttonLuuViTriTeBao.Click += new System.EventHandler(this.button12_Click);
            // 
            // buttonLuuViTriBanChong
            // 
            this.buttonLuuViTriBanChong.Location = new System.Drawing.Point(120, 478);
            this.buttonLuuViTriBanChong.Name = "buttonLuuViTriBanChong";
            this.buttonLuuViTriBanChong.Size = new System.Drawing.Size(21, 20);
            this.buttonLuuViTriBanChong.TabIndex = 33;
            this.buttonLuuViTriBanChong.UseVisualStyleBackColor = true;
            this.buttonLuuViTriBanChong.Click += new System.EventHandler(this.button11_Click);
            // 
            // textBoxViTriTeBao
            // 
            this.textBoxViTriTeBao.Location = new System.Drawing.Point(9, 505);
            this.textBoxViTriTeBao.Name = "textBoxViTriTeBao";
            this.textBoxViTriTeBao.Size = new System.Drawing.Size(100, 20);
            this.textBoxViTriTeBao.TabIndex = 32;
            this.textBoxViTriTeBao.Text = "-23.898";
            // 
            // textBoxViTriBanChong
            // 
            this.textBoxViTriBanChong.Location = new System.Drawing.Point(9, 479);
            this.textBoxViTriBanChong.Name = "textBoxViTriBanChong";
            this.textBoxViTriBanChong.Size = new System.Drawing.Size(100, 20);
            this.textBoxViTriBanChong.TabIndex = 32;
            this.textBoxViTriBanChong.Text = "-23.898";
            this.textBoxViTriBanChong.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // checkBoxRepeatFindCenter
            // 
            this.checkBoxRepeatFindCenter.AutoSize = true;
            this.checkBoxRepeatFindCenter.Location = new System.Drawing.Point(237, 61);
            this.checkBoxRepeatFindCenter.Name = "checkBoxRepeatFindCenter";
            this.checkBoxRepeatFindCenter.Size = new System.Drawing.Size(61, 17);
            this.checkBoxRepeatFindCenter.TabIndex = 24;
            this.checkBoxRepeatFindCenter.Text = "Repeat";
            this.checkBoxRepeatFindCenter.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(161, 45);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(70, 33);
            this.button2.TabIndex = 23;
            this.button2.Text = "Find Center";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // buttonProbZ
            // 
            this.buttonProbZ.Location = new System.Drawing.Point(158, 6);
            this.buttonProbZ.Name = "buttonProbZ";
            this.buttonProbZ.Size = new System.Drawing.Size(70, 33);
            this.buttonProbZ.TabIndex = 22;
            this.buttonProbZ.Text = "Probe Z";
            this.buttonProbZ.UseVisualStyleBackColor = true;
            this.buttonProbZ.Click += new System.EventHandler(this.buttonProbZ_Click);
            // 
            // labelCameraTiltCorrectionY
            // 
            this.labelCameraTiltCorrectionY.AutoSize = true;
            this.labelCameraTiltCorrectionY.Location = new System.Drawing.Point(101, 421);
            this.labelCameraTiltCorrectionY.Name = "labelCameraTiltCorrectionY";
            this.labelCameraTiltCorrectionY.Size = new System.Drawing.Size(13, 13);
            this.labelCameraTiltCorrectionY.TabIndex = 21;
            this.labelCameraTiltCorrectionY.Text = "0";
            // 
            // comboBoxSendText
            // 
            this.comboBoxSendText.FormattingEnabled = true;
            this.comboBoxSendText.Location = new System.Drawing.Point(37, 95);
            this.comboBoxSendText.Name = "comboBoxSendText";
            this.comboBoxSendText.Size = new System.Drawing.Size(289, 21);
            this.comboBoxSendText.TabIndex = 13;
            this.comboBoxSendText.SelectedIndexChanged += new System.EventHandler(this.comboBoxSendText_SelectedIndexChanged);
            // 
            // labelCameraTiltCorrectionX
            // 
            this.labelCameraTiltCorrectionX.AutoSize = true;
            this.labelCameraTiltCorrectionX.Location = new System.Drawing.Point(72, 423);
            this.labelCameraTiltCorrectionX.Name = "labelCameraTiltCorrectionX";
            this.labelCameraTiltCorrectionX.Size = new System.Drawing.Size(13, 13);
            this.labelCameraTiltCorrectionX.TabIndex = 20;
            this.labelCameraTiltCorrectionX.Text = "0";
            // 
            // radio20
            // 
            this.radio20.AutoSize = true;
            this.radio20.Location = new System.Drawing.Point(6, 562);
            this.radio20.Name = "radio20";
            this.radio20.Size = new System.Drawing.Size(37, 17);
            this.radio20.TabIndex = 7;
            this.radio20.Text = "20";
            this.radio20.UseVisualStyleBackColor = true;
            this.radio20.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // buttonGetText
            // 
            this.buttonGetText.Location = new System.Drawing.Point(334, 96);
            this.buttonGetText.Name = "buttonGetText";
            this.buttonGetText.Size = new System.Drawing.Size(21, 20);
            this.buttonGetText.TabIndex = 12;
            this.buttonGetText.UseVisualStyleBackColor = true;
            this.buttonGetText.Click += new System.EventHandler(this.buttonGetText_Click);
            // 
            // checkBoxMoveCross
            // 
            this.checkBoxMoveCross.AutoSize = true;
            this.checkBoxMoveCross.Location = new System.Drawing.Point(6, 400);
            this.checkBoxMoveCross.Name = "checkBoxMoveCross";
            this.checkBoxMoveCross.Size = new System.Drawing.Size(82, 17);
            this.checkBoxMoveCross.TabIndex = 19;
            this.checkBoxMoveCross.Text = "Move Cross";
            this.checkBoxMoveCross.UseVisualStyleBackColor = true;
            // 
            // buttonWorkHome
            // 
            this.buttonWorkHome.Location = new System.Drawing.Point(82, 45);
            this.buttonWorkHome.Name = "buttonWorkHome";
            this.buttonWorkHome.Size = new System.Drawing.Size(70, 33);
            this.buttonWorkHome.TabIndex = 10;
            this.buttonWorkHome.Text = "WHome";
            this.buttonWorkHome.UseVisualStyleBackColor = true;
            this.buttonWorkHome.Click += new System.EventHandler(this.buttonWorkHome_Click);
            // 
            // buttonSoiLo
            // 
            this.buttonSoiLo.Location = new System.Drawing.Point(82, 6);
            this.buttonSoiLo.Name = "buttonSoiLo";
            this.buttonSoiLo.Size = new System.Drawing.Size(70, 33);
            this.buttonSoiLo.TabIndex = 9;
            this.buttonSoiLo.Text = "Soi Lo";
            this.buttonSoiLo.UseVisualStyleBackColor = true;
            this.buttonSoiLo.Click += new System.EventHandler(this.buttonSoiLo_Click);
            // 
            // buttonSetHome
            // 
            this.buttonSetHome.Image = ((System.Drawing.Image)(resources.GetObject("buttonSetHome.Image")));
            this.buttonSetHome.Location = new System.Drawing.Point(6, 45);
            this.buttonSetHome.Name = "buttonSetHome";
            this.buttonSetHome.Size = new System.Drawing.Size(70, 33);
            this.buttonSetHome.TabIndex = 8;
            this.buttonSetHome.UseVisualStyleBackColor = true;
            this.buttonSetHome.Click += new System.EventHandler(this.buttonSetHome_Click);
            // 
            // buttonUnlock
            // 
            this.buttonUnlock.Image = ((System.Drawing.Image)(resources.GetObject("buttonUnlock.Image")));
            this.buttonUnlock.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonUnlock.Location = new System.Drawing.Point(6, 6);
            this.buttonUnlock.Name = "buttonUnlock";
            this.buttonUnlock.Size = new System.Drawing.Size(70, 33);
            this.buttonUnlock.TabIndex = 7;
            this.buttonUnlock.UseVisualStyleBackColor = true;
            this.buttonUnlock.Click += new System.EventHandler(this.buttonUnlock_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(9, 423);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(50, 50);
            this.button1.TabIndex = 6;
            this.button1.Text = "Save File Annotation";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnSaveAnoteFile_Click);
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.groupBox10);
            this.groupBox7.Controls.Add(this.label22);
            this.groupBox7.Controls.Add(this.label19);
            this.groupBox7.Controls.Add(this.radio001);
            this.groupBox7.Controls.Add(this.label20);
            this.groupBox7.Controls.Add(this.radio005);
            this.groupBox7.Controls.Add(this.label21);
            this.groupBox7.Controls.Add(this.MotionModeLabel);
            this.groupBox7.Controls.Add(this.radio05);
            this.groupBox7.Controls.Add(this.radio02);
            this.groupBox7.Controls.Add(this.radio01);
            this.groupBox7.Controls.Add(this.radio10);
            this.groupBox7.Controls.Add(this.radio1);
            this.groupBox7.Controls.Add(this.XnButon);
            this.groupBox7.Controls.Add(this.YpButon);
            this.groupBox7.Controls.Add(this.YnButon);
            this.groupBox7.Controls.Add(this.XpButon);
            this.groupBox7.Location = new System.Drawing.Point(3, 122);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(387, 200);
            this.groupBox7.TabIndex = 5;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Di chuyen";
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.radioButton6);
            this.groupBox10.Controls.Add(this.radioButton5);
            this.groupBox10.Controls.Add(this.radioButton4);
            this.groupBox10.Controls.Add(this.radioButton3);
            this.groupBox10.Controls.Add(this.radioButton2);
            this.groupBox10.Controls.Add(this.radioButton1);
            this.groupBox10.Controls.Add(this.label23);
            this.groupBox10.Controls.Add(this.ZpButon);
            this.groupBox10.Controls.Add(this.ZnButon);
            this.groupBox10.Location = new System.Drawing.Point(208, 13);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Size = new System.Drawing.Size(182, 178);
            this.groupBox10.TabIndex = 31;
            this.groupBox10.TabStop = false;
            this.groupBox10.Text = "Z";
            // 
            // radioButton6
            // 
            this.radioButton6.AutoSize = true;
            this.radioButton6.Location = new System.Drawing.Point(116, 137);
            this.radioButton6.Name = "radioButton6";
            this.radioButton6.Size = new System.Drawing.Size(31, 17);
            this.radioButton6.TabIndex = 36;
            this.radioButton6.TabStop = true;
            this.radioButton6.Text = "1";
            this.radioButton6.UseVisualStyleBackColor = true;
            this.radioButton6.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // radioButton5
            // 
            this.radioButton5.AutoSize = true;
            this.radioButton5.Location = new System.Drawing.Point(116, 114);
            this.radioButton5.Name = "radioButton5";
            this.radioButton5.Size = new System.Drawing.Size(40, 17);
            this.radioButton5.TabIndex = 35;
            this.radioButton5.TabStop = true;
            this.radioButton5.Text = "0.5";
            this.radioButton5.UseVisualStyleBackColor = true;
            this.radioButton5.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // radioButton4
            // 
            this.radioButton4.AutoSize = true;
            this.radioButton4.Location = new System.Drawing.Point(116, 94);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(40, 17);
            this.radioButton4.TabIndex = 34;
            this.radioButton4.TabStop = true;
            this.radioButton4.Text = "0.2";
            this.radioButton4.UseVisualStyleBackColor = true;
            this.radioButton4.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(116, 70);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(40, 17);
            this.radioButton3.TabIndex = 33;
            this.radioButton3.TabStop = true;
            this.radioButton3.Text = "0.1";
            this.radioButton3.UseVisualStyleBackColor = true;
            this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(116, 46);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(46, 17);
            this.radioButton2.TabIndex = 32;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "0.05";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(116, 19);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(46, 17);
            this.radioButton1.TabIndex = 31;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "0.01";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(25, 66);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(22, 24);
            this.label23.TabIndex = 30;
            this.label23.Text = "Z";
            // 
            // ZpButon
            // 
            this.ZpButon.AutoEllipsis = true;
            this.ZpButon.Image = ((System.Drawing.Image)(resources.GetObject("ZpButon.Image")));
            this.ZpButon.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.ZpButon.Location = new System.Drawing.Point(48, 28);
            this.ZpButon.Name = "ZpButon";
            this.ZpButon.Size = new System.Drawing.Size(47, 43);
            this.ZpButon.TabIndex = 13;
            this.ZpButon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.ZpButon.UseVisualStyleBackColor = true;
            this.ZpButon.Click += new System.EventHandler(this.ZpButon_Click);
            // 
            // ZnButon
            // 
            this.ZnButon.AutoEllipsis = true;
            this.ZnButon.Image = ((System.Drawing.Image)(resources.GetObject("ZnButon.Image")));
            this.ZnButon.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.ZnButon.Location = new System.Drawing.Point(48, 90);
            this.ZnButon.Name = "ZnButon";
            this.ZnButon.Size = new System.Drawing.Size(47, 42);
            this.ZnButon.TabIndex = 12;
            this.ZnButon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.ZnButon.UseVisualStyleBackColor = true;
            this.ZnButon.Click += new System.EventHandler(this.ZpButon_Click);
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(0, 58);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(24, 24);
            this.label22.TabIndex = 30;
            this.label22.Text = "X";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(16, 45);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(13, 13);
            this.label19.TabIndex = 25;
            this.label19.Text = "+";
            this.label19.Click += new System.EventHandler(this.label19_Click);
            // 
            // radio001
            // 
            this.radio001.AutoSize = true;
            this.radio001.Location = new System.Drawing.Point(3, 151);
            this.radio001.Name = "radio001";
            this.radio001.Size = new System.Drawing.Size(46, 17);
            this.radio001.TabIndex = 14;
            this.radio001.Text = "0.01";
            this.radio001.UseVisualStyleBackColor = true;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(56, 13);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(13, 13);
            this.label20.TabIndex = 27;
            this.label20.Text = "+";
            // 
            // radio005
            // 
            this.radio005.AutoSize = true;
            this.radio005.Location = new System.Drawing.Point(52, 151);
            this.radio005.Name = "radio005";
            this.radio005.Size = new System.Drawing.Size(46, 17);
            this.radio005.TabIndex = 9;
            this.radio005.Text = "0.05";
            this.radio005.UseVisualStyleBackColor = true;
            this.radio005.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(39, 28);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(22, 24);
            this.label21.TabIndex = 29;
            this.label21.Text = "Y";
            this.label21.Click += new System.EventHandler(this.label21_Click);
            // 
            // MotionModeLabel
            // 
            this.MotionModeLabel.AutoSize = true;
            this.MotionModeLabel.Location = new System.Drawing.Point(7, 30);
            this.MotionModeLabel.Name = "MotionModeLabel";
            this.MotionModeLabel.Size = new System.Drawing.Size(0, 13);
            this.MotionModeLabel.TabIndex = 11;
            // 
            // radio05
            // 
            this.radio05.AutoSize = true;
            this.radio05.Location = new System.Drawing.Point(52, 174);
            this.radio05.Name = "radio05";
            this.radio05.Size = new System.Drawing.Size(40, 17);
            this.radio05.TabIndex = 10;
            this.radio05.Text = "0.5";
            this.radio05.UseVisualStyleBackColor = true;
            this.radio05.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radio02
            // 
            this.radio02.AutoSize = true;
            this.radio02.Location = new System.Drawing.Point(154, 151);
            this.radio02.Name = "radio02";
            this.radio02.Size = new System.Drawing.Size(40, 17);
            this.radio02.TabIndex = 9;
            this.radio02.Text = "0.2";
            this.radio02.UseVisualStyleBackColor = true;
            this.radio02.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radio01
            // 
            this.radio01.AutoSize = true;
            this.radio01.Location = new System.Drawing.Point(109, 151);
            this.radio01.Name = "radio01";
            this.radio01.Size = new System.Drawing.Size(40, 17);
            this.radio01.TabIndex = 8;
            this.radio01.Text = "0.1";
            this.radio01.UseVisualStyleBackColor = true;
            this.radio01.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radio10
            // 
            this.radio10.AutoSize = true;
            this.radio10.Location = new System.Drawing.Point(154, 174);
            this.radio10.Name = "radio10";
            this.radio10.Size = new System.Drawing.Size(37, 17);
            this.radio10.TabIndex = 6;
            this.radio10.Text = "10";
            this.radio10.UseVisualStyleBackColor = true;
            this.radio10.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radio1
            // 
            this.radio1.AutoSize = true;
            this.radio1.Checked = true;
            this.radio1.Location = new System.Drawing.Point(109, 177);
            this.radio1.Name = "radio1";
            this.radio1.Size = new System.Drawing.Size(31, 17);
            this.radio1.TabIndex = 5;
            this.radio1.TabStop = true;
            this.radio1.Text = "1";
            this.radio1.UseVisualStyleBackColor = true;
            this.radio1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // XnButon
            // 
            this.XnButon.AutoEllipsis = true;
            this.XnButon.Image = ((System.Drawing.Image)(resources.GetObject("XnButon.Image")));
            this.XnButon.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.XnButon.Location = new System.Drawing.Point(30, 62);
            this.XnButon.Name = "XnButon";
            this.XnButon.Size = new System.Drawing.Size(31, 33);
            this.XnButon.TabIndex = 4;
            this.XnButon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.XnButon.UseVisualStyleBackColor = true;
            this.XnButon.Click += new System.EventHandler(this.YpButon_Click);
            // 
            // YpButon
            // 
            this.YpButon.AutoEllipsis = true;
            this.YpButon.Image = ((System.Drawing.Image)(resources.GetObject("YpButon.Image")));
            this.YpButon.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.YpButon.Location = new System.Drawing.Point(72, 27);
            this.YpButon.Name = "YpButon";
            this.YpButon.Size = new System.Drawing.Size(31, 33);
            this.YpButon.TabIndex = 3;
            this.YpButon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.YpButon.UseVisualStyleBackColor = true;
            this.YpButon.Click += new System.EventHandler(this.YpButon_Click);
            // 
            // YnButon
            // 
            this.YnButon.AutoEllipsis = true;
            this.YnButon.Image = ((System.Drawing.Image)(resources.GetObject("YnButon.Image")));
            this.YnButon.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.YnButon.Location = new System.Drawing.Point(69, 94);
            this.YnButon.Name = "YnButon";
            this.YnButon.Size = new System.Drawing.Size(31, 33);
            this.YnButon.TabIndex = 2;
            this.YnButon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.YnButon.UseVisualStyleBackColor = true;
            this.YnButon.Click += new System.EventHandler(this.YpButon_Click);
            // 
            // XpButon
            // 
            this.XpButon.AutoEllipsis = true;
            this.XpButon.Image = ((System.Drawing.Image)(resources.GetObject("XpButon.Image")));
            this.XpButon.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.XpButon.Location = new System.Drawing.Point(113, 62);
            this.XpButon.Name = "XpButon";
            this.XpButon.Size = new System.Drawing.Size(31, 33);
            this.XpButon.TabIndex = 1;
            this.XpButon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.XpButon.UseVisualStyleBackColor = true;
            this.XpButon.Click += new System.EventHandler(this.YpButon_Click);
            // 
            // OpenComButton
            // 
            this.OpenComButton.Location = new System.Drawing.Point(276, 6);
            this.OpenComButton.Name = "OpenComButton";
            this.OpenComButton.Size = new System.Drawing.Size(50, 50);
            this.OpenComButton.TabIndex = 0;
            this.OpenComButton.Text = "Open";
            this.OpenComButton.UseVisualStyleBackColor = true;
            this.OpenComButton.Click += new System.EventHandler(this.OpenComButton_Click);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox6);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(399, 585);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Camera";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.m_ckAutoScroll);
            this.groupBox6.Controls.Add(this.m_btnClearList);
            this.groupBox6.Controls.Add(this.m_listLog);
            this.groupBox6.Controls.Add(this.groupBox5);
            this.groupBox6.Controls.Add(this.groupBox4);
            this.groupBox6.Controls.Add(this.groupBox3);
            this.groupBox6.Controls.Add(this.groupBox2);
            this.groupBox6.Controls.Add(this.groupBox1);
            this.groupBox6.Location = new System.Drawing.Point(3, 6);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(423, 590);
            this.groupBox6.TabIndex = 9;
            this.groupBox6.TabStop = false;
            // 
            // m_ckAutoScroll
            // 
            this.m_ckAutoScroll.AutoSize = true;
            this.m_ckAutoScroll.Location = new System.Drawing.Point(279, 593);
            this.m_ckAutoScroll.Name = "m_ckAutoScroll";
            this.m_ckAutoScroll.Size = new System.Drawing.Size(77, 17);
            this.m_ckAutoScroll.TabIndex = 6;
            this.m_ckAutoScroll.Text = "Auto Scroll";
            this.m_ckAutoScroll.UseVisualStyleBackColor = true;
            this.m_ckAutoScroll.CheckedChanged += new System.EventHandler(this.m_ckAutoScroll_CheckedChanged);
            // 
            // m_btnClearList
            // 
            this.m_btnClearList.Location = new System.Drawing.Point(278, 625);
            this.m_btnClearList.Name = "m_btnClearList";
            this.m_btnClearList.Size = new System.Drawing.Size(64, 25);
            this.m_btnClearList.TabIndex = 7;
            this.m_btnClearList.Text = "Clear";
            this.m_btnClearList.UseVisualStyleBackColor = true;
            this.m_btnClearList.Click += new System.EventHandler(this.m_btnClearList_Click);
            // 
            // m_listLog
            // 
            this.m_listLog.HideSelection = false;
            this.m_listLog.Location = new System.Drawing.Point(6, 490);
            this.m_listLog.MultiSelect = false;
            this.m_listLog.Name = "m_listLog";
            this.m_listLog.Size = new System.Drawing.Size(251, 160);
            this.m_listLog.TabIndex = 8;
            this.m_listLog.UseCompatibleStateImageBehavior = false;
            this.m_listLog.View = System.Windows.Forms.View.Details;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.label12);
            this.groupBox5.Controls.Add(this.label11);
            this.groupBox5.Controls.Add(this.label10);
            this.groupBox5.Controls.Add(this.m_btnShot);
            this.groupBox5.Controls.Add(this.m_edMultiShotCnt);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Controls.Add(this.m_cbAcquisitionMode);
            this.groupBox5.Controls.Add(this.label8);
            this.groupBox5.Location = new System.Drawing.Point(2, 338);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(255, 146);
            this.groupBox5.TabIndex = 4;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Acquisition";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(5, 113);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(79, 13);
            this.label12.TabIndex = 8;
            this.label12.Text = "One/Multi Shot";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(191, 86);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(62, 13);
            this.label11.TabIndex = 7;
            this.label11.Text = "(1 ~ 65535)";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(5, 85);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(85, 13);
            this.label10.TabIndex = 5;
            this.label10.Text = "Multi-Shot Count";
            // 
            // m_btnShot
            // 
            this.m_btnShot.Location = new System.Drawing.Point(106, 108);
            this.m_btnShot.Name = "m_btnShot";
            this.m_btnShot.Size = new System.Drawing.Size(143, 25);
            this.m_btnShot.TabIndex = 9;
            this.m_btnShot.Text = "Shot";
            this.m_btnShot.UseVisualStyleBackColor = true;
            this.m_btnShot.Click += new System.EventHandler(this.m_btnShot_Click);
            // 
            // m_edMultiShotCnt
            // 
            this.m_edMultiShotCnt.Location = new System.Drawing.Point(106, 81);
            this.m_edMultiShotCnt.Name = "m_edMultiShotCnt";
            this.m_edMultiShotCnt.Size = new System.Drawing.Size(79, 20);
            this.m_edMultiShotCnt.TabIndex = 6;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(5, 56);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(88, 13);
            this.label9.TabIndex = 3;
            this.label9.Text = "Acquisition Mode";
            // 
            // m_cbAcquisitionMode
            // 
            this.m_cbAcquisitionMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.m_cbAcquisitionMode.FormattingEnabled = true;
            this.m_cbAcquisitionMode.Location = new System.Drawing.Point(106, 53);
            this.m_cbAcquisitionMode.Name = "m_cbAcquisitionMode";
            this.m_cbAcquisitionMode.Size = new System.Drawing.Size(145, 21);
            this.m_cbAcquisitionMode.TabIndex = 4;
            this.m_cbAcquisitionMode.SelectedIndexChanged += new System.EventHandler(this.m_cbAcquisitionMode_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(5, 28);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(86, 13);
            this.label8.TabIndex = 0;
            this.label8.Text = "Acquisition State";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.m_btnStackedROI);
            this.groupBox4.Controls.Add(this.m_btnATLLedControl);
            this.groupBox4.Controls.Add(this.m_btnThermalControl);
            this.groupBox4.Controls.Add(this.m_btnLUT);
            this.groupBox4.Controls.Add(this.m_btnAutoFocus);
            this.groupBox4.Controls.Add(this.m_btnGrab);
            this.groupBox4.Controls.Add(this.m_btnUserSet);
            this.groupBox4.Controls.Add(this.m_btnSIOControl);
            this.groupBox4.Controls.Add(this.m_btnFrameSave);
            this.groupBox4.Controls.Add(this.m_btnResolution);
            this.groupBox4.Controls.Add(this.m_btnControl);
            this.groupBox4.Controls.Add(this.m_btnStrobe);
            this.groupBox4.Controls.Add(this.m_btnTrigger);
            this.groupBox4.Controls.Add(this.m_btnCapture);
            this.groupBox4.Location = new System.Drawing.Point(273, 4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(117, 583);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Settings";
            // 
            // m_btnStackedROI
            // 
            this.m_btnStackedROI.Location = new System.Drawing.Point(5, 546);
            this.m_btnStackedROI.Name = "m_btnStackedROI";
            this.m_btnStackedROI.Size = new System.Drawing.Size(105, 25);
            this.m_btnStackedROI.TabIndex = 15;
            this.m_btnStackedROI.Text = "Stacked ROI Control";
            this.m_btnStackedROI.UseVisualStyleBackColor = true;
            this.m_btnStackedROI.Click += new System.EventHandler(this.m_btnStackedROI_Click);
            // 
            // m_btnATLLedControl
            // 
            this.m_btnATLLedControl.Location = new System.Drawing.Point(6, 509);
            this.m_btnATLLedControl.Name = "m_btnATLLedControl";
            this.m_btnATLLedControl.Size = new System.Drawing.Size(105, 25);
            this.m_btnATLLedControl.TabIndex = 14;
            this.m_btnATLLedControl.Text = "ATL LED Control";
            this.m_btnATLLedControl.UseVisualStyleBackColor = true;
            this.m_btnATLLedControl.Click += new System.EventHandler(this.m_btnATLLedControl_Click);
            // 
            // m_btnThermalControl
            // 
            this.m_btnThermalControl.Location = new System.Drawing.Point(6, 470);
            this.m_btnThermalControl.Name = "m_btnThermalControl";
            this.m_btnThermalControl.Size = new System.Drawing.Size(105, 25);
            this.m_btnThermalControl.TabIndex = 13;
            this.m_btnThermalControl.Text = "Thermal Control";
            this.m_btnThermalControl.UseVisualStyleBackColor = true;
            this.m_btnThermalControl.Click += new System.EventHandler(this.m_btnThermalControl_Click);
            // 
            // m_btnLUT
            // 
            this.m_btnLUT.Location = new System.Drawing.Point(5, 395);
            this.m_btnLUT.Name = "m_btnLUT";
            this.m_btnLUT.Size = new System.Drawing.Size(105, 25);
            this.m_btnLUT.TabIndex = 10;
            this.m_btnLUT.Text = "Look Up Table";
            this.m_btnLUT.UseVisualStyleBackColor = true;
            this.m_btnLUT.Click += new System.EventHandler(this.m_btnLUT_Click);
            // 
            // m_btnAutoFocus
            // 
            this.m_btnAutoFocus.Location = new System.Drawing.Point(5, 285);
            this.m_btnAutoFocus.Name = "m_btnAutoFocus";
            this.m_btnAutoFocus.Size = new System.Drawing.Size(105, 25);
            this.m_btnAutoFocus.TabIndex = 7;
            this.m_btnAutoFocus.Text = "Auto Focus";
            this.m_btnAutoFocus.UseVisualStyleBackColor = true;
            this.m_btnAutoFocus.Click += new System.EventHandler(this.m_btnAutoFocus_Click);
            // 
            // m_btnGrab
            // 
            this.m_btnGrab.Location = new System.Drawing.Point(5, 138);
            this.m_btnGrab.Name = "m_btnGrab";
            this.m_btnGrab.Size = new System.Drawing.Size(105, 25);
            this.m_btnGrab.TabIndex = 3;
            this.m_btnGrab.Text = "Grab";
            this.m_btnGrab.UseVisualStyleBackColor = true;
            this.m_btnGrab.Click += new System.EventHandler(this.m_btnGrab_Click);
            // 
            // m_btnUserSet
            // 
            this.m_btnUserSet.Location = new System.Drawing.Point(5, 322);
            this.m_btnUserSet.Name = "m_btnUserSet";
            this.m_btnUserSet.Size = new System.Drawing.Size(105, 25);
            this.m_btnUserSet.TabIndex = 8;
            this.m_btnUserSet.Text = "User Set";
            this.m_btnUserSet.UseVisualStyleBackColor = true;
            this.m_btnUserSet.Click += new System.EventHandler(this.m_btnUserSet_Click);
            // 
            // m_btnSIOControl
            // 
            this.m_btnSIOControl.Location = new System.Drawing.Point(5, 359);
            this.m_btnSIOControl.Name = "m_btnSIOControl";
            this.m_btnSIOControl.Size = new System.Drawing.Size(105, 25);
            this.m_btnSIOControl.TabIndex = 9;
            this.m_btnSIOControl.Text = "SIO Control";
            this.m_btnSIOControl.UseVisualStyleBackColor = true;
            this.m_btnSIOControl.Click += new System.EventHandler(this.m_btnSIOControl_Click);
            // 
            // m_btnFrameSave
            // 
            this.m_btnFrameSave.Location = new System.Drawing.Point(6, 432);
            this.m_btnFrameSave.Name = "m_btnFrameSave";
            this.m_btnFrameSave.Size = new System.Drawing.Size(105, 25);
            this.m_btnFrameSave.TabIndex = 11;
            this.m_btnFrameSave.Text = "1394 FrameSave";
            this.m_btnFrameSave.UseVisualStyleBackColor = true;
            this.m_btnFrameSave.Click += new System.EventHandler(this.m_btnFrameSave_Click);
            // 
            // m_btnResolution
            // 
            this.m_btnResolution.Location = new System.Drawing.Point(5, 174);
            this.m_btnResolution.Name = "m_btnResolution";
            this.m_btnResolution.Size = new System.Drawing.Size(105, 25);
            this.m_btnResolution.TabIndex = 4;
            this.m_btnResolution.Text = "Resolution";
            this.m_btnResolution.UseVisualStyleBackColor = true;
            this.m_btnResolution.Click += new System.EventHandler(this.m_btnResolution_Click);
            // 
            // m_btnControl
            // 
            this.m_btnControl.Location = new System.Drawing.Point(6, 27);
            this.m_btnControl.Name = "m_btnControl";
            this.m_btnControl.Size = new System.Drawing.Size(105, 25);
            this.m_btnControl.TabIndex = 0;
            this.m_btnControl.Text = "Control Dialog";
            this.m_btnControl.UseVisualStyleBackColor = true;
            this.m_btnControl.Click += new System.EventHandler(this.m_btnControl_Click);
            // 
            // m_btnStrobe
            // 
            this.m_btnStrobe.Location = new System.Drawing.Point(5, 248);
            this.m_btnStrobe.Name = "m_btnStrobe";
            this.m_btnStrobe.Size = new System.Drawing.Size(105, 25);
            this.m_btnStrobe.TabIndex = 6;
            this.m_btnStrobe.Text = "Strobe";
            this.m_btnStrobe.UseVisualStyleBackColor = true;
            this.m_btnStrobe.Click += new System.EventHandler(this.m_btnStrobe_Click);
            // 
            // m_btnTrigger
            // 
            this.m_btnTrigger.Location = new System.Drawing.Point(5, 211);
            this.m_btnTrigger.Name = "m_btnTrigger";
            this.m_btnTrigger.Size = new System.Drawing.Size(105, 25);
            this.m_btnTrigger.TabIndex = 5;
            this.m_btnTrigger.Text = "Trigger";
            this.m_btnTrigger.UseVisualStyleBackColor = true;
            this.m_btnTrigger.Click += new System.EventHandler(this.m_btnTrigger_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.m_edFPS);
            this.groupBox3.Controls.Add(this.m_stcReceiveFrame);
            this.groupBox3.Controls.Add(this.m_btnFpsApply);
            this.groupBox3.Controls.Add(this.m_cb1394FPS);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.m_stcReceiveFps);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Location = new System.Drawing.Point(3, 215);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(255, 116);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Frame Rate";
            // 
            // m_edFPS
            // 
            this.m_edFPS.Location = new System.Drawing.Point(106, 81);
            this.m_edFPS.Name = "m_edFPS";
            this.m_edFPS.Size = new System.Drawing.Size(97, 20);
            this.m_edFPS.TabIndex = 8;
            this.m_edFPS.Text = "4";
            // 
            // m_stcReceiveFrame
            // 
            this.m_stcReceiveFrame.AutoSize = true;
            this.m_stcReceiveFrame.Location = new System.Drawing.Point(190, 28);
            this.m_stcReceiveFrame.Name = "m_stcReceiveFrame";
            this.m_stcReceiveFrame.Size = new System.Drawing.Size(13, 13);
            this.m_stcReceiveFrame.TabIndex = 3;
            this.m_stcReceiveFrame.Text = "0";
            // 
            // m_btnFpsApply
            // 
            this.m_btnFpsApply.Location = new System.Drawing.Point(207, 53);
            this.m_btnFpsApply.Name = "m_btnFpsApply";
            this.m_btnFpsApply.Size = new System.Drawing.Size(43, 51);
            this.m_btnFpsApply.TabIndex = 6;
            this.m_btnFpsApply.Text = "Apply";
            this.m_btnFpsApply.UseVisualStyleBackColor = true;
            this.m_btnFpsApply.Click += new System.EventHandler(this.m_btnFpsApply_Click);
            // 
            // m_cb1394FPS
            // 
            this.m_cb1394FPS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.m_cb1394FPS.FormattingEnabled = true;
            this.m_cb1394FPS.Location = new System.Drawing.Point(106, 53);
            this.m_cb1394FPS.Name = "m_cb1394FPS";
            this.m_cb1394FPS.Size = new System.Drawing.Size(97, 21);
            this.m_cb1394FPS.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(5, 85);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 13);
            this.label7.TabIndex = 7;
            this.label7.Text = "GigE && USB3:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(5, 56);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(34, 13);
            this.label6.TabIndex = 4;
            this.label6.Text = "1394:";
            // 
            // m_stcReceiveFps
            // 
            this.m_stcReceiveFps.AutoSize = true;
            this.m_stcReceiveFps.Location = new System.Drawing.Point(106, 28);
            this.m_stcReceiveFps.Name = "m_stcReceiveFps";
            this.m_stcReceiveFps.Size = new System.Drawing.Size(28, 13);
            this.m_stcReceiveFps.TabIndex = 1;
            this.m_stcReceiveFps.Text = "0.00";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(5, 28);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Receive FPS:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.m_ckMirror);
            this.groupBox2.Controls.Add(this.m_ckFlip);
            this.groupBox2.Controls.Add(this.m_ckFit);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.m_cbBayerLayout);
            this.groupBox2.Controls.Add(this.m_cbPixelFormat);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.m_cbBayerConvert);
            this.groupBox2.Location = new System.Drawing.Point(2, 67);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(255, 142);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Image Control";
            // 
            // m_ckMirror
            // 
            this.m_ckMirror.AutoSize = true;
            this.m_ckMirror.Location = new System.Drawing.Point(201, 112);
            this.m_ckMirror.Name = "m_ckMirror";
            this.m_ckMirror.Size = new System.Drawing.Size(52, 17);
            this.m_ckMirror.TabIndex = 9;
            this.m_ckMirror.Text = "Mirror";
            this.m_ckMirror.UseVisualStyleBackColor = true;
            this.m_ckMirror.CheckedChanged += new System.EventHandler(this.m_ckMirror_CheckedChanged);
            // 
            // m_ckFlip
            // 
            this.m_ckFlip.AutoSize = true;
            this.m_ckFlip.Location = new System.Drawing.Point(151, 112);
            this.m_ckFlip.Name = "m_ckFlip";
            this.m_ckFlip.Size = new System.Drawing.Size(42, 17);
            this.m_ckFlip.TabIndex = 8;
            this.m_ckFlip.Text = "Flip";
            this.m_ckFlip.UseVisualStyleBackColor = true;
            this.m_ckFlip.CheckedChanged += new System.EventHandler(this.m_ckFlip_CheckedChanged);
            // 
            // m_ckFit
            // 
            this.m_ckFit.AutoSize = true;
            this.m_ckFit.Location = new System.Drawing.Point(106, 112);
            this.m_ckFit.Name = "m_ckFit";
            this.m_ckFit.Size = new System.Drawing.Size(37, 17);
            this.m_ckFit.TabIndex = 7;
            this.m_ckFit.Text = "Fit";
            this.m_ckFit.UseVisualStyleBackColor = true;
            this.m_ckFit.CheckedChanged += new System.EventHandler(this.m_ckFit_CheckedChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(5, 113);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Display Mode";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 85);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Bayer Layout";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Bayer Convert";
            // 
            // m_cbBayerLayout
            // 
            this.m_cbBayerLayout.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.m_cbBayerLayout.FormattingEnabled = true;
            this.m_cbBayerLayout.Location = new System.Drawing.Point(106, 81);
            this.m_cbBayerLayout.Name = "m_cbBayerLayout";
            this.m_cbBayerLayout.Size = new System.Drawing.Size(145, 21);
            this.m_cbBayerLayout.TabIndex = 5;
            this.m_cbBayerLayout.SelectedIndexChanged += new System.EventHandler(this.m_cbBayerLayout_SelectedIndexChanged);
            // 
            // m_cbPixelFormat
            // 
            this.m_cbPixelFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.m_cbPixelFormat.FormattingEnabled = true;
            this.m_cbPixelFormat.Location = new System.Drawing.Point(106, 25);
            this.m_cbPixelFormat.Name = "m_cbPixelFormat";
            this.m_cbPixelFormat.Size = new System.Drawing.Size(145, 21);
            this.m_cbPixelFormat.TabIndex = 1;
            this.m_cbPixelFormat.SelectedIndexChanged += new System.EventHandler(this.m_cbPixelFormat_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(5, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Pixel Format";
            // 
            // m_cbBayerConvert
            // 
            this.m_cbBayerConvert.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.m_cbBayerConvert.FormattingEnabled = true;
            this.m_cbBayerConvert.Location = new System.Drawing.Point(106, 53);
            this.m_cbBayerConvert.Name = "m_cbBayerConvert";
            this.m_cbBayerConvert.Size = new System.Drawing.Size(145, 21);
            this.m_cbBayerConvert.TabIndex = 3;
            this.m_cbBayerConvert.SelectedIndexChanged += new System.EventHandler(this.m_cbBayerConvert_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.m_btnRefresh);
            this.groupBox1.Controls.Add(this.m_cbCameraList);
            this.groupBox1.Location = new System.Drawing.Point(2, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(255, 56);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Camera List";
            // 
            // m_btnRefresh
            // 
            this.m_btnRefresh.Image = ((System.Drawing.Image)(resources.GetObject("m_btnRefresh.Image")));
            this.m_btnRefresh.Location = new System.Drawing.Point(229, 20);
            this.m_btnRefresh.Name = "m_btnRefresh";
            this.m_btnRefresh.Size = new System.Drawing.Size(21, 24);
            this.m_btnRefresh.TabIndex = 1;
            this.m_btnRefresh.UseVisualStyleBackColor = true;
            this.m_btnRefresh.Click += new System.EventHandler(this.m_btnRefresh_Click);
            // 
            // m_cbCameraList
            // 
            this.m_cbCameraList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.m_cbCameraList.FormattingEnabled = true;
            this.m_cbCameraList.Location = new System.Drawing.Point(5, 22);
            this.m_cbCameraList.Name = "m_cbCameraList";
            this.m_cbCameraList.Size = new System.Drawing.Size(219, 21);
            this.m_cbCameraList.TabIndex = 0;
            this.m_cbCameraList.SelectedIndexChanged += new System.EventHandler(this.m_cbCameraList_SelectedIndexChanged);
            // 
            // m_btnFeature
            // 
            this.m_btnFeature.Location = new System.Drawing.Point(697, 618);
            this.m_btnFeature.Name = "m_btnFeature";
            this.m_btnFeature.Size = new System.Drawing.Size(105, 25);
            this.m_btnFeature.TabIndex = 1;
            this.m_btnFeature.Text = "Feature";
            this.m_btnFeature.UseVisualStyleBackColor = true;
            this.m_btnFeature.Click += new System.EventHandler(this.m_btnFeature_Click);
            // 
            // tabControlAnotation
            // 
            this.tabControlAnotation.Controls.Add(this.tabPage1);
            this.tabControlAnotation.Controls.Add(this.tabPage2);
            this.tabControlAnotation.Location = new System.Drawing.Point(427, 0);
            this.tabControlAnotation.Name = "tabControlAnotation";
            this.tabControlAnotation.SelectedIndex = 0;
            this.tabControlAnotation.Size = new System.Drawing.Size(407, 611);
            this.tabControlAnotation.TabIndex = 11;
            // 
            // button30
            // 
            this.button30.Location = new System.Drawing.Point(1591, 668);
            this.button30.Name = "button30";
            this.button30.Size = new System.Drawing.Size(75, 23);
            this.button30.TabIndex = 70;
            this.button30.Text = "Test yoy";
            this.button30.UseVisualStyleBackColor = true;
            this.button30.Click += new System.EventHandler(this.button30_Click);
            // 
            // chkBoxRealTimeYolo
            // 
            this.chkBoxRealTimeYolo.AutoSize = true;
            this.chkBoxRealTimeYolo.Location = new System.Drawing.Point(1426, 672);
            this.chkBoxRealTimeYolo.Name = "chkBoxRealTimeYolo";
            this.chkBoxRealTimeYolo.Size = new System.Drawing.Size(114, 17);
            this.chkBoxRealTimeYolo.TabIndex = 71;
            this.chkBoxRealTimeYolo.Text = "Real time Yolo test";
            this.chkBoxRealTimeYolo.UseVisualStyleBackColor = true;
            this.chkBoxRealTimeYolo.CheckedChanged += new System.EventHandler(this.chBoxRealTimeYolo_CheckedChanged);
            // 
            // Cam3
            // 
            this.Cam3.Location = new System.Drawing.Point(11, 621);
            this.Cam3.Name = "Cam3";
            this.Cam3.Size = new System.Drawing.Size(400, 305);
            this.Cam3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Cam3.TabIndex = 72;
            this.Cam3.TabStop = false;
            // 
            // tb_CameraOrder
            // 
            this.tb_CameraOrder.Location = new System.Drawing.Point(427, 651);
            this.tb_CameraOrder.Margin = new System.Windows.Forms.Padding(2);
            this.tb_CameraOrder.Name = "tb_CameraOrder";
            this.tb_CameraOrder.Size = new System.Drawing.Size(76, 20);
            this.tb_CameraOrder.TabIndex = 73;
            this.tb_CameraOrder.Text = "120";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(428, 635);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(77, 13);
            this.label29.TabIndex = 10;
            this.label29.Text = "Cameras Order";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.Location = new System.Drawing.Point(12, 624);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(139, 24);
            this.label30.TabIndex = 74;
            this.label30.Text = "CamBanChong";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(431, 713);
            this.textBox1.Margin = new System.Windows.Forms.Padding(2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(76, 20);
            this.textBox1.TabIndex = 75;
            this.textBox1.Text = "-20";
            // 
            // button31
            // 
            this.button31.Location = new System.Drawing.Point(516, 704);
            this.button31.Name = "button31";
            this.button31.Size = new System.Drawing.Size(50, 36);
            this.button31.TabIndex = 76;
            this.button31.UseVisualStyleBackColor = true;
            this.button31.Click += new System.EventHandler(this.button31_Click);
            // 
            // button32
            // 
            this.button32.Location = new System.Drawing.Point(665, 668);
            this.button32.Name = "button32";
            this.button32.Size = new System.Drawing.Size(63, 56);
            this.button32.TabIndex = 77;
            this.button32.Text = "Auto Hut";
            this.button32.UseVisualStyleBackColor = true;
            this.button32.Click += new System.EventHandler(this.button32_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(741, 703);
            this.textBox2.Margin = new System.Windows.Forms.Padding(2);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(76, 20);
            this.textBox2.TabIndex = 78;
            this.textBox2.Text = "-31";
            // 
            // button33
            // 
            this.button33.Location = new System.Drawing.Point(671, 764);
            this.button33.Name = "button33";
            this.button33.Size = new System.Drawing.Size(50, 50);
            this.button33.TabIndex = 79;
            this.button33.Text = "Shutter Chong";
            this.button33.UseVisualStyleBackColor = true;
            this.button33.Click += new System.EventHandler(this.button33_Click);
            // 
            // button34
            // 
            this.button34.Location = new System.Drawing.Point(752, 764);
            this.button34.Name = "button34";
            this.button34.Size = new System.Drawing.Size(50, 50);
            this.button34.TabIndex = 80;
            this.button34.Text = "Shutter Chong 2";
            this.button34.UseVisualStyleBackColor = true;
            this.button34.Click += new System.EventHandler(this.button34_Click);
            // 
            // button35
            // 
            this.button35.Location = new System.Drawing.Point(590, 764);
            this.button35.Name = "button35";
            this.button35.Size = new System.Drawing.Size(50, 50);
            this.button35.TabIndex = 82;
            this.button35.Text = "Shutter Tebao";
            this.button35.UseVisualStyleBackColor = true;
            this.button35.Click += new System.EventHandler(this.button35_Click);
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(434, 745);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(102, 13);
            this.label32.TabIndex = 83;
            this.label32.Text = "Vitri Cam Khoi Lop 1";
            // 
            // NeptuneCSampleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1665, 862);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.button35);
            this.Controls.Add(this.button34);
            this.Controls.Add(this.button33);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.button32);
            this.Controls.Add(this.button31);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.tb_CameraOrder);
            this.Controls.Add(this.Cam3);
            this.Controls.Add(this.chkBoxRealTimeYolo);
            this.Controls.Add(this.button30);
            this.Controls.Add(this.btnVetebao);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button29);
            this.Controls.Add(this.button28);
            this.Controls.Add(this.button27);
            this.Controls.Add(this.button26);
            this.Controls.Add(this.m_btnFeature);
            this.Controls.Add(this.button25);
            this.Controls.Add(this.button24);
            this.Controls.Add(this.button23);
            this.Controls.Add(this.button22);
            this.Controls.Add(this.button21);
            this.Controls.Add(this.button20);
            this.Controls.Add(this.button19);
            this.Controls.Add(this.button18);
            this.Controls.Add(this.button17);
            this.Controls.Add(this.button16);
            this.Controls.Add(this.button15);
            this.Controls.Add(this.button14);
            this.Controls.Add(this.button13);
            this.Controls.Add(this.button12);
            this.Controls.Add(this.button11);
            this.Controls.Add(this.combONNXFile);
            this.Controls.Add(this.bntSaveData);
            this.Controls.Add(this.chkboxLuuvitrichong);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.YoloRepeat);
            this.Controls.Add(this.btn_SwitchImage);
            this.Controls.Add(this.chkYoloTest);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.trackBarDeltaRadi);
            this.Controls.Add(this.trackBarMinRadi);
            this.Controls.Add(this.trackBarCanny);
            this.Controls.Add(this.m_btnStop);
            this.Controls.Add(this.m_btnPlay);
            this.Controls.Add(this.checkBoxCircleDectect);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.trackBar1);
            this.Controls.Add(this.MainCameraPictureBox);
            this.Controls.Add(this.Cam2);
            this.Controls.Add(this.imageBox1);
            this.Controls.Add(this.Cam1);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.groupBox8);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.tabControlAnotation);
            this.Controls.Add(this.ffff);
            this.Name = "NeptuneCSampleForm";
            this.Text = "                          ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.NeptuneCSample_FormClosing);
            this.Load += new System.EventHandler(this.NeptuneCSample_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.NeptuneCSampleForm_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.ffff)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Cam1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cam2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MainCameraPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarCanny)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMinRadi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarDeltaRadi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox10.ResumeLayout(false);
            this.groupBox10.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.m_edMultiShotCnt)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.tabControlAnotation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Cam3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox ffff;
        private System.Windows.Forms.Button m_btnPlay;
        private System.Windows.Forms.Button m_btnStop;
        private System.Windows.Forms.Button m_btnCapture;
        private System.Windows.Forms.Timer m_TimerReceiveFPS;
        private System.Windows.Forms.Timer m_TimerReceiveFrame;
        private System.IO.Ports.SerialPort serialPort1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel_WorkCood;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel_RunIdle;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.Timer timerStatus;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.RadioButton radio100;
        private System.Windows.Forms.RadioButton radio200;
        private System.Windows.Forms.RadioButton radio400;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelOK;
        public System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.RadioButton radioFull;
        private System.Windows.Forms.PictureBox Cam1;
        private Emgu.CV.UI.ImageBox imageBox1;
        private Emgu.CV.UI.ImageBox Cam2;
        private Emgu.CV.UI.ImageBox MainCameraPictureBox;
        private System.Windows.Forms.TrackBar trackBar1;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.CheckBox checkBoxCircleDectect;
        private System.Windows.Forms.TrackBar trackBarCanny;
        private System.Windows.Forms.TrackBar trackBarMinRadi;
        private System.Windows.Forms.TrackBar trackBarDeltaRadi;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.CheckBox chkYoloTest;
        private System.Windows.Forms.Timer timerYolo;
        public System.Windows.Forms.Button btn_SwitchImage;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.CheckBox YoloRepeat;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.CheckBox chkboxLuuvitrichong;
        private System.Windows.Forms.Button bntSaveData;
        private System.Windows.Forms.ComboBox combONNXFile;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.Button button14;
        private System.Windows.Forms.Button button15;
        private System.Windows.Forms.Button button16;
        private System.Windows.Forms.Button button17;
        private System.Windows.Forms.Button button18;
        private System.Windows.Forms.Button button19;
        private System.Windows.Forms.Button button20;
        private System.Windows.Forms.Button button21;
        private System.Windows.Forms.Button button22;
        private System.Windows.Forms.Button button23;
        private System.Windows.Forms.Button button24;
        private System.Windows.Forms.Button button25;
        private System.Windows.Forms.Button button26;
        private System.Windows.Forms.Button button27;
        private System.Windows.Forms.Button button28;
        private System.Windows.Forms.Button button29;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem goToToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem savePositionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addPositionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem DeletetoolStripMenuItem;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.Button btnVetebao;
        private System.Windows.Forms.DataGridViewTextBoxColumn Descri;
        private System.Windows.Forms.DataGridViewTextBoxColumn XX;
        private System.Windows.Forms.DataGridViewTextBoxColumn YY;
        private System.Windows.Forms.DataGridViewTextBoxColumn ZZ;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.CheckBox checkBoxLuuViTri;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label LuuViTriBanChong;
        private System.Windows.Forms.Button buttonLuuViTriTeBao;
        private System.Windows.Forms.Button buttonLuuViTriBanChong;
        private System.Windows.Forms.TextBox textBoxViTriTeBao;
        private System.Windows.Forms.TextBox textBoxViTriBanChong;
        private System.Windows.Forms.CheckBox checkBoxBuKim;
        private System.Windows.Forms.CheckBox checkBoxRepeatFindCenter;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button buttonProbZ;
        private System.Windows.Forms.Label labelCameraTiltCorrectionY;
        private System.Windows.Forms.ComboBox comboBoxSendText;
        private System.Windows.Forms.Label labelCameraTiltCorrectionX;
        private System.Windows.Forms.Button buttonGetText;
        private System.Windows.Forms.CheckBox checkBoxMoveCross;
        private System.Windows.Forms.Button buttonWorkHome;
        private System.Windows.Forms.Button buttonSoiLo;
        private System.Windows.Forms.Button buttonSetHome;
        private System.Windows.Forms.Button buttonUnlock;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox tb_Zsoitot;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button buttonToCam;
        private System.Windows.Forms.Button buttonHome;
        private System.Windows.Forms.RadioButton radio20;
        private System.Windows.Forms.Button OpenComButton;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.CheckBox m_ckAutoScroll;
        private System.Windows.Forms.Button m_btnClearList;
        private System.Windows.Forms.ListView m_listLog;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button m_btnShot;
        private System.Windows.Forms.NumericUpDown m_edMultiShotCnt;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox m_cbAcquisitionMode;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button m_btnStackedROI;
        private System.Windows.Forms.Button m_btnATLLedControl;
        private System.Windows.Forms.Button m_btnThermalControl;
        private System.Windows.Forms.Button m_btnLUT;
        private System.Windows.Forms.Button m_btnAutoFocus;
        private System.Windows.Forms.Button m_btnGrab;
        private System.Windows.Forms.Button m_btnUserSet;
        private System.Windows.Forms.Button m_btnSIOControl;
        private System.Windows.Forms.Button m_btnFrameSave;
        private System.Windows.Forms.Button m_btnResolution;
        private System.Windows.Forms.Button m_btnFeature;
        private System.Windows.Forms.Button m_btnControl;
        private System.Windows.Forms.Button m_btnStrobe;
        private System.Windows.Forms.Button m_btnTrigger;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox m_edFPS;
        private System.Windows.Forms.Label m_stcReceiveFrame;
        private System.Windows.Forms.Button m_btnFpsApply;
        private System.Windows.Forms.ComboBox m_cb1394FPS;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label m_stcReceiveFps;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox m_ckMirror;
        private System.Windows.Forms.CheckBox m_ckFlip;
        private System.Windows.Forms.CheckBox m_ckFit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox m_cbBayerLayout;
        private System.Windows.Forms.ComboBox m_cbPixelFormat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox m_cbBayerConvert;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button m_btnRefresh;
        private System.Windows.Forms.ComboBox m_cbCameraList;
        private System.Windows.Forms.TabControl tabControlAnotation;
        private System.Windows.Forms.CheckBox chkboxAnnotaion;
        public System.Windows.Forms.Button button30;
        private System.Windows.Forms.CheckBox chkBoxRealTimeYolo;
        private System.Windows.Forms.Button buttonNha;
        private System.Windows.Forms.Button buttonHut;
        private System.Windows.Forms.Label A;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label28;
        private Emgu.CV.UI.ImageBox Cam3;
        private System.Windows.Forms.TextBox tb_CameraOrder;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button31;
        private System.Windows.Forms.Button button32;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox tb_Zchuanbicam;
        private System.Windows.Forms.Button button33;
        private System.Windows.Forms.Button button34;
        private System.Windows.Forms.Button button35;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.GroupBox groupBox9;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.RadioButton radioButton6;
        private System.Windows.Forms.RadioButton radioButton5;
        private System.Windows.Forms.RadioButton radioButton4;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Button ZpButon;
        private System.Windows.Forms.Button ZnButon;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.RadioButton radio001;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.RadioButton radio005;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label MotionModeLabel;
        private System.Windows.Forms.RadioButton radio05;
        private System.Windows.Forms.RadioButton radio02;
        private System.Windows.Forms.RadioButton radio01;
        private System.Windows.Forms.RadioButton radio10;
        private System.Windows.Forms.RadioButton radio1;
        private System.Windows.Forms.Button XnButon;
        private System.Windows.Forms.Button YpButon;
        private System.Windows.Forms.Button YnButon;
        private System.Windows.Forms.Button XpButon;
        private System.Windows.Forms.Label label32;
    }
}

