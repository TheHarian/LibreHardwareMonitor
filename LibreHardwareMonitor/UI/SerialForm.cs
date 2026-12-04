using System;
using System.IO.Ports;
using System.Windows.Forms;

namespace LibreHardwareMonitor.UI
{
    public partial class SerialForm : Form
    {
        private readonly MainForm _parent;
        private bool _loaded = false;

        public SerialForm(MainForm parent)
        {
            InitializeComponent();

            _parent = parent;
        }

        public string Port
        {
            get { return (string)cboComPort.SelectedItem; }
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SerialForm_Load(object sender, EventArgs e)
        {

            LoadComPortNames();

            _loaded = true;
        }


        private void LoadComPortNames()
        {
            cboComPort.Items.AddRange(SerialPort.GetPortNames());

            if (cboComPort.Items.Count > 0)
            {
                if (cboComPort.Items.Contains(_parent.Serial.Port))
                {
                    cboComPort.SelectedItem = _parent.Serial.Port;
                }
                else
                {
                    if (!string.IsNullOrEmpty(_parent.Serial.Port))
                    {
                        cboComPort.Items.Add(_parent.Serial.Port);
                    }
                    else
                    {
                        cboComPort.SelectedIndex = 0;
                        _parent.Serial.Port = (string)cboComPort.SelectedItem;
                    }
                }
            }
        }

        private void SaveAndSend()
        {
            if (!_loaded)
            {
                return;
            }

            _parent.Serial.Port = (string)cboComPort.SelectedItem;
        }

        #region Event Handlers

        private void cboComPort_SelectedIndexChanged(object sender, EventArgs e)
        {
            _parent._runSerial.Value = false;
            SaveAndSend();
        }

    }
    #endregion
}
