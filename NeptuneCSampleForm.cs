using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using NeptuneC_Interface;
using System.Threading.Tasks;
using Yolov5Net.Scorer;
using Yolov5Net.Scorer.Models;
using Microsoft.ML.OnnxRuntime;

namespace NeptuneCSample_CSharp
{

    public partial class NeptuneCSampleForm : Form
    {
        public IntPtr m_pCameraHandle = IntPtr.Zero;

        private NeptuneC_Interface.NeptuneCDevCheckCallback DeviceCheckCallbackInst;
        private NeptuneC_Interface.NeptuneCUnplugCallback DeviceUnplugCallbackInst;
        private NeptuneC_Interface.NeptuneCFrameCallback FrameCallbackInst;
        private NeptuneC_Interface.NeptuneCFrameDropCallback FrameDropCallbackInst;

        public PopupFeatureForm m_formPopupFeature = null;
        public PopupCaptureForm m_formPopupCapture = null;
        public PopupGrabForm m_formPopupGrab = null;
        public PopupResolutionForm m_formPopupResolution = null;
        public PopupTriggerForm m_formPopupTrigger = null;
        public PopupStrobeForm m_formPopupStrobe = null;
        public PopupAutoFocusForm m_formPopupAutoFocus = null;
        public PopupFrameSaveForm m_formPopupFrameSave = null;
        public PopupSIOControlForm m_formPopupSIOControl = null;
        public PopupLUTForm m_formPopupLUT = null;
        public PopupUserSetForm m_formPopupUserSet = null;
        public PopupThermalForm m_formPopupThermal = null;
        public PopupAltLedForm m_formPopupAltLed = null;
        public PopupStackedROIForm m_formPopupStackedROI = null;

        private bool m_bFrameRateSupport = true;
        private UInt64 m_uiTotalFrameCount = 0;

        delegate void SetTotalFrameCountCallback(UInt64 uiTotalFrameCount);
        long _cameraTiltCorrectionX = 0, _cameraTiltCorrectionY = 0;
        int _PicDimension = 400;
        float _scale = 4.6f / 500f / 2f; //Scale khi di chuyen bang cach bam vao anh MainCameraPictureBox hien la 500
        private Emgu.CV.Capture _capture = null;
        private Emgu.CV.Capture _capture1 = null;
        private Emgu.CV.Capture _capture2 = null;
        private bool _captureInProgress;
        private Mat _frame;
        private Mat _frame1;
        private Mat _frame2;
        private Mat _grayFrame;
        public NeptuneCSampleForm()
        {
            InitializeComponent();
            CvInvoke.UseOpenCL = false;
           

        }
        private void ProcessFrame(object sender, EventArgs arg)
        {
            if (_capture != null && _capture.Ptr != IntPtr.Zero)
            {
                _capture.Retrieve(_frame, 0);

                //CvInvoke.CvtColor(_frame, _grayFrame, ColorConversion.Bgr2Gray);

                imageBox1.Image = _frame;

                //cannyImageBox.Image = _cannyFrame;
            }
        }
        private void ProcessFrame1(object sender, EventArgs arg)
        {
            if (_capture1 != null && _capture1.Ptr != IntPtr.Zero)
            {
                _capture1.Retrieve(_frame1, 0);

                //CvInvoke.CvtColor(_frame, _grayFrame, ColorConversion.Bgr2Gray);

                Cam2.Image = _frame1;

                //cannyImageBox.Image = _cannyFrame;
            }
        }
        private void ProcessFrame2(object sender, EventArgs arg)
        {
            if (_capture2 != null && _capture2.Ptr != IntPtr.Zero)
            {
                _capture2.Retrieve(_frame2, 0);

                //CvInvoke.CvtColor(_frame, _grayFrame, ColorConversion.Bgr2Gray);

                Cam3.Image = _frame2;

                //cannyImageBox.Image = _cannyFrame;
            }
        }
        class Circle
        {
            public float X;
            public float Y;
            public float R;
        }
        class floatPoint
        {
            public float X;
            public float Y;
        }
       
