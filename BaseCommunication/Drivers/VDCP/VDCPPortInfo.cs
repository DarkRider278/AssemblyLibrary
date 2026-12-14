using System;
using System.Collections;

namespace BaseCommunication.Drivers.VDCP
{
    public sealed class VDCPPortInfo
    {
        private readonly object _syncRoot = new object();

        #region Constructor

        public VDCPPortInfo()
        {
            SetPortStateAndFlagsStatus(PortStateAndFlagStatus.Idle, 0);
            SetPortErrorStatus(PortErrorStatus.SystemRebooted, 0);
        }

        #endregion

        #region Open, Select, Close Methods

        private bool _isOpened;
        private VdcpOpenMode _openMode = VdcpOpenMode.UnlockedMode;

        internal bool IsOpened()
        {
            return _isOpened;
        }

        internal bool OpenPort(VdcpOpenMode useOpenMode)
        {
            /* resolve disconnecting, until this allways return true.
			if (isOpened && this.openMode == VdcpOpenMode.LockedMode)
				return false;
			*/

            if (_isOpened && _openMode == VdcpOpenMode.UnlockedMode)
            {
                SetPortStateAndFlagsStatus(PortStateAndFlagStatus.PortBusy, 0);
            }

            _isOpened = true;
            _openMode = useOpenMode;
            return true;
        }

        internal void ClosePort()
        {
            _isOpened = false;
            _openMode = VdcpOpenMode.UnlockedMode;
        }

        #endregion

        #region Simple Port State Properties

        private int _position;
        private int _timeCode;
        private int _timeRemaining;
        private bool _portActive = true;
        private string _loadedId = String.Empty;

        public int Position
        {
            get { return _position; }
            set { _position = value; }
        }

        public int TimeCode
        {
            get { return _timeCode; }
            set { _timeCode = value; }
        }

        public int TimeRemaining
        {
            get { return _timeRemaining; }
            set { _timeRemaining = value; }
        }

        public bool PortActive
        {
            get { return _portActive; }
            set { _portActive = value; }
        }

        public string LoadedId
        {
            get { return _loadedId; }
            set { _loadedId = value; }
        }

        #endregion

        #region Status Bytes Access

        private PortStateAndFlagStatus _portStateAndFlagStatus = 0;
        private sbyte _portId;
        private PortHwMediaStatus _portHwMediaStatus = 0;
        private PortErrorStatus _portErrorStatus = 0;
        private PortSettings _portSettings = 0;
        private VideoCompresionType _supportedVideoCompresionType = VideoCompresionType.Default;

        public void SetPortStateAndFlagsStatus(PortStateAndFlagStatus setValue, PortStateAndFlagStatus resetValue)
        {
            _portStateAndFlagStatus |= setValue;
            _portStateAndFlagStatus &= ~resetValue;
        }

        internal void SetPortId(int value)
        {
            _portId = (sbyte) value;
        }

        public void SetPortHwMediaStatus(PortHwMediaStatus setValue, PortHwMediaStatus resetValue)
        {
            _portHwMediaStatus |= setValue;
            _portHwMediaStatus &= ~resetValue;
        }

        public void SetPortErrorStatus(PortErrorStatus setValue, PortErrorStatus resetValue)
        {
            _portErrorStatus |= setValue;
            _portErrorStatus &= ~resetValue;
        }

        public PortSettings PortSettings
        {
            set { _portSettings = value; }
        }

        public void SetVideoCompresionType(VideoCompresionType compresionType)
        {
            _supportedVideoCompresionType = compresionType;
        }

