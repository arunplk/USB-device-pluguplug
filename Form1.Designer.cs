namespace UsbDetectApp
{
    partial class MainForm
    {
        public string Text { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }

        private void InitializeComponent()
        {
            this.Text = "USB Detector";
            this.Width = 300;
            this.Height = 100;
        }
    }
}