        InferenceSession _inference = new InferenceSession(@".\Assests\Assets\Weights\best416.onnx");
        ToolTip TP = new ToolTip();//Tooltip de hien huong dan khi di chuot len object
        private void NeptuneCSample_Load(object sender, EventArgs e)
        {
            //Load
          


            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            NeptuneC.ntcInit();
            InitFixedItemList();
            InitCameraList();
            UpdateControlActivate();
            DeviceCheckCallbackInst = new NeptuneC_Interface.NeptuneCDevCheckCallback(DeviceCheckCallbackFunc);
            DeviceUnplugCallbackInst = new NeptuneC_Interface.NeptuneCUnplugCallback(DeviceUnplugCallbackFunc);
            FrameCallbackInst = new NeptuneC_Interface.NeptuneCFrameCallback(FrameCallbackFunc);
            NeptuneC.ntcSetDeviceCheckCallback(DeviceCheckCallbackInst, this.Handle);
           if (!serialPort1.IsOpen)
                serialPort1.Open();
            reloadCombboxFromFile(comboBoxSendText);
            reloadAllVar();
            
            TP.ShowAlways = true;
            TP.SetToolTip(tb_CameraOrder, "Nếu thứ tự 3 Camera XY ở bên trái Mà sai thì sửa textbox này rồi Restart phần mềm. VD: 120, 012,... ");
            TP.SetToolTip(imageBox1, "Nếu thứ tự 3 Camera XY ở bên trái Mà sai thì sửa textbox Cameras Order rồi Restart phần mềm. VD: 120, 012,... ");
            TP.SetToolTip(Cam2, "Nếu thứ tự 3 Camera XY ở bên trái Mà sai thì sửa textbox Cameras Order rồi Restart phần mềm. VD: 120, 012,... ");
            TP.SetToolTip(Cam3, "Nếu thứ tự 3 Camera XY ở bên trái Mà sai thì sửa textbox Cameras Order rồi Restart phần mềm. VD: 120, 012,... ");
            TP.SetToolTip(checkBoxBuKim, " Nếu khi cắm kim hút bị lệch kim chuẩn thi Tích' BuKim'. Chỉnh xong bỏ tích 'BuKim' rồi ấn 'Ve Soi' ");
            TP.SetToolTip(tb_Zsoitot, "Gắn với vị trí trục Z khi nhấn 'Ve Soi'. Chú ý: Mỗi lần in thì phải xác định lại vị trí trục z soi rõ đầu kim nhất và thay đổi tại đây ");
            TP.SetToolTip(buttonHome, "Dịch chuyển trục X,Y,Z về vị trí X=0, Y=0,Z=0");
            TP.SetToolTip(buttonGetText, "Nhấn vào để lưu vị trí tọa đọ X,Y,Z hiện tại");
            TP.SetToolTip(buttonUnlock,"khi Nếu thấy bên cạnh tọa độ X, Y, Z ở góc dưới  bên trái màn hình là chữ ' Alam' thì nhấn để chuyển sang chữ ' Idle' thì sẽ di chuyển được các trục");
            TP.SetToolTip(checkBoxLuuViTri, "Tích để lưu vị trí của TB hoặc Bàn Chông, bỏ  Tich để di chuyển để vị trí vừa lưu. ");
            TP.SetToolTip(chkboxLuuvitrichong, "Tích để lưu vị trí của Kim trên Bàn Chông, bỏ  Tich để di chuyển đến vị trí vừa lưu. ");
            TP.SetToolTip(m_btnFeature, "Điều chỉnh độ sáng của Camera. Lưu ý: Chỉ được chỉnh độ sáng 'Shutter', không được chỉnh các thông số khác ");
            TP.SetToolTip(chkBoxRealTimeYolo, "Tích để bật chế độ nhận diện kim trên bàn chông và xác định tâm để Cắm ");
            TP.SetToolTip(button32, "Auto Hut Khoi Theo Vi Tri Da Chuan");
            TP.SetToolTip(textBox2, "Vi tri hut khoi tot");
            TP.SetToolTip(textBox1, "Vi tri cam khoi vao kim");
            //TP.SetToolTip();
            try
            {

                _capture = new Emgu.CV.Capture((CaptureType)_Cam0);
                _capture1 = new Emgu.CV.Capture((CaptureType)_Cam1);
                _capture2 = new Emgu.CV.Capture((CaptureType)_Cam2);
                _capture.ImageGrabbed += ProcessFrame;
                _capture1.ImageGrabbed += ProcessFrame1;
                _capture2.ImageGrabbed += ProcessFrame2;
              // _capture.SetCaptureProperty(Emgu.CV.CvEnum.CapProp.AutoExposure, 0.25);
              //  _capture.SetCaptureProperty(Emgu.CV.CvEnum.CapProp.Exposure, 0.25);
            }
            catch (NullReferenceException excpt)
            {
                MessageBox.Show(excpt.Message);
            }
            _frame = new Mat();
            _frame1 = new Mat();
            _frame2 = new Mat();


            //reloadVTBanChongFromFile(VTBanChong);

            ///////////////////////
            SessionOptions so = new SessionOptions();
            //so.GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_EXTENDED;
            so.GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL;
            so.AppendExecutionProvider_CUDA(deviceId: 0);   /// Dùng GPU  thứ nhất để nhận dạng
            so.ExecutionMode = ExecutionMode.ORT_SEQUENTIAL;
            _inference = new InferenceSession(@".\Assests\Assets\Weights\best416.onnx",so);
            ////////////////

            if (_capture1 != null) _capture1.Start();
            if (_capture != null) _capture.Start();
            if (_capture2 != null) _capture2.Start();
            string[] files = Directory.GetFiles(@".\Assests\Assets\Weights");
            foreach (string filePath in files) combONNXFile.Items.Add(Path.GetFileName(filePath));

            string path = "./Assests/position.txt";
            string[] lines = File.ReadAllLines(path);
            string[] values;
            for (int i = 0; i < lines.Length; i++)
            {
                values = lines[i].ToString().Split('|');
                string[] row = new string[values.Length];

                for (int j = 0; j < values.Length; j++)
                {
                    row[j] = values[j].Trim();
                }
                dataGridView1.Rows.Add(row);                
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null)
                    if (row.Cells[0].Value.ToString().Contains( "_vitriChong"))
                    {
                         
                        _vitrikim[int.Parse(row.Cells[0].Value.ToString().Substring(11)) ] = "X" + row.Cells[1].Value.ToString() + "Y" + row.Cells[2].Value.ToString() + "Z" + row.Cells[3].Value.ToString();
                       // break;
                    }
                if (row.Cells[0].Value != null)
                    if (row.Cells[0].Value.ToString().Contains("_ViTriBanChong"))
                    {
                        textBoxViTriBanChong.Text= "G90 X"+ row.Cells[1].Value.ToString() + "Y" + row.Cells[2].Value.ToString() + "Z" + row.Cells[3].Value.ToString()+"F2000";

                       // break;
                    }
                if (row.Cells[0].Value != null)
                    if (row.Cells[0].Value.ToString().Contains("_ViTriTeBao"))
                    {
                        textBoxViTriTeBao.Text = "G90 X" + row.Cells[1].Value.ToString() + "Y" + row.Cells[2].Value.ToString() + "Z" + row.Cells[3].Value.ToString() + "F2000";

                       // break;
                    }
                if (row.Cells[0].Value != null)
                    if (row.Cells[0].Value.ToString().Contains("_ViTriZHutTot"))
                    {
                        textBox2.Text = "G90 X" + row.Cells[1].Value.ToString() + "Y" + row.Cells[2].Value.ToString() + "Z" + row.Cells[3].Value.ToString() + "F2000";

                        // break;
                    }

            }
  
        } 
        YoloScorer<YoloCocoModel> scorer = new YoloScorer<YoloCocoModel>();
        private string[] GetDataFromGridview(string s)
        {
            DataGridViewRow rowi = null;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null)
                    if (row.Cells[0].Value.ToString().Contains(s))
                    {
                        rowi = row;
                        //_vitrikim[int.Parse(row.Cells[0].Value.ToString().Substring(11))] = "X" + row.Cells[1].Value.ToString() + "Y" + row.Cells[2].Value.ToString() + "Z" + row.Cells[3].Value.ToString();
                        break;
                    }

            }
            return new string[] { rowi.Cells[1].Value.ToString(), rowi.Cells[2].Value.ToString(), rowi.Cells[3].Value.ToString() };
        }
        private void UpdateDataInTable(string Description, string x, string y, string z)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null)
                    if (row.Cells[0].Value.ToString() == Description)//"_vitriChong" + bt.Text)
                    {
                        row.Cells[1].Value = x;
                        row.Cells[2].Value = y;
                        row.Cells[3].Value = z;
                        break;
                    }
            }
        }
        private void SaveDataToTXT()
        {
            string path = "./Assests/position.txt";
            TextWriter writer = new StreamWriter(path);

            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++) // rows
            {

                for (int j = 0; j < dataGridView1.Columns.Count; j++) // columns
                {
                    if (j == dataGridView1.Columns.Count - 1) // if last column
                    {
                        writer.Write("\t" + dataGridView1.Rows[i].Cells[j].Value.ToString());
                    }

                    else
                        writer.Write("\t" + dataGridView1.Rows[i].Cells[j].Value.ToString() + "\t" + "|");

                }

                writer.WriteLine("");

            }

            writer.Close();
        }

       
        private void reloadAllVar()
        {
            string s;
            try
            {
                using (StreamReader varsr = new StreamReader(System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath) + @"\AllVar.txt"))
                {
                    while (!varsr.EndOfStream)
                    {
                        s = varsr.ReadLine();//"_cameraTiltCorrectionX = " + _cameraTiltCorrectionX.ToString()
                        if (s.Contains("_cameraTiltCorrectionX =")) { _cameraTiltCorrectionX = long.Parse(s.Substring(s.IndexOf("=") + 1)); }
                        if (s.Contains("_cameraTiltCorrectionY =")) _cameraTiltCorrectionY = long.Parse(s.Substring(s.IndexOf("=") + 1));
                        labelCameraTiltCorrectionX.Text = _cameraTiltCorrectionX.ToString();
                        labelCameraTiltCorrectionY.Text = _cameraTiltCorrectionY.ToString();
                        if (s.Contains("_ToolOffsetX =")) { _ToolOffsetX = float.Parse(s.Substring(s.IndexOf("=") + 1)); }
                        if (s.Contains("_ToolOffsetY =")) { _ToolOffsetY = float.Parse(s.Substring(s.IndexOf("=") + 1)); }
                        if (s.Contains("_CamerasOrder =")) { tb_CameraOrder.Text = s.Substring(s.IndexOf("=") + 1) ; _Cam0 = uint.Parse(s.Substring(s.IndexOf("=") + 2,1)); _Cam1 = uint.Parse(s.Substring(s.IndexOf("=") + 3, 1)); _Cam2 = uint.Parse(s.Substring(s.IndexOf("=") + 4,1)); }


                    }
                   
                } // End Using`
            }
            catch (Exception e)
            {
                //process exception
            }
        }
        private void NeptuneCSample_FormClosing(object sender, FormClosingEventArgs e)
        {
            CloseCameraHandle();

            NeptuneC.ntcUninit();
            saveComboboxInFile(comboBoxSendText);
            saveVariableToFile();
            //saveVTBanChongInFile(VTBanChong);
          
            _capture.Pause();
            _capture1.Pause();
            _capture.Dispose();
            _capture1.Dispose();
            _capture2.Pause();
            _capture2.Dispose();
            SaveDataToTXT();
        }
        uint _Cam0 = 0, _Cam1 = 1, _Cam2 = 2;//Cac bien de thay doi vi tri camera ben phia trai neu bi sai thu tu
        
        private void saveVariableToFile()
        {
            //saveComboboxInFile(System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath) + @"\" + comboBox.Name.ToString() + ".txt", comboBox);
            try
            {
                using (StreamWriter varsw = new StreamWriter(System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath) + @"\AllVar.txt"))
                {
                    varsw.WriteLine("_cameraTiltCorrectionX = " + _cameraTiltCorrectionX.ToString());
                    varsw.WriteLine("_cameraTiltCorrectionY = " + _cameraTiltCorrectionY.ToString());
                    varsw.WriteLine("_ToolOffsetX = " + _ToolOffsetX.ToString());
                    varsw.WriteLine("_ToolOffsetY = " + _ToolOffsetY.ToString());
                    varsw.WriteLine("_CamerasOrder = " + tb_CameraOrder.Text.Trim());
                } // End Using`
            }
            catch (Exception e)
            {
                //process exception
            }
        }

        private void saveComboboxInFile(ComboBox comboBox)
        {
            saveComboboxInFile(System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath) + @"\" + comboBox.Name.ToString() + ".txt", comboBox);
        }
        private void saveComboboxInFile(String comboboxFileName, ComboBox comboBox)
        {
            //--------------------------------------------------------
            //- Store the combobox values in a file. 1 value = 1 line
            //--------------------------------------------------------
            //if (comboboxFileName == null) comboboxFileName = System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath) + @"\" + comboBox.Name.ToString() + ".txt";

            try
            {
                using (StreamWriter comboboxsw = new StreamWriter(comboboxFileName))
                {
                    foreach (var cfgitem in comboBox.Items)
                    {
                        comboboxsw.WriteLine(cfgitem);
                    }
                } // End Using`
            }
            catch (Exception e)
            {
                //process exception
            }
        }


        private void reloadCombboxFromFile(ComboBox comboBox)
        {
            try
            {
                reloadCombboxFromFile(System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath) + @"\" + comboBox.Name.ToString() + ".txt", comboBox);
            }
            catch
            {

            }
        }
        private void reloadCombboxFromFile(string comboboxFileName, ComboBox comboBox)
        {
            //-------------------------------------------------
            //- Read the values back into the combobox
            //------------------------------------------------- 
            try
            {
                using (StreamReader comboboxsr = new StreamReader(comboboxFileName))
                {
                    while (!comboboxsr.EndOfStream)
                    {
                        string itemread = comboboxsr.ReadLine();
                        comboBox.Items.Add(itemread);
                    }
                } // End Using
            }
            catch (DirectoryNotFoundException dnf)
            {
                // Exception Processing
            }
            catch (FileNotFoundException fnf)
            {
                // Exception Processing
            }
            catch (Exception e)
            {
                // Exception Processing
            }
        }
        //private void saveVTBanChong(VTBanChong VTBanChong)
        //{
        //    saveComboboxInFile(System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath) + @"\" + VTBanChong.Name.ToString() + ".txt", VTBanChong);
        //}
        //private void saveVTBanChongInFile(String VTBanChongFileName, VTBanchong VTBanChong)
        //{
            
        //    try
        //    {
        //        using (StreamWriter VTBanChongsw = new StreamWriter(VTBanChongFileName))
        //        {
        //            foreach (var cfgitem in VTBanChong.Items)
        //            {
        //                VTBanChongsw.WriteLine(cfgitem);
        //            }
        //        } // End Using`
        //    }
        //    catch (Exception e)
        //    {
        //        //process exception
        //    }
        //}
        //private void reloadVTBanChongFromFile(VTBanChong VTBanChong)
        //{
        //    try
        //    {
        //        reloadVTBanChongFromFile(System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath) + @"\" + VTBanChong.Name.ToString() + ".txt", VTBanChong);
        //    }
        //    catch
        //    {

        //    }
        //}
        //private void reloadVTBanChongFromFile(string VTBanChongFileName, VTBanchong VTBanChong)
        //{
        //    //-------------------------------------------------
        //    //- Read the values back into the combobox
        //    //------------------------------------------------- 
        //    try
        //    {
        //        using (StreamWriter VTBanChongsw = new StreamWriter(VTBanChongFileName))
        //        {
        //            foreach (var cfgitem in VTBanChong.Items)
        //            {
        //                VTBanChongsw.WriteLine(cfgitem);
        //            }
        //        } // End Using
        //    }
        //    catch (DirectoryNotFoundException dnf)
        //    {
        //        // Exception Processing
        //    }
        //    catch (FileNotFoundException fnf)
        //    {
        //        // Exception Processing
        //    }
        //    catch (Exception e)
        //    {
        //        // Exception Processing
        //    }
        //}

        

       
        
        private void FrameCallbackFunc(ref NEPTUNE_IMAGE stImage, IntPtr pContext)
        {
            m_uiTotalFrameCount++;
            CheckForIllegalCrossThreadCalls = false;
            //UInt32 nBits;
            NEPTUNE_IMAGE_SIZE stImageSize = new NEPTUNE_IMAGE_SIZE();
            UInt32 uiBufSize = (UInt32)(stImageSize.nSizeX * stImageSize.nSizeY * 3);           
            byte[] managedArray = new byte[stImage.uiSize];
            Marshal.Copy(stImage.pData, managedArray, 0, (int)(stImage.uiSize));
            Mat img_C = new Mat((int)stImage.uiHeight, (int)stImage.uiWidth, DepthType.Cv8U, 1);            
            img_C.SetTo<byte>(managedArray);
            //img_C.Bitmap.
            Stopwatch stopwatch = Stopwatch.StartNew();
            Image<Bgr, Byte> buffer_img = img_C.ToImage<Bgr, Byte>().Rotate(180,new Bgr(Color.White));          //Do Quay Camera 180 nen chuyen
            stopwatch.Stop();
            label14.Text = (stopwatch.ElapsedMilliseconds.ToString());

            long offsetX = (int)Math.Round(stImage.uiWidth / 2f - _PicDimension / 2f);
            long offsetY = (int)Math.Round(stImage.uiHeight / 2f - _PicDimension / 2f);
            offsetX -= _cameraTiltCorrectionX / 2;
            offsetY -= _cameraTiltCorrectionY / 2;
            _PicDimension = radio100.Checked ? 100 : _PicDimension;
            _PicDimension = radio400.Checked ? 400 : _PicDimension;
            _PicDimension = radio200.Checked ? 200 : _PicDimension;
            _PicDimension = radioFull.Checked ? 1800 : _PicDimension;
            buffer_img.ROI = new Rectangle(new Point((int)offsetX, (int)offsetY), new Size(_PicDimension, _PicDimension));
            ///    ////////////////
            if (checkBoxCircleDectect.Checked)
            {
                int cannyvalue1 = trackBarCanny.Value * 5 + 30;
                int cannyvalue2 = trackBar1.Value * 10 + 30;
                Image<Gray, byte> gray = new Image<Gray, byte>(buffer_img.Width, buffer_img.Height);
                CvInvoke.CvtColor(buffer_img, gray, ColorConversion.Bgr2Gray);
                //////////////////
                CircleF[] circles = gray.HoughCircles(
                new Gray(cannyvalue1),//Canny Thres
               new Gray(cannyvalue2),// Accummulator
                  2,// dp
                   10, //min distace
                    trackBarMinRadi.Value, //min radius
                    trackBarMinRadi.Value + trackBarDeltaRadi.Value   //max radius
                   )[0];
                Image<Bgr, Byte> circleImage = buffer_img.Clone();
                foreach (CircleF circle in circles)
                    circleImage.Draw(circle, new Bgr(Color.Brown), 2);
                buffer_img = circleImage;
            }

            /////////////
            
            if (chkBoxRealTimeYolo.Checked)
            {
                stopwatch = Stopwatch.StartNew();
                List<YoloPrediction> predictions = scorer.Predict(buffer_img.Bitmap, _inference);// da them _inference de truyen vao scorer khong moi lan goi laij mootj lan khoi ddong Scorer
                stopwatch.Stop();
                label13.Text = (stopwatch.ElapsedMilliseconds.ToString());
                var graphics = Graphics.FromImage(buffer_img.Bitmap);
                CX = 200;CY = 200;
                float scale = _scale * (radio100.Checked ? 0.5f : (radio200.Checked ? 1 : (radio400.Checked ? 2 : (radioFull.Checked ? 9 : 1))));
                foreach (var prediction in predictions) // iterate each prediction to draw results
                {
                    double score = Math.Round(prediction.Score, 2);

                    graphics.DrawRectangles(new Pen(prediction.Label.Color, 1),
                        new[] { prediction.Rectangle });

                    // var (x, y) = (prediction.Rectangle.X - 3, prediction.Rectangle.Y - 23);

                    //graphics.DrawString($"{prediction.Label.Name} ({score})",
                    //    new Font("Consolas", 16, GraphicsUnit.Pixel), new SolidBrush(prediction.Label.Color),
                    //    new PointF(x, y));
                    // richTextBox1.Text = (Math.Round(prediction.Score * 100).ToString() + ";X=" + Math.Round(prediction.Rectangle.X).ToString() + ";Y=" + Math.Round(prediction.Rectangle.Y).ToString() + ";Sx=" + Math.Round(prediction.Rectangle.Width).ToString() + ";Sy=" + Math.Round(prediction.Rectangle.Height).ToString());
                    float pridicXCenter = prediction.Rectangle.X +  prediction.Rectangle.Width/2f;
                    float pridicYCenter = prediction.Rectangle.Y +  prediction.Rectangle.Height/2f;
                    if (Math.Sqrt((CX - 100) * (CX - 100) + (CY - 100) * (CY - 100)) > Math.Sqrt((pridicXCenter - 100) * (pridicXCenter - 100) + (pridicYCenter - 100) * (pridicYCenter - 100))) { CX = (int)pridicXCenter; CY = (int)pridicYCenter; }
                }
                richTextBox1.Text = CX.ToString() + CY.ToString();
                float delta_x = -(CX * MainCameraPictureBox.Width / 200f - MainCameraPictureBox.Width / 2f) * scale; // chia 200 la kich thuoc anh 200x200
                float delta_y = -(CY * MainCameraPictureBox.Width / 200f - MainCameraPictureBox.Width / 2f) * scale;
                string str_x = "G91 G1 X " + delta_x.ToString() + "F1000";
                string str_y = "G91 G1 Y " + (-delta_y).ToString() + "F1000";
                if (m_uiTotalFrameCount / 5f == m_uiTotalFrameCount / 5 && (Math.Abs(CX-100)>1 || Math.Abs(CY - 100) > 1)&&(Math.Abs(CX - 100) < 20 && Math.Abs(CY - 100) < 20))
                {
                    CNCcodefarse(str_x);
                    CNCcodefarse(str_y);
                }
                
            }
            //buffer_img.Draw(new LineSegment2D(new Point(0, CY), new Point(CX, CY)), new Bgr(255, 0, 0), 1);
            //buffer_img.Draw(new LineSegment2D(new Point(CX, 0), new Point(CX, CY)), new Bgr(255, 0, 0), 1);
            if (_HienCross)
            {
                int gridSize = 2; // change value with slider
                for (int i = 0; i < gridSize; i++)
                {
                    int gridPoint = (i + 1) * _PicDimension / (gridSize + 1);
                    buffer_img.Draw(new LineSegment2D(new Point(0, gridPoint), new Point(_PicDimension, gridPoint)), new Bgr(0, 255, 0), 1);
                    buffer_img.Draw(new LineSegment2D(new Point(gridPoint, 0), new Point(gridPoint, _PicDimension)), new Bgr(0, 255, 0), 1);
                }
                buffer_img.Draw(new LineSegment2D(new Point(0, _PicDimension / 2), new Point(_PicDimension, _PicDimension / 2)), new Bgr(0, 0, 255), 1);
                buffer_img.Draw(new LineSegment2D(new Point(_PicDimension / 2, 0), new Point(_PicDimension / 2, _PicDimension)), new Bgr(0, 0, 255), 1);

                //cropped_img.Draw(new Cross2DF(new PointF(_PicDimension / 2, _PicDimension / 2), 100f, 100f), new Bgr(255, 0, 0), 1);
            }

            MainCameraPictureBox.Image = buffer_img;
            
            //buffer_img.Save("./textBoxViTriTeBao.jpg");
            //MainCameraPictureBox.Image = img.ToImage<Gray, byte>().ToBitmap();            
        }
       

        private void OpenComButton_Click(object sender, EventArgs e)
        {
            if (!serialPort1.IsOpen)
                serialPort1.Open();
            serialPort1.Write("G90 G21 \n");
            serialPort1.Write("$X\n");

        }
        bool BackflashX = true, BackflashY = true; // true is Positive false is negative
        float BackflashXf = 0.02f, BackflashYf = 0.02f;
        private void CNCcodefarse(string s)
        {
            // float XResol = 1, YResol = 1;
            string xs, ys, zs, ValidCommand = "";
            float xf, yf, zf;
            if (s.Contains("X"))
            {
                xs = s.Substring(s.IndexOf('X') + 1, s.IndexOf('F') - s.IndexOf('X') - 1);
                xf = float.Parse(xs);
                xf = xf + (BackflashXf * xf < 0 ? 0.01f * xf / Math.Abs(xf) : 0f);
                if (BackflashXf * xf < 0) BackflashXf = -BackflashXf;
                //xf = ((float)Math.Round(xf / XResol)) * XResol;//lam tron 

                ValidCommand += " X" + xf.ToString();
            }
            if (s.Contains("Y"))
            {
                ys = s.Substring(s.IndexOf('Y') + 1, s.IndexOf('F') - s.IndexOf('Y') - 1);
                yf = float.Parse(ys);
                yf = yf + (BackflashYf * yf < 0 ? 0.01f * yf / Math.Abs(yf) : 0f);
                if (BackflashYf * yf < 0) BackflashYf = -BackflashYf;
                //xf = ((float)Math.Round(xf / XResol)) * XResol;//lam tron 

                ValidCommand += " Y" + yf.ToString();
            }
            if (s.Contains("Z"))
            {
                if (s.Contains("F"))
                zs = s.Substring(s.IndexOf('Z') + 1, s.IndexOf('F') - s.IndexOf('Z') - 1);
                else zs = s.Substring(s.IndexOf('Z') + 1, s.Length - s.IndexOf('Z') - 1);
                zf = float.Parse(zs);
                ValidCommand += " Z" + zf.ToString();
            }
            if (s.Contains("G0"))
            {
                ValidCommand = "G0" + ValidCommand;
            }
            if (s.Contains("G1"))
            {
                ValidCommand = "G1" + ValidCommand;
            }
            if (s.Contains("G91"))
            {

                MotionModeLabel.Text = "G91";
                ValidCommand = "G91" + ValidCommand;

            }

            if (s.Contains("G90"))
            {
                MotionModeLabel.Text = "G90";
                ValidCommand = "G90" + ValidCommand;

            }
            //serialPort1.Write(ValidCommand + "F1000\n");

            //float xf, yf, zf;
            //if (MotionModeLabel.Text == "G91")
            //{
            //    ValidCommand = "G1";

            //    if (s.Contains("X"))
            //    {
            //        xs = s.Substring(s.IndexOf('X') + 1, s.IndexOf('F') - s.IndexOf('X') - 1);
            //        xf = float.Parse(xs);
            //        xf = ((float)Math.Round(xf / XResol)) * XResol;
            //        ValidCommand += " X" + xf.ToString();
            //        // statusStrip1.Items[0].Text = (float.Parse(statusStrip1.Items[0].Text) + xf).ToString();
            //    }
            //    if (s.Contains("Y"))
            //    {
            //        ys = s.Substring(s.IndexOf('Y') + 1, s.IndexOf('F') - s.IndexOf('Y') - 1);
            //        yf = float.Parse(ys);
            //        yf = ((float)Math.Round(yf / YResol)) * YResol;
            //        ValidCommand += " Y" + yf.ToString();
            //        // statusStrip1.Items[2].Text = (float.Parse(statusStrip1.Items[2].Text) + yf).ToString();
            //    }
            //    if (s.Contains("Z"))
            //    {
            //        zs = s.Substring(s.IndexOf('Z') + 1, s.IndexOf('F') - s.IndexOf('Z') - 1);
            //        zf = float.Parse(zs);
            //        zf = ((float)Math.Round(zf / ZResol)) * ZResol;
            //        ValidCommand += " Z" + zf.ToString();
            //        //  statusStrip1.Items[4].Text = (float.Parse(statusStrip1.Items[4].Text) + zf).ToString();
            //    }
            //}
            //else
            //{

            //    ValidCommand = "G1";

            //    if (s.Contains("X"))
            //    {
            //        xs = s.Substring(s.IndexOf('X') + 1, s.IndexOf('F') - s.IndexOf('X') - 1);
            //        xf = float.Parse(xs);
            //        xf = ((float)Math.Round(xf / XResol)) * XResol;
            //        ValidCommand += " X" + xf.ToString();
            //        // statusStrip1.Items[0].Text = xf.ToString();
            //    }
            //    if (s.Contains("Y"))
            //    {
            //        ys = s.Substring(s.IndexOf('Y') + 1, s.IndexOf('F') - s.IndexOf('Y') - 1);
            //        yf = float.Parse(ys);
            //        yf = ((float)Math.Round(yf / YResol)) * YResol;
            //        ValidCommand += " Y" + yf.ToString();
            //        //   statusStrip1.Items[2].Text = yf.ToString();
            //    }
            //    if (s.Contains("Z"))
            //    {
            //        zs = s.Substring(s.IndexOf('Z') + 1, s.IndexOf('F') - s.IndexOf('Z') - 1);
            //        zf = float.Parse(zs);
            //        zf = ((float)Math.Round(zf / ZResol)) * ZResol;
            //        ValidCommand += " Z" + zf.ToString();
            //        //  statusStrip1.Items[4].Text = zf.ToString();323
            //    }
            //}
            if (s.Contains("F"))
            {
                string fs;
                fs = s.Substring(s.IndexOf('F'));
                ValidCommand += " " + fs;
            }
            else
            {
                ValidCommand += " F100";
            }
            serialPort1.Write(ValidCommand + "\n");
            return;
        }
        string _distance;
        private void YpButon_Click(object sender, EventArgs e)
        {
            CNCcodefarse("G91");
            if (sender is Button)
            {
                Button bt = (Button)sender;
                if (radio001.Checked) _distance = "0.01";
                if (radio005.Checked) _distance = "0.05";
                if (radio01.Checked) _distance = "0.1";
                if (radio02.Checked) _distance = "0.2";
                if (radio05.Checked) _distance = "0.5";
                if (radio1.Checked) _distance = "1";
                if (radio10.Checked) _distance = "10";
                if (radio20.Checked) _distance = "20";

                switch (bt.Name)
                {
                    case "YpButon":
                        CNCcodefarse("G91 G1 Y" + _distance + "F1000");
                        if (checkBoxBuKim.Checked) _ToolOffsetY += float.Parse(_distance);
                        break;

                    case "YnButon":
                        CNCcodefarse("G91 G1 Y-" + _distance + "F1000");
                        if (checkBoxBuKim.Checked) _ToolOffsetY -= float.Parse(_distance);
                        break;

                    case "XnButon":
                        CNCcodefarse("G91 G1 X+" + _distance + "F1000");
                        if (checkBoxBuKim.Checked) _ToolOffsetX += float.Parse(_distance);
                        break;

                    case "XpButon":
                        CNCcodefarse("G91 G1 X-" + _distance + "F1000");
                        if (checkBoxBuKim.Checked) _ToolOffsetX -= float.Parse(_distance);
                        break;

                 
                
                }
                CNCcodefarse("G90");
                UpdateStatus();
            }
        }

        private void NeptuneCSampleForm_Paint(object sender, PaintEventArgs e)
        {
        }

        private void m_stcDisplayWnd_VisibleChanged(object sender, EventArgs e)
        {

        }

        private void m_stcDisplayWnd_Validated(object sender, EventArgs e)
        {

        }



        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton bt = (RadioButton)sender;
            _distance = bt.Text;
        }

        private void pictureBoxOverlay_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MainCameraPictureBox_Paint(object sender, PaintEventArgs e)
        {
            pictureBoxOverlay_Paint(sender, e);
        }
        bool _HienCross = true;
        private void MainCameraPictureBox_Click(object sender, EventArgs e)
        {
            var mouseEventArgs = e as MouseEventArgs;
            if (mouseEventArgs.Button == System.Windows.Forms.MouseButtons.Left)
            {
                if (!checkBoxMoveCross.Checked)
                {

                    float scale = _scale * (radio100.Checked ? 0.5f : (radio200.Checked ? 1 : (radio400.Checked ? 2 : (radioFull.Checked ? 9 : 1))));
                    // scale *= 11f / 11.4f;
                    float delta_x = -(mouseEventArgs.X - MainCameraPictureBox.Width / 2) * scale;
                    float delta_y = -(mouseEventArgs.Y - MainCameraPictureBox.Height / 2) * scale;
                    string str_x = "G91 G1 X " + delta_x.ToString() + "F1000";
                    string str_y = "G91 G1 Y " + delta_y.ToString() + "F1000";
                    serialPort1.Write(str_x + "\n" + str_y + "\n");
                }
                else
                {
                    _cameraTiltCorrectionX += MainCameraPictureBox.Width / 2 - mouseEventArgs.X;
                    _cameraTiltCorrectionY += MainCameraPictureBox.Height / 2 - mouseEventArgs.Y;
                    labelCameraTiltCorrectionX.Text = _cameraTiltCorrectionX.ToString();
                    labelCameraTiltCorrectionY.Text = _cameraTiltCorrectionY.ToString();
                }
            }
            else if (mouseEventArgs.Button == System.Windows.Forms.MouseButtons.Right)
            {
                _HienCross = !_HienCross;
            }
        }

        private void buttonHome_Click(object sender, EventArgs e)
        {
            serialPort1.Write("$H\n");
            serialPort1.Write("G10 L20 P1 X0Y0Z0\n");
            serialPort1.Write("G91 G1 X74.081Y-197.32Z0 F1000\n");
            serialPort1.Write("G10 L20 P1 X0Y0Z0\n");
        }

        private void timerStatus_Tick(object sender, EventArgs e)
        {
            UpdateStatus();
        }
        private void button1_Click(object sender, EventArgs e)
        {

           


        }
        private void buttonToCam_Click(object sender, EventArgs e)
        {
            chkBoxRealTimeYolo.Checked = false;
            // G90 X-4.328Y - 10.336Z - 21.76 Kim chuan
            // G91 X35.298 Y - 0.802 Z - 12 Del ta kim chuan
            CNCcodefarse("G91 G1 Z10 F5000");
            CNCcodefarse("G91 G1 X" + _ToolOffsetX.ToString() + "F5000");
            CNCcodefarse("G91 G1 Y" + _ToolOffsetY.ToString() + "F1000");
            CNCcodefarse("G90 G1 Z" + tb_Zchuanbicam.Text+" F5000");
            CNCcodefarse("G91");
        }

        private void buttonVeSoi_Click(object sender, EventArgs e)
        {

            // G90 X-4.328Y - 10.336Z - 21.76 Kim chuan
            // G91 X35.298 Y - 0.802 Z - 12 Del ta kim chuan
            CNCcodefarse("G91 G1 Z10 F5000");
            CNCcodefarse("G91 G1 X" + (-1 * _ToolOffsetX).ToString() + " F5000");
            CNCcodefarse("G91 G1 Y" + (-1 * _ToolOffsetY).ToString() + " F1000");
            CNCcodefarse("G90 G1 Z" + tb_Zsoitot.Text + "F5000");
            SetcameraShutter(int.Parse(GetDataFromGridview("_CamShutterChong")[0]));


        }

        string _serialReadedString = "";
        float _X, _Y, _Z;

        private void buttonSetHome_Click(object sender, EventArgs e)
        {
            serialPort1.Write("G10 L20 P1 X0Y0Z0\n");
        }

        private void buttonSoiLo_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                serialPort1.Write("G90 G1 X-39.554 Y-9.486 Z-4 F1000\n");
            }
        }

        private void buttonWorkHome_Click(object sender, EventArgs e)
        {
            //float X = -39.254f, Y = -7.187f, Z = 6.301f; //Vi tri ngam giua lo ???
            float X = 0f, Y = 0f, Z = 0f; //Work Home
            if (serialPort1.IsOpen)
            {
                if (_Z < Z) // Rise to Z first
                {
                    serialPort1.Write("G90 G1 Z" + Z.ToString() + " F1000\n");
                    serialPort1.Write("G90 G1  X" + X.ToString() + "Y" + Y.ToString() + "F1000\n");
                }
                else
                {
                    serialPort1.Write("G90 G1  X" + X.ToString() + "Y" + Y.ToString() + "F1000\n");
                    serialPort1.Write("G90 G1 Z" + Z.ToString() + " F1000\n");
                }
            }
        }


        private void buttonGetText_Click(object sender, EventArgs e)
        {

            if (toolStripStatusLabel_RunIdle.Text == "Idle") comboBoxSendText.Items.Add("G90 X" + _X.ToString() + "Y" + _Y.ToString() + "Z" + _Z.ToString());
        }

        private void buttonProbZ_Click(object sender, EventArgs e)
        {
            CNCcodefarse("G91");
            serialPort1.Write("G38.2 Z - 10 F2\n");
            serialPort1.Write("G91 G0 Z0.1\n");
            CNCcodefarse("G90");

        }

        private string UpdateStatus()
        {
            //_serialReadedString = "";

            try
            {   
                _ok = false;
            }
            catch { }
            if (serialPort1.IsOpen)serialPort1.Write("?\n");
            while (_ok == false) { Application.DoEvents(); if (toolStripStatusLabel_RunIdle.Text == "Alarm") return (""); }
            return "ok";
        }

        private floatPoint TouchFind(float X0, float Y0, string Axis, string Direction, float D2)
        {
            //[PRB:-0.953,0.000,0.000:1]
            timerStatus.Enabled = false;
            floatPoint P = new floatPoint();
            try
            {
                _ok = false;
            }
            catch { }

            //_serialReadedString = "";
            serialPort1.Write("G91 G38.2 " + Axis + Direction + "20 F40\n");
            while (_ok == false) { Application.DoEvents(); if (toolStripStatusLabel_RunIdle.Text == "Alarm") { timerStatus.Enabled = true; return (P); } }

            UpdateStatus();
            try
            {
                _ok = false;
            }
            catch { }
            serialPort1.Write("G91 G1" + Axis + (Direction == "+" ? "-" : "+") + D2 + "F40\n");
            while (_ok == false) { Application.DoEvents(); if (toolStripStatusLabel_RunIdle.Text == "Alarm") { timerStatus.Enabled = true; return (P); } }
            UpdateStatus();
            try
            {
                _ok = false;
            }
            catch { }
            // _serialReadedString = "";
            serialPort1.Write("G91 G38.2" + Axis + Direction + "20 F2\n");
            while (_ok == false) { Application.DoEvents(); if (toolStripStatusLabel_RunIdle.Text == "Alarm") { timerStatus.Enabled = true; return (P); } }
            UpdateStatus();

            P.X = _X;
            P.Y = _Y;

            while (_ok == false) { Application.DoEvents(); if (toolStripStatusLabel_RunIdle.Text == "Alarm") { timerStatus.Enabled = true; return (P); } }
            try
            {
                _ok = false;
            }
            catch { }
            serialPort1.Write("G90 G1X" + X0.ToString() + "Y" + Y0.ToString() + "F60\n");
            while (_ok == false) { Application.DoEvents(); if (toolStripStatusLabel_RunIdle.Text == "Alarm") { timerStatus.Enabled = true; return (P); } }
            UpdateStatus();
            timerStatus.Enabled = true;
            return P;
        }
        //private floatPoint TouchFindm(float X0, float Y0, string Axis, string Direction, float D2)
        //{
        //    try
        //    {
        //        toolStripStatusLabelOK.Text = "OK?";
        //    }
        //    catch { }
        //    _serialReadedString = "";
        //    serialPort1.Write("G91 G38.2 " + Axis + Direction + "20 F50\n");
        //    while (toolStripStatusLabelOK.Text != "ok") Application.DoEvents();
        //    UpdateStatus();            
        //    try
        //    {
        //        toolStripStatusLabelOK.Text = "OK?";
        //    }
        //    catch { }
        //    _serialReadedString = "";
        //    serialPort1.Write("G91 G38.4" + Axis + (Direction == "+" ? "-" : "+") + "20 F2\n");
        //    while (toolStripStatusLabelOK.Text != "ok") Application.DoEvents();
        //    UpdateStatus();
        //    floatPoint P = new floatPoint();
        //    P.X = _X;
        //    P.Y = _Y;
        //    serialPort1.Write("G90 G0 X" + X0.ToString() + "Y" + Y0.ToString() + "\n");
        //    while (toolStripStatusLabelOK.Text != "ok") Application.DoEvents();
        //    UpdateStatus();
        //    return P;
        //}
        private void button2_Click(object sender, EventArgs e)
        {

            if (!toolStripStatusLabel_RunIdle.Text.Contains("Alarm"))
            {
                UpdateStatus();
                float X0 = _X, Y0 = _Y;
                floatPoint Back = new floatPoint();
                Back = TouchFind(X0, Y0, "Y", "+", 0.3f);
                floatPoint Front = new floatPoint();
                Front = TouchFind(X0, Y0, "Y", "-", 0.3f);
                floatPoint Right = new floatPoint();
                Right = TouchFind(X0, Y0, "X", "-", 0.3f);
                floatPoint Left = new floatPoint();
                Left = TouchFind(X0, Y0, "X", "+", 0.3f);
                //Circle[] C = new Circle[4];
                //C[0] = findCircle(Left.X, Left.Y, Right.X, Right.Y, Front.X, Front.Y);
                //C[1] = findCircle(Left.X, Left.Y, Right.X, Right.Y, Back.X, Back.Y);
                //C[2] = findCircle(Back.X, Back.Y, Right.X, Right.Y, Front.X, Front.Y);
                //C[3] = findCircle(Back.X, Back.Y, Left.X, Left.Y, Front.X, Front.Y);
                float XC = (Left.X + Right.X) / 2;
                float YC = (Back.Y + Front.Y) / 2;
                //float XAverage = 0, YAverage = 0;
                //for (int i = 0; i < 4; i++) { XAverage += C[i].X / 4;YAverage = C[i].Y / 4; }
                //richTextBox1.Text += XAverage.ToString() + " , " + YAverage.ToString() + "\n"; 
                richTextBox1.Text += XC.ToString() + " , " + YC.ToString() + "\n";
                try { richTextBox1.SaveFile(System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath) + @"\richtext.txt", RichTextBoxStreamType.PlainText); }
                catch { }
                //serialPort1.Write("G90 G0 X" + XAverage.ToString() + "Y" + YAverage.ToString() + "\n");
                if (checkBoxRepeatFindCenter.Checked) serialPort1.Write("G90 G0 X" + X0.ToString() + "Y" + Y0.ToString() + "\n");
                else serialPort1.Write("G90 G0 X" + XC.ToString() + "Y" + YC.ToString() + "\n");
                UpdateStatus();
                try { toolStripStatusLabel_RunIdle.Text = "Run"; }
                catch { }
                if (checkBoxRepeatFindCenter.Checked) timer1.Enabled = true;
                ////////////////// TINH TOOL offset
                else
                {
                    // G90 X-4.328Y - 10.336Z - 21.76 Kim chuan
                    // G91 X35.298 Y - 0.802 Z - 12 Del ta kim chuan
                    _ToolOffsetX = XC + 4.328f + 35.298f - 1.8f; // -1.8 do zoom khac
                    _ToolOffsetY = YC + 10.336f - 0.802f;
                    if (checkBoxRepeatFindCenter.Checked) timer1.Enabled = true;
                }
            }
        }
        float _ToolOffsetX = -4.328f + 35.298f, _ToolOffsetY = -10.336f - 0.802f;

        private Circle findCircle(float x1, float y1, float x2, float y2, float x3, float y3)
        {

            float x12 = x1 - x2;
            float x13 = x1 - x3;

            float y12 = y1 - y2;
            float y13 = y1 - y3;

            float y31 = y3 - y1;
            float y21 = y2 - y1;

            float x31 = x3 - x1;
            float x21 = x2 - x1;

            // x1^2 - x3^2
            float sx13 = (float)(Math.Pow(x1, 2) -
                            Math.Pow(x3, 2));

            // y1^2 - y3^2
            float sy13 = (float)(Math.Pow(y1, 2) -
                            Math.Pow(y3, 2));

            float sx21 = (float)(Math.Pow(x2, 2) -
                            Math.Pow(x1, 2));

            float sy21 = (float)(Math.Pow(y2, 2) -
                            Math.Pow(y1, 2));

            float f = ((sx13) * (x12)
                    + (sy13) * (x12)
                    + (sx21) * (x13)
                    + (sy21) * (x13))
                    / (2 * ((y31) * (x12) - (y21) * (x13)));
            float g = ((sx13) * (y12)
                    + (sy13) * (y12)
                    + (sx21) * (y13)
                    + (sy21) * (y13))
                    / (2 * ((x31) * (y12) - (x21) * (y13)));

            float c = -(float)Math.Pow(x1, 2) - (float)Math.Pow(y1, 2) -
                                        2 * g * x1 - 2 * f * y1;

            // eqn of circle be x^2 + y^2 + 2*g*x + 2*f*y + c = 0
            // where centre is (h = -g, k = -f) and radius r
            // as r^2 = h^2 + k^2 - c
            float h = -g;
            float k = -f;
            float sqr_of_r = h * h + k * k - c;

            // r is the radius
            float r = (float)Math.Sqrt(sqr_of_r);
            var result = new Circle
            {
                X = h,
                Y = k,
                R = r
            };
            return result;
        }

        bool _PRB = false;
        bool _ok = false;
        private void serialPort1_DataReceived_1(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;
            _serialReadedString = _serialReadedString + serialPort1.ReadExisting();
            while (_serialReadedString[_serialReadedString.Length - 1] != '\n') return;//_serialReadedString += serialPort1.ReadExisting(); ;
            String[] P = _serialReadedString.Split('\n');
            foreach (string S in P)
            {
                if (_serialReadedString.Contains("ok"))
                {
                    try { toolStripStatusLabelOK.Text = "ok"; } catch { }
                    _ok = true;
                    //richTextBox1.Text += "ok\r\n";
                    //richTextBox1.ScrollToCaret();
                }
                String[] p = S.Split('|');
                foreach (string s in p)
                {
                    //richTextBox1.Text += s+"\n";
                    if (s.Contains("<"))
                    {
                        int i = s.LastIndexOf('<');
                        //try { toolStripStatusLabel_RunIdle.Text = s.Remove(0, i + 1); }
                        //catch { }
                    }
                    if (s.Contains("WPos"))
                    {
                        int i = s.IndexOf(':');
                        string s1 = s.Remove(0, i + 1);
                        String[] p1 = s1.Split(',');
                        if (p1.Length >= 3)
                        {
                            _X = Convert.ToSingle(p1[0]);
                            _Y = Convert.ToSingle(p1[1]);
                            _Z = Convert.ToSingle(p1[2]);
                            toolStripStatusLabel_WorkCood.Text = "X = " + _X.ToString() + "   Y = " + _Y.ToString() + "   Z = " + _Z.ToString();
                            // _ok = true;
                        }
                    }
                    CheckForIllegalCrossThreadCalls = false;

                    if (_serialReadedString.Contains("Idle")) toolStripStatusLabel_RunIdle.Text = "Idle";
                    else if (_serialReadedString.Contains("Run")) toolStripStatusLabel_RunIdle.Text = "Run";
                    else if (_serialReadedString.Contains("Alarm")) toolStripStatusLabel_RunIdle.Text = "Alarm";
                }
            }
            _serialReadedString = "";
        }

        private void MainCameraPictureBox_Click_1(object sender, EventArgs e)
        {
            var mouseEventArgs = e as MouseEventArgs;

            if (mouseEventArgs.Button == System.Windows.Forms.MouseButtons.Left)
            {
                if (!chkboxAnnotaion.Checked)
                {
                    if (!checkBoxMoveCross.Checked)
                    {

                        float scale = _scale * (radio100.Checked ? 0.5f : (radio200.Checked ? 1 : (radio400.Checked ? 2 : (radioFull.Checked ? 9 : 1))));
                        // scale *= 11f / 11.4f;
                        float delta_x = -(mouseEventArgs.X - MainCameraPictureBox.Width / 2) * scale;
                        float delta_y = -(mouseEventArgs.Y - MainCameraPictureBox.Height / 2) * scale;
                        string str_x = "G91 G1 X " + delta_x.ToString() + "F1000";
                        string str_y = "G91 G1 Y " + (-delta_y).ToString() + "F1000";
                        CNCcodefarse(str_x);
                        CNCcodefarse(str_y);
                    }
                    else
                    {
                        _cameraTiltCorrectionX += MainCameraPictureBox.Width / 2 - mouseEventArgs.X;
                        _cameraTiltCorrectionY += MainCameraPictureBox.Height / 2 - mouseEventArgs.Y;
                        labelCameraTiltCorrectionX.Text = _cameraTiltCorrectionX.ToString();
                        labelCameraTiltCorrectionY.Text = _cameraTiltCorrectionY.ToString();
                    }
                }
                else
                {
                    string output = "0 "+ (mouseEventArgs.X/500f).ToString() +" "+ (mouseEventArgs.Y / 500f).ToString() + " 0.06 0.06";
                    if (!string.IsNullOrWhiteSpace(richTextBox1.Text))
                    {
                        richTextBox1.AppendText("\r\n" + output);
                    }
                    else
                    {
                        richTextBox1.AppendText(output);
                    }
                    richTextBox1.ScrollToCaret();
                }
            }
            else if (mouseEventArgs.Button == System.Windows.Forms.MouseButtons.Middle)
            {
                _HienCross = !_HienCross;
            }
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }


        private void label21_Click(object sender, EventArgs e)
        {

        }
        int Score = 0;
        int X = 0;
        int Y = 0;
        int dx = 0;
        int dy = 0;
        int CX = 0;
        int CY = 0;
        private void chkYoloTest_CheckedChanged(object sender, EventArgs e)
        {
            if (chkYoloTest.Checked)
            {
                m_btnStop.PerformClick();
                MainCameraPictureBox.Image.Save("YoloCapture.jpg");
                //pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                //pictureBox1.Image.Save(openFileDialog1.FileName);
                Process p = new Process();
                string str = "";
                Regex pattern = new Regex(@"(?<Score>\d+);X=(?<X>\d+);Y=(?<Y>\d+);Sx=(?<dx>\d+);Sy=(?<dy>\d+)");
                string[] str1;
                int tempx = 200, tempy = 200;

                float delta_x ; 
                float delta_y ;
                string str_x = "";
                string str_y = "";

                float scale = _scale * (radio100.Checked ? 0.5f : (radio200.Checked ? 1 : (radio400.Checked ? 2 : (radioFull.Checked ? 9 : 1))));
               // while (Math.Abs(tempx - 100) > 1 || Math.Abs(tempy - 100) > 1)
                {
                    p.StartInfo.FileName = "Assests/Yolov5Net.App.exe";
                    p.StartInfo.WorkingDirectory = "Assests/";
                    //var s = openFileDialog1.FileName;
                    p.StartInfo.Arguments = System.IO.Directory.GetCurrentDirectory() + @"\YoloCapture.jpg";
                    //p.StartInfo.Arguments = s;
                    p.StartInfo.UseShellExecute = false;
                    p.StartInfo.RedirectStandardOutput = true;
                    p.StartInfo.RedirectStandardError = true;
                    p.StartInfo.RedirectStandardInput = true;
                    p.StartInfo.CreateNoWindow = true;
                    p.Start();
                    str = p.StandardOutput.ReadToEnd();
                    p.WaitForExit();

                    
                    str1 = Regex.Split(str, "\r\n+");
                    richTextBox1.Clear();
                    tempx = 200;
                    tempy = 200;
                    foreach (string s in str1)
                    {
                        Match match = pattern.Match(s);
                        if (match.Length != 0)
                        {
                            Score = int.Parse(match.Groups["Score"].Value);
                            X = int.Parse(match.Groups["X"].Value);
                            Y = int.Parse(match.Groups["Y"].Value);
                            dx = int.Parse(match.Groups["dx"].Value);
                            dy = int.Parse(match.Groups["dy"].Value);
                            CY = Y + dy / 2;
                            CX = X + dx / 2;
                            if (Math.Sqrt((CX - 100) * (CX - 100) + (CY - 100) * (CY - 100)) < Math.Sqrt((tempx - 100) * (tempx - 100) + (tempy - 100) * (tempy - 100))) { tempx = CX; tempy = CY; }

                        }
                    }

                   
                    // scale *= 11f / 11.4f;
                    delta_x = -(tempx * MainCameraPictureBox.Width / 200 - MainCameraPictureBox.Width / 2) * scale; // chia 200 la kich thuoc anh 200x200
                    delta_y = -(tempy * MainCameraPictureBox.Width / 200 - MainCameraPictureBox.Width / 2) * scale;
                    str_x = "G91 G1 X " + delta_x.ToString() + "F1000";
                    str_y = "G91 G1 Y " + (-delta_y).ToString() + "F1000";
                    CNCcodefarse(str_x);
                    CNCcodefarse(str_y);                    

                }
                richTextBox1.Text += tempx.ToString() + ";" + tempy.ToString() + ";";
                if (Math.Abs(tempx - 100) > 1 || Math.Abs(tempy - 100) > 1) 
                {
                    if (YoloRepeat.Checked) timerYolo.Start(); 
                    else timerYolo.Stop();
                }
                else
                {
                    richTextBox1.Text += "OK";
                    timerYolo.Stop();
                    timer2.Start();
                }
            }

            else
            {
                m_btnPlay.PerformClick();
                toggle = false; btn_SwitchImage.PerformClick();
            }
            
        }
        bool toggle = true;
        private void SwitchImage_Click(object sender, EventArgs e)
        {
            Image<Bgr, byte> imagefile = new Image<Bgr, byte>(@".\Assests\Assets\1_result.jpg");
            Image<Bgr, byte> imagefile1 = new Image<Bgr, byte>(@".\YoloCapture.jpg");
            if (toggle)
                MainCameraPictureBox.Image = imagefile;
            else
                MainCameraPictureBox.Image = imagefile1;
            toggle = !toggle;
            //SwitchImage.Text = "da bam";
        }

        private void radio200_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void timerYolo_Tick(object sender, EventArgs e)
        {
            //timerYolo.Stop();
            chkYoloTest.Checked = !chkYoloTest.Checked;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            btn_SwitchImage.PerformClick();
            timer2.Stop();
        }

        String[] _vitrikim = new string[56];
        private void button9_Click(object sender, EventArgs e)
        {
            Button bt = (Button)sender;

            if (chkboxLuuvitrichong.Checked)
            {
                _vitrikim[int.Parse(bt.Text)] = "X" + _X.ToString() + "Y" + _Y.ToString() + "Z" + _Z.ToString();
                UpdateDataInTable("_vitriChong" + bt.Text, _X.ToString(), _Y.ToString(), _Z.ToString());

            }
            else
            {
                chkYoloTest.Checked = false;
                //string s = GetDataFromGridview("_CamShutterChong")[0];
                SetcameraShutter(int.Parse( GetDataFromGridview("_CamShutterChong")[0]));
                for (int i = 0; i < 3; i++)
                {
                    if (combONNXFile.Items[i].ToString().ToUpper().Contains("CHONG"))
                    {
                        combONNXFile.SelectedIndex = i;
                        break;
                    }
                }
                serialPort1.Write("G90 G1 Z" + _ZSafe.ToString() + "F4000\n");
                serialPort1.Write("G90 G1" + _vitrikim[int.Parse(bt.Text)] + "F4000\n");
                //button5.PerformClick();
                wait(1000);
                waitForIdle();
                chkBoxRealTimeYolo.Checked = true;
                /* Dung kieu cu goi file EXE
                if (!YoloRepeat.Checked) YoloRepeat.Checked = true;
                chkYoloTest.Checked = false;
                chkYoloTest.Checked = true;
                while (!richTextBox1.Text.Contains("OK"))
                {
                    wait(200);
                }
                */
            }
        }

       
        
        private void SetcameraShutter(int shutter)
        {
            //NEPTUNE_FEATURE stInfo = new NEPTUNE_FEATURE();
            var stInfo = new NEPTUNE_FEATURE();
            stInfo.Value = shutter;
            ENeptuneError emErr = NeptuneC.ntcSetFeature(m_pCameraHandle, ENeptuneFeature.NEPTUNE_FEATURE_SHUTTER, stInfo);
            if (emErr != ENeptuneError.NEPTUNE_ERR_Success)
            {
                InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcSetFeature Failed.", emErr);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            //button5.PerformClick();
            //wait(1000);
            //if (!YoloRepeat.Checked) YoloRepeat.Checked = true;
            //chkYoloTest.Checked = false;
            //chkYoloTest.Checked = true;
            //while (!richTextBox1.Text.Contains("OK"))
            //{
            //    wait(200);
            //}
            SaveDataToTXT(); 
            //UpdateDataInTable
            bntSaveData.Text = "Saved";
            wait(2000);
            bntSaveData.Text = "Save";
            //MessageBox.Show("Data Exported");


        }
       

        public void wait(int milliseconds)
        {
            var timerx = new System.Windows.Forms.Timer();
            if (milliseconds == 0 || milliseconds < 0) return;

            // Console.WriteLine("start wait timer");
            timerx.Interval = milliseconds;
            timerx.Enabled = true;
            timerx.Start();

            timerx.Tick += (s, e) =>
            {
                timerx.Enabled = false;
                timerx.Stop();
                // Console.WriteLine("stop wait timer");
            };

            while (timerx.Enabled)
            {
                Application.DoEvents();
            }
        }

        private void combONNXFile_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            File.Delete(@".\Assests\Assets\Weights\best416.onnx");
            File.Copy(@".\Assests\Assets\Weights\" + cb.Items[cb.SelectedIndex].ToString(), @".\Assests\Assets\Weights\best416.onnx");
            _inference = new InferenceSession(@".\Assests\Assets\Weights\best416.onnx");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        //    saveVTBanChongInFile cb = (saveVTBanChongInFile)sender;
        //    if (toolStripStatusLabel_RunIdle.Text == "Idle") VTBanChongSendText.Items.Add("G90 X" + _X.ToString() + "Y" + _Y.ToString() + "Z" + _Z.ToString());
        //    serialPort1.Write(cb.Items[cb.SelectedIndex].ToString() + "F1000\n");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (checkBoxLuuViTri.Checked) 
            {
                if (toolStripStatusLabel_RunIdle.Text == "Idle")
                {
                    textBoxViTriBanChong.Text = "G90 X" + _X.ToString() + "Y" + _Y.ToString() + "Z" + _Z.ToString() + "F2000";
                    UpdateDataInTable("_ViTriBanChong", _X.ToString(), _Y.ToString(), _Z.ToString());
                }
                //foreach (DataGridViewRow row in dataGridView1.Rows)
                //{
                //    if (row.Cells[0].Value != null)
                //        if (row.Cells[0].Value.ToString() == "_ViTriBanChong")
                //        {
                //            row.Cells[1].Value = _X.ToString();
                //            row.Cells[2].Value = _Y.ToString();
                //            row.Cells[3].Value = _Z.ToString();
                //            break;
                //        }
                //}
            }
            else
            {
                CNCcodefarse("G90 G0Z" + _ZSafe.ToString()); wait(200);
                serialPort1.Write(textBoxViTriBanChong.Text + "\n");
                SetcameraShutter(int.Parse(GetDataFromGridview("_CamShutterChong")[0]));
                for (int i = 0; i < 3; i++)
                {
                    if (combONNXFile.Items[i].ToString().ToUpper().Contains("CHONG"))
                    {
                        combONNXFile.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (checkBoxLuuViTri.Checked)
            {
                if (toolStripStatusLabel_RunIdle.Text == "Idle")
                {
                    textBoxViTriTeBao.Text = "G90 X" + _X.ToString() + "Y" + _Y.ToString() + "Z" + _Z.ToString() + "F2000";
                    UpdateDataInTable("_ViTriTeBao", _X.ToString(), _Y.ToString(), _Z.ToString());
                }
                
                //string s = GetDataFromGridview("_CamShutterChong")[0];


                //foreach (DataGridViewRow row in dataGridView1.Rows)
                //{
                //    if (row.Cells[0].Value != null)
                //        if (row.Cells[0].Value.ToString() == "_ViTriTeBao")
                //        {
                //            row.Cells[1].Value = _X.ToString();
                //            row.Cells[2].Value = _Y.ToString();
                //            row.Cells[3].Value = _Z.ToString();
                //            break;
                //        }
                //}
            }
            else
            {
                CNCcodefarse("G90 G0Z" + _ZSafe.ToString()); wait(200);
                serialPort1.Write(textBoxViTriTeBao.Text + "\n");
                SetcameraShutter(int.Parse(GetDataFromGridview("_CamShutterTeBao")[0]));
                for (int i = 0; i < 3; i++)
                {
                    if (combONNXFile.Items[i].ToString().ToUpper().Contains("TEBAO"))
                    {
                        combONNXFile.SelectedIndex = i;
                        break;
                    }
                }
            }

        }       
        float _ZSafe =0;
        float[] TocDoXYZ = new float[3] { 1000, 1000, 1000 };

        private void savePositionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (toolStripStatusLabel_RunIdle.Text == "Idle")
            {
                dataGridView1.SelectedRows[0].Cells[1].Value = _X;
                dataGridView1.SelectedRows[0].Cells[2].Value = _Y;
                dataGridView1.SelectedRows[0].Cells[3].Value = _Z;
            }
        }

        private void dataGridView1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                DataGridView dgv = (DataGridView)sender;

                // Use HitTest to resolve the row under the cursor
                int rowIndex = dgv.HitTest(e.X, e.Y).RowIndex;

                // If there was no DataGridViewRow under the cursor, return
                if (rowIndex == -1) { return; }

                // Clear all other selections before making a new selection
                dgv.ClearSelection();

                // Select the found DataGridViewRow
                dgv.Rows[rowIndex].Selected = true;
                // dgv.Rows. = rowIndex;
                contextMenuStrip1.Show(Cursor.Position.X, Cursor.Position.Y);
            }
        }

        private void addPositionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Insert(dataGridView1.SelectedRows[0].Index);
            dataGridView1.Rows[dataGridView1.SelectedRows[0].Index - 1].Cells[1].Value = _X.ToString();
            dataGridView1.Rows[dataGridView1.SelectedRows[0].Index - 1].Cells[2].Value = _Y.ToString();
            dataGridView1.Rows[dataGridView1.SelectedRows[0].Index - 1].Cells[3].Value = _Z.ToString();
        }

        private void DeletetoolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                dataGridView1.Rows.RemoveAt(row.Index);
            }
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            checkBoxLuuViTri.Checked = false;
            chkboxLuuvitrichong.Checked = false;
            for (int i = 0; i<3; i++)
            {
                if (combONNXFile.Items[i].ToString().ToUpper().Contains("TEBAO")) 
                { 
                    combONNXFile.SelectedIndex = i; 
                    break; 
                }
            }
            //NeptuneC.ntcSetShutterString(m_pCameraHandle, "40");
            SetcameraShutter(1450);
            chkYoloTest.Checked = false;
            chkYoloTest.Checked = true;
        }
        private void waitForIdle()
        {
            while (toolStripStatusLabel_RunIdle.Text != "Idle") wait(200);
        }
        private void btnVeTebao_Click(object sender, EventArgs e)
        {
            checkBoxLuuViTri.Checked = false;
            chkboxLuuvitrichong.Checked = false;
            CNCcodefarse("G90 G0Z" + _ZSafe.ToString()); wait(200); waitForIdle();
            SetcameraShutter(int.Parse(GetDataFromGridview("_CamShutterTeBao")[0]));
            buttonLuuViTriTeBao.PerformClick();
            toolStripStatusLabel_RunIdle.Text = "Run";
            wait(2000);
            waitForIdle();
        }

        private void checkBoxLuuViTri_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void btnSaveAnoteFile_Click(object sender, EventArgs e)
        {
            Image<Bgr, Byte> buffer_img = new Image<Bgr, byte>(416, 416);
            buffer_img = ((Image<Bgr, Byte>)MainCameraPictureBox.Image).Resize(416, 416, Emgu.CV.CvEnum.Inter.Cubic);
            var s = DateTime.Now.Ticks.ToString();
            buffer_img.Save("./Annotation/images/" + s +".jpg");
            richTextBox1.SaveFile("./Annotation/labels/" + s + ".txt", RichTextBoxStreamType.PlainText);
            richTextBox1.Clear();
            MessageBox.Show("File Saved to ./ Annotation / images / " + s +".jpg", "Saved");
        }

        private void button30_Click(object sender, EventArgs e)
        {
            var scorer = new YoloScorer<YoloCocoModel>();

            //string filename = "";
            //string file = "YoloCapture";            
            //if (filename == "") filename = "./" + file + ".jpg";
            //var stream = new FileStream(filename, FileMode.Open);
            //var image = Image.FromStream(stream);

            m_btnStop.PerformClick();
            var image = MainCameraPictureBox.Image.Bitmap;

            List<YoloPrediction> predictions = scorer.Predict(image,_inference);

           var graphics = Graphics.FromImage(image);

            foreach (var prediction in predictions) // iterate each prediction to draw results
            {
                double score = Math.Round(prediction.Score, 2);

                graphics.DrawRectangles(new Pen(prediction.Label.Color, 1),
                    new[] { prediction.Rectangle });

                var (x, y) = (prediction.Rectangle.X - 3, prediction.Rectangle.Y - 23);

                graphics.DrawString($"{prediction.Label.Name} ({score})",
                    new Font("Consolas", 16, GraphicsUnit.Pixel), new SolidBrush(prediction.Label.Color),
                    new PointF(x, y));
                richTextBox1.Text = (Math.Round(prediction.Score * 100).ToString() + ";X=" + Math.Round(prediction.Rectangle.X).ToString() + ";Y=" + Math.Round(prediction.Rectangle.Y).ToString() + ";Sx=" + Math.Round(prediction.Rectangle.Width).ToString() + ";Sy=" + Math.Round(prediction.Rectangle.Height).ToString());
            }

            image.Save(@".\Assests\Assets\" +  "2_result.jpg");
            //MainCameraPictureBox.Image.set = image;
        }

        private void chBoxRealTimeYolo_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBoxRealTimeYolo.Checked)
            {
                m_btnStop.PerformClick();

                if (m_pCameraHandle != IntPtr.Zero)
                {
                        ENeptuneFrameRate em1394FPS = ENeptuneFrameRate.FPS_UNKNOWN;                      
                        ENeptuneError emErr = NeptuneC.ntcSetFrameRate(m_pCameraHandle, em1394FPS, 5);
                        if (emErr != ENeptuneError.NEPTUNE_ERR_Success)
                        {
                            InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcGetCameraType Failed.", emErr);
                        }
                    
                }
                m_btnPlay.PerformClick();
            }
            else
            {
                m_btnStop.PerformClick();

                if (m_pCameraHandle != IntPtr.Zero)
                {
                    ENeptuneFrameRate em1394FPS = ENeptuneFrameRate.FPS_UNKNOWN;
                    ENeptuneError emErr = NeptuneC.ntcSetFrameRate(m_pCameraHandle, em1394FPS, 40.0);
                    if (emErr != ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcGetCameraType Failed.", emErr);
                    }

                }
                m_btnPlay.PerformClick();
            }
        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void goToToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //UpdateVar();
            CNCcodefarse("G90");

            float x, y, z;
            if (dataGridView1.SelectedRows[0].Cells[1].Value.ToString() != "_")
            {
                x = float.Parse(dataGridView1.SelectedRows[0].Cells[1].Value.ToString());
            }
            else x = 0;
            if (dataGridView1.SelectedRows[0].Cells[2].Value.ToString() != "_")
            {
                y = float.Parse(dataGridView1.SelectedRows[0].Cells[2].Value.ToString());
            }
            else y = 0;

            if (dataGridView1.SelectedRows[0].Cells[3].Value.ToString() != "_")
            {
                z = _ZSafe;
            }
            else z = 0;

            CNCcodefarse("G1 Z" + z.ToString() + " F" + TocDoXYZ[2].ToString() + "\n");
            wait(200);
            if (x!=0) CNCcodefarse("G1 X" + x.ToString() + " F" + TocDoXYZ[0].ToString() + "\n ");
            wait(200);
            if (y!=0) CNCcodefarse("G1 Y" + y.ToString() + " F" + TocDoXYZ[1].ToString() + "\n ");
            wait(200);
            if (dataGridView1.SelectedRows[0].Cells[3].Value.ToString() != "_")
            {
                z = float.Parse(dataGridView1.SelectedRows[0].Cells[3].Value.ToString());
            }
            else z = 0;
            if(z!=0) CNCcodefarse("G1 Z" + z.ToString() + " F" + TocDoXYZ[2].ToString() + "\n");
        }
    

             

        private void button4_Click(object sender, EventArgs e)
        {
            reloadAllVar();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            button2.PerformClick();

        }

        private void comboBoxSendText_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            serialPort1.Write(cb.Items[cb.SelectedIndex].ToString() + "F1000\n");
        }

        private void serialPort1_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {

        }

        private void buttonUnlock_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Write("$X");
            }
            catch
            { }
        }
        private void DeviceCheckCallbackFunc(ENeptuneDeviceChangeState emState, IntPtr pContext)
        {
            // 크로스 스레드 작업 오류에 대한 임시방편
            CheckForIllegalCrossThreadCalls = false;

            InitCameraList();
            String strMsg = (emState == ENeptuneDeviceChangeState.NEPTUNE_DEVICE_ADDED ? "Device has been added." : "Device has been removed.");
            InsertLog(EM_LOG_LEVEL.TYPE_EVENT, strMsg);
        }

        private void DeviceUnplugCallbackFunc(IntPtr pContext)
        {
            // 크로스 스레드 작업 오류에 대한 임시방편
            CheckForIllegalCrossThreadCalls = false;

            InitCameraList();
            InsertLog(EM_LOG_LEVEL.TYPE_EVENT, "Selected camera was unplugged.");
        }
        private void CloseCameraHandle()
        {
            if (m_pCameraHandle != IntPtr.Zero)
            {
                m_btnStop.PerformClick();
                NeptuneC.ntcClose(m_pCameraHandle);
                m_pCameraHandle = IntPtr.Zero;
            }
        }

        public void UpdatePopupForms(bool bDelete)
        {
            if (bDelete)
            {
                if (m_formPopupFeature != null)
                {
                    m_formPopupFeature.Close();
                }
                if (m_formPopupCapture != null)
                {
                    m_formPopupCapture.Close();
                }
                if (m_formPopupGrab != null)
                {
                    m_formPopupGrab.Close();
                }
                if (m_formPopupResolution != null)
                {
                    m_formPopupResolution.Close();
                }
                if (m_formPopupTrigger != null)
                {
                    m_formPopupTrigger.Close();
                }
                if (m_formPopupStrobe != null)
                {
                    m_formPopupStrobe.Close();
                }
                if (m_formPopupAutoFocus != null)
                {
                    m_formPopupAutoFocus.Close();
                }
                if (m_formPopupFrameSave != null)
                {
                    m_formPopupFrameSave.Close();
                }
                if (m_formPopupSIOControl != null)
                {
                    m_formPopupSIOControl.Close();
                }
                if (m_formPopupLUT != null)
                {
                    m_formPopupLUT.Close();
                }
                if (m_formPopupUserSet != null)
                {
                    m_formPopupUserSet.Close();
                }
                if (m_formPopupThermal != null)
                {
                    m_formPopupThermal.Close();
                }
                if (m_formPopupAltLed != null)
                {
                    m_formPopupAltLed.Close();
                }
                if (m_formPopupStackedROI != null)
                {
                    m_formPopupStackedROI.Close();
                }
            }
            else
            {
                if (m_formPopupFeature != null)
                {
                    m_formPopupFeature.UpdateForm();
                }
                if (m_formPopupCapture != null)
                {
                    m_formPopupCapture.UpdateForm();
                }
                if (m_formPopupGrab != null)
                {
                    m_formPopupGrab.UpdateForm();
                }
                if (m_formPopupResolution != null)
                {
                    m_formPopupResolution.UpdateForm();
                }
                if (m_formPopupTrigger != null)
                {
                    m_formPopupTrigger.UpdateForm();
                }
                if (m_formPopupStrobe != null)
                {
                    m_formPopupStrobe.UpdateForm();
                }
                if (m_formPopupAutoFocus != null)
                {
                    m_formPopupAutoFocus.UpdateForm();
                }
                if (m_formPopupFrameSave != null)
                {
                    m_formPopupFrameSave.UpdateForm();
                }
                if (m_formPopupSIOControl != null)
                {
                    m_formPopupSIOControl.UpdateForm();
                }
                if (m_formPopupLUT != null)
                {
                    m_formPopupLUT.UpdateForm();
                }
                if (m_formPopupUserSet != null)
                {
                    m_formPopupUserSet.UpdateForm();
                }
                if (m_formPopupThermal != null)
                {
                    m_formPopupThermal.UpdateForm();
                }
                if (m_formPopupAltLed != null)
                {
                    m_formPopupAltLed.UpdateForm();
                }
                if (m_formPopupStackedROI != null)
                {
                    m_formPopupStackedROI.UpdateForm();
                }
            }
        }

        private bool IsThermalType()
        {
            bool bRet = false;

            NEPTUNE_XML_NODE_INFO stNodeInfo = new NEPTUNE_XML_NODE_INFO();
            if (NeptuneC.ntcGetNodeInfo(m_pCameraHandle, "Temperatures", ref stNodeInfo) == ENeptuneError.NEPTUNE_ERR_Success)
            {
                bRet = true;
            }

            return bRet;
        }

        private bool IsSupportStackedROI()
        {
            bool bRet = false;

            NEPTUNE_XML_NODE_INFO stNodeInfo = new NEPTUNE_XML_NODE_INFO();
            if (NeptuneC.ntcGetNodeInfo(m_pCameraHandle, "StackedROIEnable", ref stNodeInfo) == ENeptuneError.NEPTUNE_ERR_Success)
            {
                bRet = true;
            }

            return bRet;
        }

        private void UpdateControlActivate()
        {
            bool bSelCam = false;
            bool b1394Type = false;
            bool bUsb3Type = false;
            bool bPlay = false;
            bool bContinuous = false;
            bool bMultishot = false;
            bool bIsThermal = false;
            bool bSupportedSRoi = false;
            if (m_pCameraHandle != IntPtr.Zero)
            {
                bSelCam = true;
                ENeptuneDevType emDevType = ENeptuneDevType.NEPTUNE_DEV_TYPE_UNKNOWN;
                if (NeptuneC.ntcGetCameraType(m_pCameraHandle, ref emDevType) == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    b1394Type = (emDevType == ENeptuneDevType.NEPTUNE_DEV_TYPE_1394) ? true : false;
                    bUsb3Type = (emDevType == ENeptuneDevType.NEPTUNE_DEV_TYPE_USB3) ? true : false;
                }
                ENeptuneBoolean emStatus = ENeptuneBoolean.NEPTUNE_BOOL_FALSE;
                if (NeptuneC.ntcGetAcquisition(m_pCameraHandle, ref emStatus) == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    bPlay = (emStatus == ENeptuneBoolean.NEPTUNE_BOOL_TRUE) ? true : false;
                }
                ENeptuneAcquisitionMode emAcqMode = ENeptuneAcquisitionMode.NEPTUNE_ACQ_CONTINUOUS;
                UInt32 uiFrames = 0;
                if (NeptuneC.ntcGetAcquisitionMode(m_pCameraHandle, ref emAcqMode, ref uiFrames) == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    bContinuous = (emAcqMode == ENeptuneAcquisitionMode.NEPTUNE_ACQ_CONTINUOUS ? true : false);
                    bMultishot = (emAcqMode == ENeptuneAcquisitionMode.NEPTUNE_ACQ_MULTIFRAME ? true : false);
                }
                bIsThermal = IsThermalType();

                bSupportedSRoi = IsSupportStackedROI();
            }

            m_cbPixelFormat.Enabled = bSelCam;
            m_cbBayerConvert.Enabled = bSelCam;
            m_cbBayerLayout.Enabled = bSelCam;
            m_ckFit.Enabled = true;
            m_ckFlip.Enabled = bSelCam;
            m_ckMirror.Enabled = bSelCam;
            m_cb1394FPS.Enabled = (bSelCam && !bPlay && b1394Type && m_bFrameRateSupport);
            m_edFPS.Enabled = (bSelCam && !bPlay && !b1394Type);
            m_btnFpsApply.Enabled = (m_cb1394FPS.Enabled || m_edFPS.Enabled);
            m_btnPlay.Enabled = (bSelCam && !bPlay);
            m_btnStop.Enabled = (bSelCam && bPlay);
            m_cbAcquisitionMode.Enabled = bSelCam;
            m_edMultiShotCnt.Enabled = (bSelCam && bMultishot);
            m_btnShot.Enabled = (bSelCam && bPlay && !bContinuous);
            m_btnControl.Enabled = bSelCam;
            m_btnFeature.Enabled = bSelCam;
            m_btnCapture.Enabled = bSelCam;
            m_btnGrab.Enabled = bSelCam;
            m_btnResolution.Enabled = bSelCam;
            m_btnTrigger.Enabled = bSelCam;
            m_btnStrobe.Enabled = bSelCam;
            m_btnAutoFocus.Enabled = bSelCam;
            m_btnUserSet.Enabled = bSelCam;
            m_btnSIOControl.Enabled = bSelCam;
            m_btnLUT.Enabled = bSelCam;
            m_btnFrameSave.Enabled = (bSelCam && b1394Type);
            m_btnThermalControl.Enabled = (bSelCam && bIsThermal);
            m_btnATLLedControl.Enabled = (bSelCam && bUsb3Type);
            m_btnStackedROI.Enabled = (bSelCam && bSupportedSRoi);
        }

        private void InitFixedItemList()
        {
            m_listLog.Columns.Clear();
            m_listLog.Columns.Add("Time", 150);
            m_listLog.Columns.Add("Type", 80);
            m_listLog.Columns.Add("Message", 260);
            m_listLog.Columns.Add("Return", 190);
            m_listLog.FullRowSelect = true;

            m_cbBayerConvert.Items.Clear();
            m_cbBayerConvert.Items.Add(new ItemData("None", (Int32)ENeptuneBayerMethod.NEPTUNE_BAYER_METHOD_NONE));
            m_cbBayerConvert.Items.Add(new ItemData("Bilinear", (Int32)ENeptuneBayerMethod.NEPTUNE_BAYER_METHOD_BILINEAR));
            m_cbBayerConvert.Items.Add(new ItemData("HQ", (Int32)ENeptuneBayerMethod.NEPTUNE_BAYER_METHOD_HQ));
            m_cbBayerConvert.Items.Add(new ItemData("Nearest", (Int32)ENeptuneBayerMethod.NEPTUNE_BAYER_METHOD_NEAREST));

            m_cbBayerLayout.Items.Clear();
            m_cbBayerLayout.Items.Add(new ItemData("GB/RG", (Int32)ENeptuneBayerLayout.NEPTUNE_BAYER_GB_RG));
            m_cbBayerLayout.Items.Add(new ItemData("BG/GR", (Int32)ENeptuneBayerLayout.NEPTUNE_BAYER_BG_GR));
            m_cbBayerLayout.Items.Add(new ItemData("RG/GB", (Int32)ENeptuneBayerLayout.NEPTUNE_BAYER_RG_GB));
            m_cbBayerLayout.Items.Add(new ItemData("RG/BG", (Int32)ENeptuneBayerLayout.NEPTUNE_BAYER_GR_BG));

            m_cbAcquisitionMode.Items.Clear();
            m_cbAcquisitionMode.Items.Add(new ItemData("Continuous", (Int32)ENeptuneAcquisitionMode.NEPTUNE_ACQ_CONTINUOUS));
            m_cbAcquisitionMode.Items.Add(new ItemData("One-Shot", (Int32)ENeptuneAcquisitionMode.NEPTUNE_ACQ_SINGLEFRAME));
            m_cbAcquisitionMode.Items.Add(new ItemData("Multi-Shot", (Int32)ENeptuneAcquisitionMode.NEPTUNE_ACQ_MULTIFRAME));

            m_edMultiShotCnt.Minimum = 1;
            m_edMultiShotCnt.Maximum = 65535;
        }

        private void InitCameraList()
        {
            ItemData CurSelItem = (ItemData)m_cbCameraList.SelectedItem;

            m_cbCameraList.Items.Clear();

            UInt32 uiCount = 0;
            if (NeptuneC.ntcGetCameraCount(ref uiCount) == ENeptuneError.NEPTUNE_ERR_Success)
            {
                if (uiCount > 0)
                {
                    NEPTUNE_CAM_INFO[] pCameraInfo = new NEPTUNE_CAM_INFO[uiCount];
                    ENeptuneError emErr = NeptuneC.ntcGetCameraInfo(pCameraInfo, uiCount);
                    if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        for (UInt32 i = 0; i < uiCount; i++)
                        {
                            Int32 nItem = m_cbCameraList.Items.Add(new ItemData(pCameraInfo[i]));
                            if (CurSelItem != null)
                            {
                                if (((ItemData)m_cbCameraList.Items[nItem]).m_stCameraInfo.strSerial.Equals(CurSelItem.m_stCameraInfo.strSerial) == true)
                                {
                                    m_cbCameraList.SelectedIndex = nItem;
                                }
                            }
                        }
                    }
                    else
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcGetCameraInfo Failed.", emErr);
                    }
                }
            }

            if (CurSelItem != null && m_cbCameraList.SelectedIndex == -1)
            {
                m_TimerReceiveFrame.Stop();
                m_TimerReceiveFPS.Stop();
                CloseCameraHandle();
                UpdateControlActivate();
                UpdatePopupForms(true);
            }
        }

        private void InitPixelFormatList()
        {
            m_cbPixelFormat.Items.Clear();

            if (m_pCameraHandle != IntPtr.Zero)
            {
                UInt32 puiSize = 0;
                NeptuneC.ntcGetPixelFormatList(m_pCameraHandle, null, ref puiSize);
                if (puiSize > 0)
                {
                    ENeptunePixelFormat[] emPixelList = new ENeptunePixelFormat[puiSize];
                    ENeptuneError emErr = NeptuneC.ntcGetPixelFormatList(m_pCameraHandle, emPixelList, ref puiSize);
                    if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        ENeptunePixelFormat emCurPixelFormat = ENeptunePixelFormat.Unknown_PixelFormat;
                        emErr = NeptuneC.ntcGetPixelFormat(m_pCameraHandle, ref emCurPixelFormat);
                        if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                        {
                            char[] pOutString = new char[64];
                            for (Int32 i = 0; i < emPixelList.Length; i++)
                            {
                                Array.Clear(pOutString, 0, pOutString.Length);
                                if (NeptuneC.ntcGetPixelFormatString(m_pCameraHandle, emPixelList[i], pOutString, (UInt32)pOutString.Length) == ENeptuneError.NEPTUNE_ERR_Success)
                                {
                                    String strLabel = new String(pOutString);
                                    Int32 nItem = m_cbPixelFormat.Items.Add(new ItemData(strLabel, (Int32)emPixelList[i]));
                                    if (emCurPixelFormat == emPixelList[i])
                                    {
                                        m_cbPixelFormat.SelectedIndex = nItem;
                                    }
                                }
                            }
                        }
                        else
                        {
                            InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcGetPixelFormatList Failed.", emErr);
                        }
                    }
                    else
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcGetPixelFormatList Failed.", emErr);
                    }
                }
            }
        }

        private void InitBayerMethodList()
        {
            if (m_pCameraHandle != IntPtr.Zero)
            {
                ENeptuneBayerMethod emMethod = ENeptuneBayerMethod.NEPTUNE_BAYER_METHOD_NONE;
                if (NeptuneC.ntcGetBayerConvert(m_pCameraHandle, ref emMethod) == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    for (Int32 i = 0; i < m_cbBayerConvert.Items.Count; i++)
                    {
                        if (emMethod == (ENeptuneBayerMethod)((ItemData)m_cbBayerConvert.Items[i]).m_nValue)
                        {
                            m_cbBayerConvert.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
        }

        private void InitBayerLayoutList()
        {
            if (m_pCameraHandle != IntPtr.Zero)
            {
                ENeptuneBayerLayout emLayout = ENeptuneBayerLayout.NEPTUNE_BAYER_GB_RG;
                if (NeptuneC.ntcGetBayerLayout(m_pCameraHandle, ref emLayout) == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    for (Int32 i = 0; i < m_cbBayerLayout.Items.Count; i++)
                    {
                        if (emLayout == (ENeptuneBayerLayout)((ItemData)m_cbBayerLayout.Items[i]).m_nValue)
                        {
                            m_cbBayerLayout.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
        }

        private void InitEffectState()
        {
            ENeptuneDisplayOption emDisplayOpt = ENeptuneDisplayOption.NEPTUNE_DISPLAY_OPTION_FIT;
            NeptuneC.ntcGetDisplayOption(ref emDisplayOpt);
            m_ckFit.Checked = (emDisplayOpt == ENeptuneDisplayOption.NEPTUNE_DISPLAY_OPTION_FIT);

            if (m_pCameraHandle != IntPtr.Zero)
            {
                Int32 nEffectFlag = 0;
                if (NeptuneC.ntcGetEffect(m_pCameraHandle, ref nEffectFlag) == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    m_ckFlip.Checked = ((nEffectFlag & (Int32)ENeptuneEffect.NEPTUNE_EFFECT_FLIP) == (Int32)ENeptuneEffect.NEPTUNE_EFFECT_FLIP) ? true : false;
                    m_ckMirror.Checked = ((nEffectFlag & (Int32)ENeptuneEffect.NEPTUNE_EFFECT_MIRROR) == (Int32)ENeptuneEffect.NEPTUNE_EFFECT_MIRROR) ? true : false;
                }
            }
        }

        private bool IsFrameRateSupported()
        {
            bool bRet = true;
            ENeptunePixelFormat emPixelFormat = ENeptunePixelFormat.Unknown_PixelFormat;
            if (NeptuneC.ntcGetPixelFormat(m_pCameraHandle, ref emPixelFormat) == ENeptuneError.NEPTUNE_ERR_Success)
            {
                if (emPixelFormat >= ENeptunePixelFormat.Format7_Mode0_Mono8 && emPixelFormat <= ENeptunePixelFormat.Format7_Mode2_Raw12)
                {
                    bRet = false;
                }
            }
            m_bFrameRateSupport = bRet;
            return bRet;
        }

        private void InitFrameRateList()
        {
            m_cb1394FPS.Items.Clear();
            m_edFPS.Text = "";
            if (m_pCameraHandle != IntPtr.Zero)
            {
                if (IsFrameRateSupported())
                {
                    ENeptuneFrameRate em1394FPS = ENeptuneFrameRate.FPS_UNKNOWN;
                    Double dbValue = 0.0;
                    ENeptuneError emErr = NeptuneC.ntcGetFrameRate(m_pCameraHandle, ref em1394FPS, ref dbValue);
                    if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        if (em1394FPS == ENeptuneFrameRate.FPS_VALUE || em1394FPS == ENeptuneFrameRate.FPS_UNKNOWN)
                        {
                            //m_edFPS.Text = dbValue.ToString();
                            m_edFPS.Text = "40";
                        }
                        else
                        {
                            UInt32 uiSize = 0;
                            NeptuneC.ntcGetFrameRateList(m_pCameraHandle, null, ref uiSize);
                            if (uiSize > 0)
                            {
                                ENeptuneFrameRate[] p1394FpsList = new ENeptuneFrameRate[uiSize];
                                emErr = NeptuneC.ntcGetFrameRateList(m_pCameraHandle, p1394FpsList, ref uiSize);
                                if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                                {
                                    char[] pOutString = new char[64];
                                    for (Int32 i = 0; i < p1394FpsList.Length; i++)
                                    {
                                        Array.Clear(pOutString, 0, pOutString.Length);
                                        if (NeptuneC.ntcGetFrameRateString(m_pCameraHandle, p1394FpsList[i], pOutString, (UInt32)pOutString.Length) == ENeptuneError.NEPTUNE_ERR_Success)
                                        {
                                            //String strLabel = new String(pOutString);
                                            String strLabel = "40";
                                            Int32 nItem = m_cb1394FPS.Items.Add(new ItemData(strLabel, (Int32)p1394FpsList[i]));
                                            if (em1394FPS == p1394FpsList[i])
                                            {
                                                m_cb1394FPS.SelectedIndex = nItem;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcGetFrameRateList Failed.", emErr);
                                }
                            }
                        }
                    }
                    else
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcGetFrameRate Failed.", emErr);
                    }
                }
            }
        }

        private void InitAcquisitionMode()
        {
            if (m_pCameraHandle != IntPtr.Zero)
            {
                ENeptuneAcquisitionMode emAcqMode = ENeptuneAcquisitionMode.NEPTUNE_ACQ_CONTINUOUS;
                UInt32 uiFrames = 0;
                ENeptuneError emErr = NeptuneC.ntcGetAcquisitionMode(m_pCameraHandle, ref emAcqMode, ref uiFrames);
                if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    m_edMultiShotCnt.Value = uiFrames;
                    for (Int32 i = 0; i < m_cbAcquisitionMode.Items.Count; i++)
                    {
                        if (emAcqMode == (ENeptuneAcquisitionMode)((ItemData)m_cbAcquisitionMode.Items[i]).m_nValue)
                        {
                            m_cbAcquisitionMode.SelectedIndex = i;
                            break;
                        }
                    }
                }
                else
                {
                    InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcGetAcquisitionMode Failed.", emErr);
                }
            }
        }

        private void m_btnRefresh_Click(object sender, EventArgs e)
        {
            InitCameraList();
        }

        private void m_cbCameraList_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Camera List Refresh Event 발생 시 기존에 있던 카메라 목록을 모두 지운 후 
            // 기존에 선택되어 있던 카메라가 있다면 카메라 목록 삽입 시 강제로 선택해주는데,
            // 이 때 사용자가 GUI 상에서 선택(Focus 존재)하는 경우가 아님에도 해당 이벤트가 발생
            if (((ComboBox)sender).Focused)
            {
                CloseCameraHandle();

                if (m_cbCameraList.SelectedIndex != -1)
                {
                    ENeptuneError emErr = NeptuneC.ntcOpen(((ItemData)m_cbCameraList.SelectedItem).m_stCameraInfo.strCamID, ref m_pCameraHandle, ENeptuneDevAccess.NEPTUNE_DEV_ACCESS_EXCLUSIVE);
                    if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        //NeptuneC.ntcSetDisplay(m_pCameraHandle, m_stcDisplayWnd.Handle);
                        NeptuneC.ntcSetUnplugCallback(m_pCameraHandle, DeviceUnplugCallbackInst, this.Handle);
                        NeptuneC.ntcSetFrameCallback(m_pCameraHandle, FrameCallbackInst, this.Handle);
                    }
                    else
                    {
                        m_cbCameraList.SelectedIndex = -1;
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcOpen Failed.", emErr);
                    }

                    UpdateCameraInfo(); 
                    ENeptuneFrameRate em1394FPS = ENeptuneFrameRate.FPS_UNKNOWN;
                    emErr = NeptuneC.ntcSetFrameRate(m_pCameraHandle, em1394FPS, Convert.ToDouble(m_edFPS.Text));
                    m_btnPlay.PerformClick();
                }
            }
        }

        private void m_cbPixelFormat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((ComboBox)sender).Focused)
            {
                if (m_cbPixelFormat.SelectedIndex != -1 && m_pCameraHandle != IntPtr.Zero)
                {
                    ENeptuneError emErr = NeptuneC.ntcSetPixelFormat(m_pCameraHandle, (ENeptunePixelFormat)((ItemData)m_cbPixelFormat.SelectedItem).m_nValue);
                    if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        ENeptuneDevType emDevType = ENeptuneDevType.NEPTUNE_DEV_TYPE_UNKNOWN;
                        if (NeptuneC.ntcGetCameraType(m_pCameraHandle, ref emDevType) == ENeptuneError.NEPTUNE_ERR_Success)
                        {
                            if (emDevType == ENeptuneDevType.NEPTUNE_DEV_TYPE_1394)
                            {
                                InitFrameRateList();
                                UpdateControlActivate();
                            }
                        }
                    }
                    else
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcSetPixelFormat Failed.", emErr);
                    }
                }
            }
        }

        private void m_cbBayerConvert_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((ComboBox)sender).Focused)
            {
                if (m_cbBayerConvert.SelectedIndex != -1 && m_pCameraHandle != IntPtr.Zero)
                {
                    ENeptuneError emErr = NeptuneC.ntcSetBayerConvert(m_pCameraHandle, (ENeptuneBayerMethod)((ItemData)m_cbBayerConvert.SelectedItem).m_nValue);
                    if (emErr != ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcSetBayerConvert Failed.", emErr);
                    }
                }
            }
        }

        private void m_cbBayerLayout_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((ComboBox)sender).Focused)
            {
                if (m_cbBayerLayout.SelectedIndex != -1 && m_pCameraHandle != IntPtr.Zero)
                {
                    ENeptuneError emErr = NeptuneC.ntcSetBayerLayout(m_pCameraHandle, (ENeptuneBayerLayout)((ItemData)m_cbBayerLayout.SelectedItem).m_nValue);
                    if (emErr != ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcSetBayerLayout Failed.", emErr);
                    }
                }
            }
        }

        private void m_ckFit_CheckedChanged(object sender, EventArgs e)
        {
            ENeptuneError emErr = NeptuneC.ntcSetDisplayOption(m_ckFit.Checked ? ENeptuneDisplayOption.NEPTUNE_DISPLAY_OPTION_FIT : ENeptuneDisplayOption.NEPTUNE_DISPLAY_OPTION_ORIGINAL_CENTER);
            if (emErr != ENeptuneError.NEPTUNE_ERR_Success)
            {
                InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcSetDisplayOption Failed.", emErr);
            }
        }

        private void m_ckFlip_CheckedChanged(object sender, EventArgs e)
        {
            if (m_pCameraHandle != IntPtr.Zero)
            {
                Int32 nEffectFlags = 0;
                if (NeptuneC.ntcGetEffect(m_pCameraHandle, ref nEffectFlags) == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    if (m_ckFlip.Checked)
                    {
                        nEffectFlags |= (Int32)ENeptuneEffect.NEPTUNE_EFFECT_FLIP;
                    }
                    else
                    {
                        nEffectFlags &= ~(Int32)ENeptuneEffect.NEPTUNE_EFFECT_FLIP;
                    }

                    ENeptuneError emErr = NeptuneC.ntcSetEffect(m_pCameraHandle, nEffectFlags);
                    if (emErr != ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcSetEffect Failed.", emErr);
                    }
                }
            }
        }

        private void m_ckMirror_CheckedChanged(object sender, EventArgs e)
        {
            if (m_pCameraHandle != IntPtr.Zero)
            {
                Int32 nEffectFlags = 0;
                if (NeptuneC.ntcGetEffect(m_pCameraHandle, ref nEffectFlags) == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    if (m_ckMirror.Checked)
                    {
                        nEffectFlags |= (Int32)ENeptuneEffect.NEPTUNE_EFFECT_MIRROR;
                    }
                    else
                    {
                        nEffectFlags &= ~(Int32)ENeptuneEffect.NEPTUNE_EFFECT_MIRROR;
                    }

                    ENeptuneError emErr = NeptuneC.ntcSetEffect(m_pCameraHandle, nEffectFlags);
                    if (emErr != ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcSetEffect Failed.", emErr);
                    }
                }
            }
        }

        private void m_TimerReceiveFrame_Tick(object sender, EventArgs e)
        {
            this.m_stcReceiveFrame.Text = m_uiTotalFrameCount.ToString();
            //MainCameraPictureBox.Image = Image.FromFile("C:/dinh.jpg");
        }

        private void m_TimerReceiveFPS_Tick(object sender, EventArgs e)
        {
            if (m_pCameraHandle != IntPtr.Zero)
            {
                float fFps = 0;
                if (NeptuneC.ntcGetReceiveFrameRate(m_pCameraHandle, ref fFps) == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    m_stcReceiveFps.Text = fFps.ToString();
                }
            }
        }

        private void m_btnFpsApply_Click(object sender, EventArgs e)
        {
            if (m_pCameraHandle != IntPtr.Zero)
            {
                ENeptuneDevType emDevType = ENeptuneDevType.NEPTUNE_DEV_TYPE_UNKNOWN;
                if (NeptuneC.ntcGetCameraType(m_pCameraHandle, ref emDevType) == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    ENeptuneFrameRate em1394FPS = ENeptuneFrameRate.FPS_UNKNOWN;
                    Double dbValue = 0.0;
                    if (emDevType == ENeptuneDevType.NEPTUNE_DEV_TYPE_1394)
                    {
                        if (m_cb1394FPS.SelectedIndex != -1)
                        {
                            em1394FPS = (ENeptuneFrameRate)((ItemData)m_cb1394FPS.SelectedItem).m_nValue;
                        }
                    }
                    else
                    {
                        dbValue = Convert.ToDouble(m_edFPS.Text);
                    }

                    ENeptuneError emErr = NeptuneC.ntcSetFrameRate(m_pCameraHandle, em1394FPS, dbValue);
                    if (emErr != ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcGetCameraType Failed.", emErr);
                    }
                }
            }
        }

        private void m_btnPlay_Click(object sender, EventArgs e)
        {
            if (m_pCameraHandle != IntPtr.Zero)
            {
                ENeptuneError emErr = NeptuneC.ntcSetAcquisition(m_pCameraHandle, ENeptuneBoolean.NEPTUNE_BOOL_TRUE);
                if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    m_TimerReceiveFrame.Start();
                    m_TimerReceiveFPS.Start();
                    UpdateControlActivate();
                }
                else
                {
                    InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcSetAcquisition Failed.", emErr);
                }
            }
        }

        private void m_btnStop_Click(object sender, EventArgs e)
        {
            if (m_pCameraHandle != IntPtr.Zero)
            {
                m_uiTotalFrameCount = 0;
                ENeptuneError emErr = NeptuneC.ntcSetAcquisition(m_pCameraHandle, ENeptuneBoolean.NEPTUNE_BOOL_FALSE);
                if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    m_TimerReceiveFrame.Stop();
                    m_TimerReceiveFPS.Stop();
                    UpdateControlActivate();
                }
                else
                {
                    InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcSetAcquisition Failed.", emErr);
                }
            }
        }

        private void m_cbAcquisitionMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((ComboBox)sender).Focused)
            {
                if (m_cbAcquisitionMode.SelectedIndex != -1 && m_pCameraHandle != IntPtr.Zero)
                {
                    ENeptuneError emErr = NeptuneC.ntcSetAcquisitionMode(m_pCameraHandle, (ENeptuneAcquisitionMode)((ItemData)m_cbAcquisitionMode.SelectedItem).m_nValue, (UInt32)m_edMultiShotCnt.Value);
                    if (emErr != ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcSetAcquisitionMode Failed.", emErr);
                    }
                    UpdateControlActivate();
                }
            }
        }

        private void m_btnShot_Click(object sender, EventArgs e)
        {
            if (m_cbAcquisitionMode.SelectedIndex != -1 && m_pCameraHandle != IntPtr.Zero)
            {
                ENeptuneAcquisitionMode emCurSel = (ENeptuneAcquisitionMode)((ItemData)m_cbAcquisitionMode.SelectedItem).m_nValue;
                if (emCurSel == ENeptuneAcquisitionMode.NEPTUNE_ACQ_SINGLEFRAME)
                {
                    ENeptuneError emErr = NeptuneC.ntcOneShot(m_pCameraHandle);
                    if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_INFORMATION, "One-Shot.");
                    }
                    else
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcOneShot Failed.", emErr);
                    }
                }
                else if (emCurSel == ENeptuneAcquisitionMode.NEPTUNE_ACQ_MULTIFRAME)
                {
                    ENeptuneAcquisitionMode emAcqMode = ENeptuneAcquisitionMode.NEPTUNE_ACQ_MULTIFRAME;
                    UInt32 uiFrames = 0;
                    if (NeptuneC.ntcGetAcquisitionMode(m_pCameraHandle, ref emAcqMode, ref uiFrames) == ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        if (emAcqMode != emCurSel || uiFrames != (UInt32)m_edMultiShotCnt.Value)
                        {
                            NeptuneC.ntcSetAcquisitionMode(m_pCameraHandle, emCurSel, (UInt32)m_edMultiShotCnt.Value);
                        }
                    }

                    ENeptuneError emErr = NeptuneC.ntcMultiShot(m_pCameraHandle);
                    if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_INFORMATION, "Multi-Shot.");
                    }
                    else
                    {
                        InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcMultiShot Failed.", emErr);
                    }
                }
            }
        }

        public void InsertLog(EM_LOG_LEVEL emLogLevel, String strMessage, ENeptuneError emReturn = ENeptuneError.NEPTUNE_ERR_Success)
        {
            DateTime dt = DateTime.Now;
            String strItem = "";
            switch (emLogLevel)
            {
                case EM_LOG_LEVEL.TYPE_ERROR: strItem = "Error"; break;
                case EM_LOG_LEVEL.TYPE_EVENT: strItem = "Event"; break;
                case EM_LOG_LEVEL.TYPE_INFORMATION: strItem = "Information"; break;
            }
            ListViewItem lvItem = new ListViewItem(dt.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            lvItem.SubItems.Add(strItem);
            lvItem.SubItems.Add(strMessage);
            lvItem.SubItems.Add(emReturn.ToString());
            m_listLog.Items.Add(lvItem);
            if (m_ckAutoScroll.Checked == true)
            {
                m_listLog.EnsureVisible(m_listLog.Items.Count - 1);
            }
        }

        public void UpdateCameraInfo()
        {
            InitPixelFormatList();
            InitBayerMethodList();
            InitBayerLayoutList();
            InitEffectState();
            InitFrameRateList();
            InitAcquisitionMode();
            UpdateControlActivate();
            UpdatePopupForms((m_cbCameraList.SelectedIndex == -1) ? true : false);
        }

        private void m_ckAutoScroll_CheckedChanged(object sender, EventArgs e)
        {
            if (m_ckAutoScroll.Checked == true)
            {
                Int32 nIndex = m_listLog.Items.Count - 1;
                if (nIndex > 0)
                {
                    m_listLog.EnsureVisible(nIndex);
                }
            }
        }

        private void m_btnClearList_Click(object sender, EventArgs e)
        {
            m_listLog.Items.Clear();
        }

        private void m_btnControl_Click(object sender, EventArgs e)
        {
            if (m_pCameraHandle != IntPtr.Zero)
            {
                ENeptuneError emErr = NeptuneC.ntcShowControlDialog(m_pCameraHandle);
                if (emErr != ENeptuneError.NEPTUNE_ERR_Success)
                {
                    InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcShowControlDialog Failed.", emErr);
                }
            }
        }

        private void m_btnFeature_Click(object sender, EventArgs e)
        {
            if (m_formPopupFeature == null)
            {
                m_formPopupFeature = new PopupFeatureForm(this);
                m_formPopupFeature.Owner = null;
                m_formPopupFeature.Show();
            }
            else
            {
                m_formPopupFeature.Show();
                m_formPopupFeature.Focus();
                m_formPopupFeature.UpdateForm();
            }
        }

        private void m_btnCapture_Click(object sender, EventArgs e)
        {
            if (m_formPopupCapture == null)
            {
                m_formPopupCapture = new PopupCaptureForm(this);
                m_formPopupCapture.Owner = null;
                m_formPopupCapture.Show();
            }
            else
            {
                m_formPopupCapture.Show();
                m_formPopupCapture.Focus();
                m_formPopupCapture.UpdateForm();
            }
        }

        private void m_btnGrab_Click(object sender, EventArgs e)
        {
            if (m_formPopupGrab == null)
            {
                m_formPopupGrab = new PopupGrabForm(this);
                m_formPopupGrab.Owner = null;
                m_formPopupGrab.Show();
            }
            else
            {
                m_formPopupGrab.Show();
                m_formPopupGrab.Focus();
                m_formPopupGrab.UpdateForm();
            }
        }

        private void m_btnResolution_Click(object sender, EventArgs e)
        {
            if (m_formPopupResolution == null)
            {
                m_formPopupResolution = new PopupResolutionForm(this);
                m_formPopupResolution.Owner = null;
                m_formPopupResolution.Show();
            }
            else
            {
                m_formPopupResolution.Show();
                m_formPopupResolution.Focus();
                m_formPopupResolution.UpdateForm();
            }
        }

        private void m_btnTrigger_Click(object sender, EventArgs e)
        {
            if (m_formPopupTrigger == null)
            {
                m_formPopupTrigger = new PopupTriggerForm(this);
                m_formPopupTrigger.Owner = null;
                m_formPopupTrigger.Show();
            }
            else
            {
                m_formPopupTrigger.Show();
                m_formPopupTrigger.Focus();
                m_formPopupTrigger.UpdateForm();
            }
        }

        private void m_btnStrobe_Click(object sender, EventArgs e)
        {
            if (m_formPopupStrobe == null)
            {
                m_formPopupStrobe = new PopupStrobeForm(this);
                m_formPopupStrobe.Owner = null;
                m_formPopupStrobe.Show();
            }
            else
            {
                m_formPopupStrobe.Show();
                m_formPopupStrobe.Focus();
                m_formPopupStrobe.UpdateForm();
            }
        }

        private void m_btnAutoFocus_Click(object sender, EventArgs e)
        {
            if (m_formPopupAutoFocus == null)
            {
                m_formPopupAutoFocus = new PopupAutoFocusForm(this);
                m_formPopupAutoFocus.Owner = null;
                m_formPopupAutoFocus.Show();
            }
            else
            {
                m_formPopupAutoFocus.Show();
                m_formPopupAutoFocus.Focus();
                m_formPopupAutoFocus.UpdateForm();
            }
        }

        private void m_btnFrameSave_Click(object sender, EventArgs e)
        {
            if (m_formPopupFrameSave == null)
            {
                m_formPopupFrameSave = new PopupFrameSaveForm(this);
                m_formPopupFrameSave.Owner = null;
                m_formPopupFrameSave.Show();
            }
            else
            {
                m_formPopupFrameSave.Show();
                m_formPopupFrameSave.Focus();
                m_formPopupFrameSave.UpdateForm();
            }
        }

        private void m_btnSIOControl_Click(object sender, EventArgs e)
        {
            if (m_formPopupSIOControl == null)
            {
                m_formPopupSIOControl = new PopupSIOControlForm(this);
                m_formPopupSIOControl.Owner = null;
                m_formPopupSIOControl.Show();
            }
            else
            {
                m_formPopupSIOControl.Show();
                m_formPopupSIOControl.Focus();
                m_formPopupSIOControl.UpdateForm();
            }
        }

        private void button31_Click(object sender, EventArgs e)
        {
            serialPort1.WriteLine("G90 G1 Z"+textBox1.Text+"F100");
        }

        private void button32_Click(object sender, EventArgs e)
        {
            chkBoxRealTimeYolo.Checked = false;
            // G90 X-4.328Y - 10.336Z - 21.76 Kim chuan
            // G91 X35.298 Y - 0.802 Z - 12 Del ta kim chuan
            CNCcodefarse("G91 G1 Z20 F5000");
            CNCcodefarse("G91 G1 X" + _ToolOffsetX.ToString() + "F5000");
            CNCcodefarse("G91 G1 Y" + _ToolOffsetY.ToString() + "F1000");
            CNCcodefarse("G91 G1 Z-10 F5000");
            
            CNCcodefarse("G90 G1 Z" + textBox2.Text + "F1000");
            serialPort1.WriteLine("G91 G1 A-40 F4000\n");
            wait(1000); 
            CNCcodefarse("G91 G1 Z+5 F1000");

        }

        private void button33_Click(object sender, EventArgs e)
        {
            SetcameraShutter(int.Parse(GetDataFromGridview("_CamShutterChong")[0]));
        }

        private void button34_Click(object sender, EventArgs e)
        {
            SetcameraShutter(int.Parse(GetDataFromGridview("_2CamShutterChong2")[0]));
        }

        private void button35_Click(object sender, EventArgs e)
        {
            SetcameraShutter(int.Parse(GetDataFromGridview("_CamShutterTeBao")[0]));
        }

        private void buttonNha_Click(object sender, EventArgs e)
        {
            serialPort1.WriteLine("G91 G1 A-40 F4500\n");
        }

        private void buttonHut_Click(object sender, EventArgs e)
        {
            serialPort1.WriteLine("G91 G1 A40 F4500\n");
        }
        string _buocdi;
        private void ZpButon_Click(object sender, EventArgs e)
        {
            CNCcodefarse("G91");
            if (sender is Button)
            {
                Button bt = (Button)sender;
                if (radioButton1.Checked) _buocdi = "0.01";
                if (radioButton2.Checked) _buocdi = "0.05";
                if (radioButton3.Checked) _buocdi = "0.1";
                if (radioButton4.Checked) _buocdi = "0.2";
                if (radioButton5.Checked) _buocdi = "0.5";
                if (radioButton6.Checked) _buocdi = "1";
              
                switch (bt.Name)
                {
                    

                    case "ZpButon":
                        serialPort1.Write("G91 G1 Z+" + _buocdi + "F1000\n");
                        break;

                    case "ZnButon":
                        serialPort1.Write("G91 G1 Z-" + _buocdi + "F1000\n");
                        break;
                  
                }
                CNCcodefarse("G90");
                UpdateStatus();
            }
        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            RadioButton bt = (RadioButton)sender;
            _buocdi = bt.Text;
        }

        private void m_btnLUT_Click(object sender, EventArgs e)
        {
            if (m_formPopupLUT == null)
            {
                m_formPopupLUT = new PopupLUTForm(this);
                m_formPopupLUT.Owner = null;
                m_formPopupLUT.Show();
            }
            else
            {
                m_formPopupLUT.Show();
                m_formPopupLUT.Focus();
                m_formPopupLUT.UpdateForm();
            }
        }

        private void m_btnUserSet_Click(object sender, EventArgs e)
        {
            if (m_formPopupUserSet == null)
            {
                m_formPopupUserSet = new PopupUserSetForm(this);
                m_formPopupUserSet.Owner = null;
                m_formPopupUserSet.Show();
            }
            else
            {
                m_formPopupUserSet.Show();
                m_formPopupUserSet.Focus();
                m_formPopupUserSet.UpdateForm();
            }
        }

        private void m_btnThermalControl_Click(object sender, EventArgs e)
        {
            if (m_formPopupThermal == null)
            {
                m_formPopupThermal = new PopupThermalForm(this);
                m_formPopupThermal.Owner = null;
                m_formPopupThermal.Show();
            }
            else
            {
                m_formPopupThermal.Show();
                m_formPopupThermal.Focus();
                m_formPopupThermal.UpdateForm();
            }
        }

        private void m_btnATLLedControl_Click(object sender, EventArgs e)
        {
            if (m_formPopupThermal == null)
            {
                m_formPopupAltLed = new PopupAltLedForm(this);
                m_formPopupAltLed.Owner = null;
                m_formPopupAltLed.Show();
            }
            else
            {
                m_formPopupAltLed.Show();
                m_formPopupAltLed.Focus();
                m_formPopupAltLed.UpdateForm();
            }
        }

        private void m_btnStackedROI_Click(object sender, EventArgs e)
        {
            if (m_formPopupStackedROI == null)
            {
                m_formPopupStackedROI = new PopupStackedROIForm(this);
                m_formPopupStackedROI.Owner = null;
                m_formPopupStackedROI.Show();
            }
            else
            {
                m_formPopupStackedROI.Show();
                m_formPopupStackedROI.Focus();
                m_formPopupStackedROI.UpdateForm();
            }
        }

        private void m_stcDisplayWnd_LoadCompleted(object sender, AsyncCompletedEventArgs e)
        {
            int i = 1;
            i++;
        }

        private void m_stcDisplayWnd_BackgroundImageChanged(object sender, EventArgs e)
        {
            int i = 1;
            i++;
        }

        private void m_stcDisplayWnd_Paint(object sender, PaintEventArgs e)
        {


        }
    }

    public class ItemData
    {
        public String m_strLabel = "";
        public Int32 m_nValue = 0;
        public NEPTUNE_CAM_INFO m_stCameraInfo;

        public ItemData(String strLabel, Int32 nValue)
        {
            m_strLabel = strLabel;
            m_nValue = nValue;
        }

        public ItemData(NEPTUNE_CAM_INFO stCameraInfo)
        {
            m_stCameraInfo = stCameraInfo;
            m_strLabel = m_stCameraInfo.strVendor + ": [" + m_stCameraInfo.strSerial + "] " + m_stCameraInfo.strModel;
        }

        public override String ToString()
        {
            return m_strLabel;
        }
    };

    public enum EM_LOG_LEVEL
    {
        TYPE_ERROR,
        TYPE_EVENT,
        TYPE_INFORMATION
    };

}
