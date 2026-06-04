using Expo_2026.Models;
using Expo_2026.Services;

namespace Expo_2026
{
    public partial class Form1 : Form
    {
        private string _plcIP = "";
        private int _plcPort = 5000;

        private CameraService _cameraService;
        private VisionService _visionService;
        private MitsubishiPLCService _plcService;
        public Form1()
        {
            InitializeComponent();

            _cameraService = new CameraService();
            _visionService = new VisionService();
            _plcService = new MitsubishiPLCService();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CamSts_lbl.Text = "Camera : Disconnected";
            PLCStatus_Lbl.Text = "PLC : Disconnected";

            CamSts_lbl.ForeColor = Color.Red;
            PLCStatus_Lbl.ForeColor = Color.Red;
        }

        private void CnctCam_Btn_Click(object sender, EventArgs e)
        {
            bool connected = _cameraService.Connect();

            if (connected)
            {
                CamSts_lbl.Text = "Camera : Connected";
                CamSts_lbl.ForeColor = Color.Green;
            }
            else
            {
                CamSts_lbl.Text = "Camera : Connection Failed";
                CamSts_lbl.ForeColor = Color.Red;
            }
        }

        private void Capture_Btn_Click(object sender, EventArgs e)
        {
            try
            {
                Bitmap image = _cameraService.CaptureImage();

                if (image == null)
                {
                    MessageBox.Show("No Image Captured");
                    return;
                }

                Live_PB.Image = image;


                BoxData result =
                    _visionService.ProcessImage(image);

                if (result.Found)
                {
                    X_TB.Text = result.X.ToString("0.00");
                    Y_TB.Text = result.Y.ToString("0.00");
                    Z_TB.Text = result.Z.ToString("0.00");

                    Result_PB.Image =
                        DrawDetection(
                            image,
                            result.BoundingRect);
                }
                else
                {
                    MessageBox.Show("Box Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Read_Btn_Click(object sender, EventArgs e)
        {
            try
            {
                X_TB.Text =
                    _plcService.ReadX().ToString();

                Y_TB.Text =
                    _plcService.ReadY().ToString();

                Z_TB.Text =
                    _plcService.ReadZ().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Write_Btn_Click(object sender, EventArgs e)
        {
            try
            {
                float x = float.Parse(X_TB.Text);
                float y = float.Parse(Y_TB.Text);
                float z = float.Parse(Z_TB.Text);

                bool result =
                    _plcService.WriteXYZ(x, y, z);

                if (result)
                {
                    MessageBox.Show("XYZ Written Successfully");
                }
                else
                {
                    MessageBox.Show("Write Failed");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Load_Btn_Click(object sender, EventArgs e)
        {
            try
            {
                _plcIP = IP_TB.Text.Trim();

                bool connected =
                    _plcService.Connect(_plcIP, _plcPort);

                if (connected)
                {
                    PLCStatus_Lbl.Text = "PLC : Connected";
                    PLCStatus_Lbl.ForeColor = Color.Green;
                }
                else
                {
                    PLCStatus_Lbl.Text = "PLC : Connection Failed";
                    PLCStatus_Lbl.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SavePLC_Btn_Click(object sender, EventArgs e)
        {
            try
            {
                Properties.Settings.Default.PLC_IP =
                    IP_TB.Text.Trim();

                Properties.Settings.Default.Save();

                MessageBox.Show("PLC Settings Saved");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private Bitmap DrawDetection(
    Bitmap source,
    OpenCvSharp.Rect detectedRect)
        {
            Bitmap result =
                new Bitmap(source);

            using (Graphics g =
                   Graphics.FromImage(result))
            {
                //----------------------------------
                // Actual Box (Green)
                //----------------------------------

                Rectangle actualBox =
                    new Rectangle(
                        detectedRect.X,
                        detectedRect.Y,
                        detectedRect.Width,
                        detectedRect.Height);

                g.DrawRectangle(
                    new Pen(Color.Lime, 4),
                    actualBox);

                //----------------------------------
                // Obtained Box (Red)
                //----------------------------------

                Rectangle obtainedBox =
                    new Rectangle(
                        detectedRect.X + 10,
                        detectedRect.Y + 10,
                        detectedRect.Width - 20,
                        detectedRect.Height - 20);

                g.DrawRectangle(
                    new Pen(Color.Red, 3),
                    obtainedBox);

                //----------------------------------

                g.DrawString(
                    "Actual Box",
                    new Font("Segoe UI", 12),
                    Brushes.Lime,
                    actualBox.X,
                    actualBox.Y - 25);

                g.DrawString(
                    "Detected Box",
                    new Font("Segoe UI", 12),
                    Brushes.Red,
                    obtainedBox.X,
                    obtainedBox.Y - 50);
            }

            return result;
        }
    }
}
