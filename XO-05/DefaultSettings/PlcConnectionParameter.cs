using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XO_05.DefaultSettings
{
    public class PlcConnectionParameter
    {
        private short _networkNo = 1;

        public short NetworkNo
        {
            get { return _networkNo; }
            set { _networkNo = value; }
        }

        private short _stationNo = 1;

        public short StationNo
        {
            get { return _stationNo; }
            set { _stationNo = value; }
        }

    }
}
