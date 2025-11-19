using System;
using UsbPlugUnplugApp;

namespace UsbDetectApp
{
    internal class ManagementEventWatcher
    {
        public Action<object, EventArrivedEventArgs> EventArrived { get; internal set; }
        public WqlEventQuery Query { get; internal set; }

        internal void Start()
        {
            throw new NotImplementedException();
        }
    }
}