using System;

namespace BaseCommunication.Drivers.VDCP
{
    public class VdcpPortList
    {
        private VDCPPortInfo[] _inputPortInfos;
        private VDCPPortInfo[] _outputPortInfos;
        private VDCPPortInfo _selectedPortInfo;
        private readonly VDCPPortInfo _zeroPortInfo = new VDCPPortInfo();

        public VdcpPortList(byte inputCount, byte outputCount)
        {
            _inputPortInfos = ReallocPorts(inputCount, null);
            _outputPortInfos = ReallocPorts(outputCount, null);
            _selectedPortInfo = _zeroPortInfo;
        }

        private static VDCPPortInfo[] ReallocPorts(byte count, VDCPPortInfo[] portInfos)
        {
            VDCPPortInfo[] result = new VDCPPortInfo[count];
            int origLength = portInfos == null ? 0 : portInfos.Length;
            if (origLength > 0)
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                Array.Copy(portInfos, result, origLength < count ? origLength : count);
            }
            for (int i = origLength; i < count; ++i)
            {
                result[i] = new VDCPPortInfo();
            }
            return result;
        }

        private VDCPPortInfo GetPortByPortNumber(int portNumber)
        {
            if (portNumber > 0 && portNumber <= OutputPortCount)
            {
                return _outputPortInfos[portNumber - 1];
            }

            if (portNumber < 0 && -portNumber <= InputPortCount)
            {
                return _inputPortInfos[-portNumber - 1];
            }

            return null;
        }

        public byte InputPortCount
        {
            get { return (byte) (_inputPortInfos == null ? 0 : _inputPortInfos.Length); }
            set
            {
                if (value != InputPortCount)
                {
                    _inputPortInfos = ReallocPorts(value, _inputPortInfos);
                }
            }
        }

        public byte OutputPortCount
        {
            get { return (byte) (_outputPortInfos == null ? 0 : _outputPortInfos.Length); }
            set
            {
                if (value != OutputPortCount)
                {
                    _outputPortInfos = ReallocPorts(value, _outputPortInfos);
                }
            }
        }

        public VDCPPortInfo SelectedPortInfo
        {
            get { return _selectedPortInfo; }
        }

        public bool OpenPort(int portNumber, VdcpOpenMode openMode)
        {
            VDCPPortInfo portInfo = GetPortByPortNumber(portNumber);
            if (portInfo != null)
            {
                bool result = portInfo.OpenPort(openMode);
                //if (result)
                //	portInfo.SetPortId(portNumber);
                return result;
            }
            else
            {
                return false;
            }
        }

        public void SelectPort(int portNumber)
        {
            VDCPPortInfo portInfo = GetPortByPortNumber(portNumber);
            if (portInfo != null && portInfo.IsOpened())
            {
                _selectedPortInfo = portInfo;
                _selectedPortInfo.SetPortId(portNumber);
            }
            else
            {
                _selectedPortInfo = null;
            }
        }

        public void ClosePort(int portNumber)
        {
            VDCPPortInfo portInfo = GetPortByPortNumber(portNumber);
            if (portInfo != null)
            {
                portInfo.ClosePort();
            }
            _selectedPortInfo = _zeroPortInfo;
        }

        public VDCPPortInfo GetInputPort(byte index)
        {
            return _inputPortInfos[index];
        }

        public VDCPPortInfo GetOutputPort(byte index)
        {
            return _outputPortInfos[index];
        }

        public void DeleteId(string idName)
        {
            foreach (VDCPPortInfo port in _inputPortInfos)
            {
                port.AddDeletedId(idName);
            }
            foreach (VDCPPortInfo port in _outputPortInfos)
            {
                port.AddDeletedId(idName);
            }
            _zeroPortInfo.AddDeletedId(idName);
        }

        public void DeleteIdRange(string[] idNames)
        {
            foreach (VDCPPortInfo port in _inputPortInfos)
            {
                port.AddDeletedIdRange(idNames);
            }
            foreach (VDCPPortInfo port in _outputPortInfos)
            {
                port.AddDeletedIdRange(idNames);
            }
            _zeroPortInfo.AddDeletedIdRange(idNames);
        }

        public void AddId(string idName)
        {
            foreach (VDCPPortInfo port in _inputPortInfos)
            {
                port.AddAddedId(idName);
            }
            foreach (VDCPPortInfo port in _outputPortInfos)
            {
                port.AddAddedId(idName);
            }
            _zeroPortInfo.AddAddedId(idName);
        }

        public void AddIdRange(string[] idNames)
        {
            foreach (VDCPPortInfo port in _inputPortInfos)
            {
                port.AddAddedIdRange(idNames);
            }
            foreach (VDCPPortInfo port in _outputPortInfos)
            {
                port.AddAddedIdRange(idNames);
            }
            _zeroPortInfo.AddAddedIdRange(idNames);
        }

        public void SetPortStateAndFlagStatus(PortStateAndFlagStatus setValue, PortStateAndFlagStatus resetValue)
        {
            foreach (VDCPPortInfo port in _inputPortInfos)
            {
                port.SetPortStateAndFlagsStatus(setValue, resetValue);
            }
            foreach (VDCPPortInfo port in _outputPortInfos)
            {
                port.SetPortStateAndFlagsStatus(setValue, resetValue);
            }
        }

        public void SetPortHwMediaStatus(PortHwMediaStatus setValue, PortHwMediaStatus resetValue)
        {
            foreach (VDCPPortInfo port in _inputPortInfos)
            {
                port.SetPortHwMediaStatus(setValue, resetValue);
            }
            foreach (VDCPPortInfo port in _outputPortInfos)
            {
                port.SetPortHwMediaStatus(setValue, resetValue);
            }
        }

        public void SetPortErrorStatus(PortErrorStatus setValue, PortErrorStatus resetValue)
        {
            foreach (VDCPPortInfo port in _inputPortInfos)
            {
                port.SetPortErrorStatus(setValue, resetValue);
            }
            foreach (VDCPPortInfo port in _outputPortInfos)
            {
                port.SetPortErrorStatus(setValue, resetValue);
            }
        }

        public void SetPortSettings(PortSettings portSettings)
        {
            foreach (VDCPPortInfo port in _inputPortInfos)
            {
                port.PortSettings = portSettings;
            }
            foreach (VDCPPortInfo port in _outputPortInfos)
            {
                port.PortSettings = portSettings;
            }
        }

        public void SetVideoCompresionType(VideoCompresionType compresionType)
        {
            foreach (VDCPPortInfo port in _inputPortInfos)
            {
                port.SetVideoCompresionType(compresionType);
            }
            foreach (VDCPPortInfo port in _outputPortInfos)
            {
                port.SetVideoCompresionType(compresionType);
            }
        }
    }
}