using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using NeptuneC_Interface;

namespace NeptuneCSample_CSharp
{
    public partial class PopupGrabForm : Form
    {
        private NeptuneCSampleForm m_refMainForm = null;

        public PopupGrabForm(NeptuneCSampleForm refMainForm)
        {
            InitializeComponent();

            m_refMainForm = refMainForm;
        }

        private void InitControls()
        {
            m_wndFolderBrowser.SelectedPath = Application.StartupPath;
            m_edSavePath.Text = m_wndFolderBrowser.SelectedPath;
        }

        public void UpdateForm()
        {
        }

        private void PopupGrabForm_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            UpdateForm();
            InitControls();
        }

        private void PopupGrabForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            m_refMainForm.m_formPopupGrab = null;
        }

        private void m_btnBrowser_Click(object sender, EventArgs e)
        {
            if (m_wndFolderBrowser.ShowDialog() == DialogResult.OK)
            {
                m_edSavePath.Text = m_wndFolderBrowser.SelectedPath;
            }
        }

        private void m_btnGrab_Click(object sender, EventArgs e)
        {
            if (m_refMainForm.m_pCameraHandle != IntPtr.Zero)
            {
                UInt32 uiSize = 0;
                ENeptuneError emErr = NeptuneC.ntcGetBufferSize(m_refMainForm.m_pCameraHandle, ref uiSize);
                if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                {
                    Byte[] arrBuffer = new Byte[uiSize];
                    NEPTUNE_IMAGE stImageInfo = new NEPTUNE_IMAGE();
                    stImageInfo.pData = System.Runtime.InteropServices.Marshal.AllocHGlobal(arrBuffer.Length);
                    System.Runtime.InteropServices.Marshal.Copy(arrBuffer, 0, stImageInfo.pData, arrBuffer.Length);
                    emErr = NeptuneC.ntcGrab(m_refMainForm.m_pCameraHandle, ref stImageInfo, ENeptuneGrabFormat.NEPTUNE_GRAB_RAW, 1000);
                    if (emErr == ENeptuneError.NEPTUNE_ERR_Success)
                    {
                        System.Runtime.InteropServices.Marshal.Copy(stImageInfo.pData, arrBuffer, 0, arrBuffer.Length);
                        
                        try
                        {
                            DateTime dt = DateTime.Now;
                            String strPathName = "Grab_" + dt.ToString("HHmmss_fff.raw");
                            strPathName = System.IO.Path.Combine(m_edSavePath.Text, strPathName);
                            using (System.IO.FileStream stream = new System.IO.FileStream(strPathName, System.IO.FileMode.Create, System.IO.FileAccess.Write))
                            {
                                stream.Write(arrBuffer, 0, arrBuffer.Length);
                                stream.Close();
                            }
                            m_refMainForm.InsertLog(EM_LOG_LEVEL.TYPE_INFORMATION, "Grab Image: " + strPathName);
                        }
                        catch (System.Exception ex)
                        {
                            emErr = ENeptuneError.NEPTUNE_ERR_Fail;
                            m_refMainForm.InsertLog(EM_LOG_LEVEL.TYPE_ERROR, ex.Message, emErr);
                        }
                    }
                    else
                    {
                        m_refMainForm.InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcGrab Failed.", emErr);
                    }
                    System.Runtime.InteropServices.Marshal.FreeHGlobal(stImageInfo.pData);
                }
                else
                {
                    m_refMainForm.InsertLog(EM_LOG_LEVEL.TYPE_ERROR, "ntcGetBufferSize Failed.", emErr);
                }
            }
        }
    }
}
