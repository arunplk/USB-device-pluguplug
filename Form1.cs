using System;
using System.Management;
using System.Windows.Forms;
using UsbPlugUnplugApp;

namespace UsbDetectApp
{
    public partial class MainForm : Form
    {
        private ManagementEventWatcher insertWatcher;
        private ManagementEventWatcher removeWatcher;
        private string name;

        public MainForm()
        {
            InitializeComponent();
            StartUsbWatchers();
        }

        private void InitializeComponent() => throw new NotImplementedException();

        private void StartUsbWatchers()
        {
            try
            {
                // USB Insert Event
                insertWatcher = new ManagementEventWatcher();
                insertWatcher.EventArrived += UsbInserted;
                insertWatcher.Query = new WqlEventQuery("SELECT * FROM Win32_DeviceChangeEvent WHERE EventType = 2");
                insertWatcher.Start();

                // USB Remove Event
                removeWatcher = new ManagementEventWatcher();
                removeWatcher.EventArrived += UsbRemoved;
                removeWatcher.Query = new WqlEventQuery("SELECT * FROM Win32_DeviceChangeEvent WHERE EventType = 3");
                removeWatcher.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error starting watchers: " + ex.Message);
            }
        }

        private void UsbInserted(object sender, EventArrivedEventArgs e) => this.Invoke((MethodInvoker)delegate
                                                                                     {
                                                                                         string name = GetLatestUsbDeviceName();
                                                                                         MessageBox.Show("USB Plugged: " + name, "USB Event");
                                                                                     });

        private void UsbRemoved(object sender, EventArrivedEventArgs e) => this.Invoke((MethodInvoker)delegate
                                                                                    {
                                                                                        MessageBox.Show("USB Unplugged", "USB Event");
                                                                                    });

        private string GetLatestUsbDeviceName()
        {
            try
            {
                ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE PNPClass = 'USB'");

                foreach (ManagementObject device in searcher.Get())
                {
                    return NewMethod();

                    if (!string.IsNullOrEmpty(name)) 
                    {
                        
                    }
                    return name;
                }
            }
            catch { }

            return "Unknown Device";


            {

            }
        }

        private string NewMethod()
        {
            throw new NotImplementedException();
        }
    }
}