        internal byte[] GetStatusBytes(PortStatusBitmap statusBitmap)
        {
            ArrayList result = new ArrayList();

            if ((statusBitmap & PortStatusBitmap.StateAndFlagStatus) != 0)
            {
                result.Add((byte) _portStateAndFlagStatus);
                result.Add((byte) _portId);
            }

            if ((statusBitmap & PortStatusBitmap.HwMediaStatus) != 0)
            {
                result.Add((byte) _portHwMediaStatus);
                if ((statusBitmap & PortStatusBitmap.HwMediaStatusEx) == PortStatusBitmap.HwMediaStatusEx)
                {
                    result.Add((byte) ((ushort) _portHwMediaStatus >> 8));
                }
            }

            if ((statusBitmap & PortStatusBitmap.ErrorStatus) != 0)
            {
                result.Add((byte) _portErrorStatus);
                result.Add((byte) ((ulong) _portErrorStatus >> 8));
                result.Add((byte) ((ulong) _portErrorStatus >> 16));
                if ((statusBitmap & PortStatusBitmap.ErrorStatusEx) == PortStatusBitmap.ErrorStatusEx)
                {
                    result.Add((byte) ((ulong) _portErrorStatus >> 24));
                    result.Add((byte) ((ulong) _portErrorStatus >> 32));
                    result.Add((byte) ((ulong) _portErrorStatus >> 40));
                }
                // Reset to 0 after returning this value
                _portErrorStatus = 0;
            }

            if ((statusBitmap & PortStatusBitmap.Settings) != 0)
            {
                result.Add((byte) _portSettings);
            }

            if ((statusBitmap & PortStatusBitmap.SupportedVideoCompresionTypes) != 0)
            {
                byte supportedCount = 0;
                if ((_supportedVideoCompresionType & VideoCompresionType.Jpeg) != 0)
                {
                    supportedCount++;
                }
                if ((_supportedVideoCompresionType & VideoCompresionType.Mpeg420) != 0)
                {
                    supportedCount++;
                }
                if ((_supportedVideoCompresionType & VideoCompresionType.Mpeg422) != 0)
                {
                    supportedCount++;
                }
                result.Add(supportedCount);

                if ((_supportedVideoCompresionType & VideoCompresionType.Jpeg) != 0)
                {
                    result.Add((byte) VideoCompresionType.Jpeg);
                }
                if ((_supportedVideoCompresionType & VideoCompresionType.Mpeg420) != 0)
                {
                    result.Add((byte) VideoCompresionType.Mpeg420);
                }
                if ((_supportedVideoCompresionType & VideoCompresionType.Mpeg422) != 0)
                {
                    result.Add((byte) VideoCompresionType.Mpeg422);
                }
            }

            return (byte[]) result.ToArray(typeof (byte));
        }

        #endregion

        #region Id-list, Added/Deleted lists methods

        private VdcpIdList _addedList = new VdcpIdList();
        private VdcpIdList _deletedList = new VdcpIdList();
        private VdcpIdList _tempIdList = new VdcpIdList();

        public void AddAddedId(string idName)
        {
            _addedList.AddId(idName);
        }

        public void AddAddedIdRange(string[] idNames)
        {
            _addedList.AddIdRange(idNames);
        }

        public void ClearAddedIdList()
        {
            lock (_syncRoot)
                _addedList.Clear();
        }

        public void AddDeletedId(string idName)
        {
            _deletedList.AddId(idName);
        }

        public void AddDeletedIdRange(string[] idNames)
        {
            _deletedList.AddIdRange(idNames);
        }

        public void ClearDeletedIdList()
        {
            lock (_syncRoot)
                _deletedList.Clear();
        }

        internal void InitializeTempIdList(VDCP_Command command, VdcpIdList idList)
        {
            lock (_syncRoot)
            {
                _tempIdList.Clear();
                switch (command)
                {
                    case VDCP_Command.IdList:
                    case VDCP_Command.IdList_W:
                        _tempIdList.AddIdRange(idList.GetIds());
                        SetPortHwMediaStatus(0, PortHwMediaStatus.IdsAdded | PortHwMediaStatus.IdsDeleted);
                        break;
                    case VDCP_Command.IdsAddedList:
                    case VDCP_Command.IdsAddedList_W:
                        _tempIdList.AddIdRange(_addedList.GetIds());
                        _addedList.Clear();
                        SetPortHwMediaStatus(0, PortHwMediaStatus.IdsAdded);
                        break;
                    case VDCP_Command.IdsDeletedList:
                    case VDCP_Command.IdsDeletedList_W:
                        _tempIdList.AddIdRange(_deletedList.GetIds());
                        _deletedList.Clear();
                        SetPortHwMediaStatus(0, PortHwMediaStatus.IdsDeleted);
                        break;
                }
            }
        }

        internal string[] PopFromTempIdList(bool useLongNames, int maxTotalNamesLenght, out int remainingIds)
        {
            string[] result = _tempIdList.GetNamesFromList(useLongNames, maxTotalNamesLenght);
            remainingIds = _tempIdList.Count;
            return result;
        }

        #endregion
    }
}