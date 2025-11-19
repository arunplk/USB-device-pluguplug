using System;
using System.Collections.Generic;

namespace UsbPlugUnplugApp
{
    internal class ManagementObjectSearcher
    {
        private string v;

        public ManagementObjectSearcher(string v)
        {
            this.v = v;
        }

        internal IEnumerable<object> Get()
        {
            throw new NotImplementedException();
        }
    }
}