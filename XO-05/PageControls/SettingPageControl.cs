using System;
using System.Windows.Forms;
using PlcConnection.NetH.Core;


namespace XO_05.PageControls
{
    public partial class SettingPageControl : Page
    {
        public SettingPageControl()
        {
            InitializeComponent();
            PlcConnectionManager.PLCConnection_NetH.ConnectionStatusChanged += OnPlcConnectionStatusChanged;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            short networkNo = short.Parse(UI_NetworkNo.Text);
            short stationNo = short.Parse(UI_StationNo.Text);

            var conn = new PlcConnection.NetH.Infrastructure.NetHConnection(networkNo, stationNo);
            PlcConnectionManager.Initialize(conn);

            PlcConnectionManager.Current.Start();

            button1.Enabled = false;
            button1.Text = "Connecting...";
        }


        private void OnPlcConnectionStatusChanged(object sender, ConnectionStatusEventArgs e)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new EventHandler<ConnectionStatusEventArgs>(OnPlcConnectionStatusChanged), sender, e);
                return;
            }

            button1.Enabled = true;
            button1.Text = "Connect";

            Lamp_ConnectionStatus.IsOn = e.IsSuccessful;

        }


    }
}