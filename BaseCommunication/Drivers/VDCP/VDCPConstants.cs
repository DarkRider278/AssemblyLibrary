using System;

namespace BaseCommunication.Drivers.VDCP
{
    /// <summary>
    /// Standard VDCP constants .
    /// </summary>
    public sealed class VDCPConstants
    {
        #region public Members

        internal const int AllowedReplayNamesByteCount = 80;
        /// <summary>
        /// Port count - 15.
        /// </summary>
        public const byte VDCP_PORTCOUNT = 0x0F;
        /// <summary>
        /// STX - 0x2
        /// </summary>
        public const byte STX = 0x02;
        /// <summary>
        /// Flag for wide-IDs commands.
        /// </summary>
        public const int VDCP_WIDE_FLAG = 0x8000;
        /// <summary>
        /// Standard ID legth.
        /// </summary>
        public const int ID_LENGTH = 8;

        #endregion
    }

    /// <summary>
    /// The kind of the communication channel
    /// </summary>
    public enum CommunicationChannelKind
    {
        /// <summary>
        /// RS232/RS422 channel.
        /// </summary>
        Serial,
        /// <summary>
        /// TCP/IP channel.
        /// </summary>
        Tcp,
        Custom
    }

    /// <summary>
    /// The VDCP Reply
    /// </summary>
    public enum VDCP_Reply : byte
    {
        /// <summary>
        /// ACK acknowledge (0x04).
        /// </summary>
        ACK = 0x04,
        /// <summary>
        /// NACK dis-acknowledge (0x05).
        /// </summary>
        NACK = 0x05
    }

    /// <summary>
    /// dis-ackowledge errors
    /// </summary>
    [Flags]
    public enum VDCP_NackError : byte
    {
        /// <summary>
        /// Undefined error.
        /// </summary>
        Undefined = 0x01,
        //unsused = 0x02,
        /// <summary>
        /// Checksum error.
        /// </summary>
        Checksum = 0x04,
        //unsused = 0x08,
        /// <summary>
        /// Parity error.
        /// </summary>
        Parity = 0x10,
        /// <summary>
        /// Buffer overrrun error.
        /// </summary>
        Overrun = 0x20,
        /// <summary>
        /// Framing error.
        /// </summary>
        Framing = 0x40,
        /// <summary>
        /// Communication timenout.
        /// </summary>
        Timeout = 0x80,
    }

    /// <summary>
    /// VDCP commands.
    /// </summary>
    public enum VDCP_Command
    {
        // command group 0
        /// <summary>
        /// Disable local control.
        /// </summary>
        LocalDisable = 0x000C,
        /// <summary>
        /// Enable local control.
        /// </summary>
        LocalEnable = 0x000D,
        /// <summary>
        /// Delete ID from archive.
        /// </summary>
        DeleteFromArchive = 0x0014,
        /// <summary>
        /// Delete ID from archive. (wide)
        /// </summary>
        DeleteFromArchive_W = DeleteFromArchive | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Mark ID delete protected.
        /// </summary>
        DeleteProtectedId = 0x0015,
        /// <summary>
        /// Mark ID delete protected. (wide)
        /// </summary>
        DeleteProtectedId_W = DeleteProtectedId | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Unmark ID delete protected.
        /// </summary>
        UndeleteProtectedId = 0x0016,
        /// <summary>
        /// Unmark ID delete protected. (wide)
        /// </summary>
        UndeleteProtectedId_W = UndeleteProtectedId | VDCPConstants.VDCP_WIDE_FLAG,
        // command group 1
        /// <summary>
        /// Stop.
        /// </summary>
        Stop = 0x1000,
        /// <summary>
        /// Play.
        /// </summary>
        Play = 0x1001,
        /// <summary>
        /// Record.
        /// </summary>
        Record = 0x1002,
        /// <summary>
        /// Freeze.
        /// </summary>
        Freeze = 0x1003,
        /// <summary>
        /// Still (pause).
        /// </summary>
        Still = 0x1004,
        /// <summary>
        /// Step.
        /// </summary>
        Step = 0x1005,
        /// <summary>
        /// Continue.
        /// </summary>
        Continue = 0x1006,
        /// <summary>
        /// Jog.
        /// </summary>
        Jog = 0x1007,
        /// <summary>
        /// Variable paly.
        /// </summary>
        VariPlay = 0x1008,
        /// <summary>
        /// Unfreeze.
        /// </summary>
        Unfreeze = 0x1009,
        /// <summary>
        /// Set the E-E mode.
        /// </summary>
        EEMode = 0x100A,
        // command group 2
        /// <summary>
        /// Rename the ID.
        /// </summary>
        RenameID = 0x201D,
        /// <summary>
        /// Rename the ID. (wide)
        /// </summary>
        RenameID_W = RenameID | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Preset the standard time.
        /// </summary>
        PresetStdTime = 0x201E,
        /// <summary>
        /// New copy (whats this :-) ?)
        /// </summary>
        NewCopy = 0x201F,
        /// <summary>
        /// New copy (whats this :-) ?) (wide)
        /// </summary>
        NewCopy_W = NewCopy | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Set sort mode.
        /// </summary>
        SortMode = 0x2020,
        /// <summary>
        /// Close the port.
        /// </summary>
        ClosePort = 0x2021,
        /// <summary>
        /// Select the port.
        /// </summary>
        SelectPort = 0x2022,
        /// <summary>
        /// Initialize the record ID.
        /// </summary>
        RecordInit = 0x2023,
        /// <summary>
        /// Initialize the record ID. (wide)
        /// </summary>
        RecordInit_W = RecordInit | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Cue ID and play.
        /// </summary>
        PlayCue = 0x2024,
        /// <summary>
        /// Cue ID and play. (wide)
        /// </summary>
        PlayCue_W = PlayCue | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Cue ID with data and play.
        /// </summary>
        PlayCueWithData = 0x2025,
        /// <summary>
        /// Cue ID with data and play. (wide)
        /// </summary>
        PlayCueWithData_W = PlayCueWithData | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Delete ID.
        /// </summary>
        DeleteId = 0x2026,
        /// <summary>
        /// Delete ID. (wide)
        /// </summary>
        DeleteId_W = DeleteId | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Get ID from archive.
        /// </summary>
        GetFromArchive = 0x2027,
        /// <summary>
        /// Get ID from archive. (wide)
        /// </summary>
        GetFromArchive_W = GetFromArchive | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Clear.
        /// </summary>
        Clear = 0x2029,
        /// <summary>
        /// Send ID to archive.
        /// </summary>
        SendToArchive = 0x202A,
        /// <summary>
        /// Send ID to archive. (wide)
        /// </summary>
        SendToArchive_W = SendToArchive | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// ???
        /// </summary>
        PercentToSignalFull = 0x202B,
        /// <summary>
        /// Initialize the record ID with data.
        /// </summary>
        RecordInitWithData = 0x202C,
        /// <summary>
        /// Initialize the record ID with data. (wide)
        /// </summary>
        RecordInitWithData_W = RecordInitWithData | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Select the logical drive
        /// </summary>
        SelectLogicalDrive = 0x202D,
        /// <summary>
        /// Delete system ID.
        /// </summary>
        SystemDeleteId = 0x202E,
        /// <summary>
        /// Delete system ID. (wide)
        /// </summary>
        SystemDeleteId_W = SystemDeleteId | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Preset the TC.
        /// </summary>
        Preset = 0x2030,
        /// <summary>
        /// Set the video compresion rate.
        /// </summary>
        VideoCompressionRate = 0x2031,
        /// <summary>
        /// Set tha audio sample rate.
        /// </summary>
        AudioSampleRate = 0x2032,
        /// <summary>
        /// Set the audio compresion rate.
        /// </summary>
        AudioCompressionRate = 0x2033,
        /// <summary>
        /// Set the audio IN level.
        /// </summary>
        AudioInLevel = 0x2034,
        /// <summary>
        /// Set the audio OUT level.
        /// </summary>
        AudioOutLevel = 0x2035,
        /// <summary>
        /// Set the video compresion parameter.
        /// </summary>
        VideoCompressionParam = 0x2037,
        /// <summary>
        /// Select the output.
        /// </summary>
        SelectOutput = 0x2038,
        /// <summary>
        /// Select the input.
        /// </summary>
        SelectInput = 0x2039,
        /// <summary>
        /// Set the record mode.
        /// </summary>
        RecordMode = 0x203A,
        /// <summary>
        /// Adjust the SC.
        /// </summary>
        SCAdjust = 0x2041,
        /// <summary>
        /// Adjust the HPost.
        /// </summary>
        HPostAdjust = 0x2042,
        /// <summary>
        /// Preroll the disk.
        /// </summary>
        DiskPreroll = 0x2043,
        /// <summary>
        /// Copy the ID to file.
        /// </summary>
        CopyFileTo = 0x2050,
        /// <summary>
        /// Copy the ID to file. (wide)
        /// </summary>
        CopyFileTo_W = CopyFileTo | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Delete the ID from file.
        /// </summary>
        DeleteFileFrom = 0x2051,
        /// <summary>
        /// Delete the ID from file. (wide)
        /// </summary>
        DeleteFileFrom_W = DeleteFileFrom | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Abort the copy ID to file operation.
        /// </summary>
        AbortCopyFileTo = 0x2052,
        /// <summary>
        /// Abort the copy ID to file operation. (wide)
        /// </summary>
        AbortCopyFileTo_W = AbortCopyFileTo | VDCPConstants.VDCP_WIDE_FLAG,
        // group 3
        /// <summary>
        /// Open port.
        /// </summary>
        OpenPort = 0x3001,
        /// <summary>
        /// List next ID.
        /// </summary>
        Next = 0x3002,
        /// <summary>
        /// List next ID. (wide)
        /// </summary>
        Next_W = Next | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// List last ID.
        /// </summary>
        Last = 0x3003,
        /// <summary>
        /// Request the port status.
        /// </summary>
        PortStatusRequest = 0x3005,
        /// <summary>
        /// Request the port positon.
        /// </summary>
        PositionRequest = 0x3006,
        /// <summary>
        /// Request the active ID.
        /// </summary>
        ActiveIdRequest = 0x3007,
        /// <summary>
        /// Request the active ID. (wide)
        /// </summary>
        ActiveIdRequest_W = ActiveIdRequest | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Request device type.
        /// </summary>
        DeviceTypeRequest = 0x3008,
        /// <summary>
        /// Request system status.
        /// </summary>
        SystemStatusRequest = 0x3010,
        /// <summary>
        /// Request list of IDs.
        /// </summary>
        IdList = 0x3011,
        /// <summary>
        /// Request list of IDs. (wide)
        /// </summary>
        IdList_W = IdList | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Request the ID size.
        /// </summary>
        IDSizeRequest = 0x3014,
        /// <summary>
        /// Request the ID size. (wide)
        /// </summary>
        IDSizeRequest_W = IDSizeRequest | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Request list of IDs added to the archive.
        /// </summary>
        IdsAddedToArchive = 0x3015,
        /// <summary>
        /// Request list of IDs added to the archive. (wide)
        /// </summary>
        IdsAddedToArchive_W = IdsAddedToArchive | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Request ID details.
        /// </summary>
        IDRequest = 0x3016,
        /// <summary>
        /// Request ID details. (wide)
        /// </summary>
        IDRequest_W = IDRequest | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Request the compresion settings.
        /// </summary>
        CompressionSettingsRequest = 0x3017,
        /// <summary>
        /// Request list of added IDs.
        /// </summary>
        IdsAddedList = 0x3018,
        /// <summary>
        /// Request list of added IDs. (wide)
        /// </summary>
        IdsAddedList_W = IdsAddedList | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Request list of deleted IDs.
        /// </summary>
        IdsDeletedList = 0x3019,
        /// <summary>
        /// Request list of deleted IDs. (wide)
        /// </summary>
        IdsDeletedList_W = IdsDeletedList | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Request the status for multiple ports.
        /// </summary>
        MultiportstatusRequest = 0x3025,
        // group 5
        /// <summary>
        /// Abort macro.
        /// </summary>
        AbortMacro = 0x5060,
        /// <summary>
        /// List active makros.
        /// </summary>
        ActiveMacroList = 0x5061,
        /// <summary>
        /// Request macko status.
        /// </summary>
        MacroStatus = 0x5062,
        /// <summary>
        /// Copy ID macro.
        /// </summary>
        CopyFileMacro = 0x5063,
        /// <summary>
        /// Copy ID macro. (wide)
        /// </summary>
        CopyFileMacro_W = CopyFileMacro | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Get ID from archive macro.
        /// </summary>
        GetFromArchiveMacro = 0x5064,
        /// <summary>
        /// Get ID from archive macro. (wide)
        /// </summary>
        GetFromArchiveMacro_W = GetFromArchiveMacro | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Send ID to archive macro.
        /// </summary>
        SendToArchiveMacro = 0x5065,
        /// <summary>
        /// Send ID to archive macro. (wide)
        /// </summary>
        SendToArchiveMacro_W = SendToArchiveMacro | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Prepare ID to play macro.
        /// </summary>
        PrepareIdToPlayMacro = 0x5066,
        /// <summary>
        /// Prepare ID to play macro. (wide)
        /// </summary>
        PrepareIdToPlayMacro_W = PrepareIdToPlayMacro | VDCPConstants.VDCP_WIDE_FLAG,
        /// <summary>
        /// Close ID from play macro.
        /// </summary>
        CloseIdFromPlayMacro = 0x5067,
        /// <summary>
        /// Close ID from play macro. (wide)
        /// </summary>
        CloseIdFromPlayMacro_W = CloseIdFromPlayMacro | VDCPConstants.VDCP_WIDE_FLAG
    }

    #region Port Status

    [Flags]
    internal enum PortStatusBitmap : byte
    {
        StateAndFlagStatus = 1,
        HwMediaStatus = 2,
        ErrorStatus = 4,
        Settings = 8,
        SupportedVideoCompresionTypes = 16,
        ErrorStatusEx = 32 | ErrorStatus,
        HwMediaStatusEx = 64 | HwMediaStatus
    }

    /// <summary>
    /// Status of the port.
    /// </summary>
    [Flags]
    public enum PortStateAndFlagStatus : byte
    {
        /// <summary>
        /// Idle
        /// </summary>
        Idle = 0x01,
        /// <summary>
        /// Cue initialized.
        /// </summary>
        CueInit = 0x02,
        /// <summary>
        /// Playing or recording.
        /// </summary>
        PlayOrRecord = 0x04,
        /// <summary>
        /// Still (pause)
        /// </summary>
        Still = 0x08,
        /// <summary>
        /// Jog mode.
        /// </summary>
        Jog = 0x10,
        /// <summary>
        /// Variable play.
        /// </summary>
        VariablePlay = 0x20,
        /// <summary>
        /// Port is busy.
        /// </summary>
        PortBusy = 0x40,
        /// <summary>
        /// Cue DONE.
        /// </summary>
        CueInitDone = 0x80
    }

    /// <summary>
    /// Status of the port hardware.
    /// </summary>
    [Flags]
    public enum PortHwMediaStatus
    {
        /// <summary>
        /// Port is down.
        /// </summary>
        PortDown = 0x01,
        /// <summary>
        /// Port has added IDs.
        /// </summary>
        IdsAdded = 0x02,
        /// <summary>
        /// Port has deleted IDs.
        /// </summary>
        IdsDeleted = 0x04,
        /// <summary>
        /// Port has IDs added to archive.
        /// </summary>
        IdsAddedToArch = 0x08,
        /// <summary>
        /// No refernce on input.
        /// </summary>
        NoRefInput = 0x10,
        /// <summary>
        /// No video on input.
        /// </summary>
        NoVideoInput = 0x20,
        /// <summary>
        /// No audio on input.
        /// </summary>
        NoAudioInput = 0x40,
        /// <summary>
        /// Audio overloaded.
        /// </summary>
        AudioOverload = 0x80,
        /// <summary>
        /// No tomecode on input.
        /// </summary>
        NoTimeCodeInput = 0x0100
    }

    /// <summary>
    /// Error staus of the port
    /// </summary>
    [Flags]
    public enum PortErrorStatus
    {
        // byte 1
        /// <summary>
        /// System error.
        /// </summary>
        SystemError = 0x01,
        /// <summary>
        /// Ilegal value.
        /// </summary>
        IllegalValue = 0x02,
        /// <summary>
        /// Invalid port.
        /// </summary>
        InvalidPort = 0x04,
        /// <summary>
        /// Wrong port type.
        /// </summary>
        WrongPortType = 0x08,
        /// <summary>
        /// Command queue is full.
        /// </summary>
        CommandQueueFull = 0x10,
        /// <summary>
        /// Disk is full.
        /// </summary>
        DiskFull = 0x20,
        /// <summary>
        /// Command receved while busy.
        /// </summary>
        CmdWhileBusy = 0x40,
        /// <summary>
        /// Command not supported.
        /// </summary>
        NotSupported = 0x80,
        // byte 2
        /// <summary>
        /// Invalid ID.
        /// </summary>
        InvalidId = 0x100,
        /// <summary>
        /// ID not found.
        /// </summary>
        IdNotFound = 0x200,
        /// <summary>
        /// ID already exist.
        /// </summary>
        IdAlreadyExists = 0x400,
        /// <summary>
        /// ID still recording.
        /// </summary>
        IdStillRecording = 0x800,
        /// <summary>
        /// ID still playing.
        /// </summary>
        IdStillPlaying = 0x1000,
        /// <summary>
        /// ID not transferred from archive.
        /// </summary>
        IdNotTransFromArch = 0x2000,
        /// <summary>
        /// ID not transferred to archive.
        /// </summary>
        IdNotTransToArch = 0x4000,
        /// <summary>
        /// ID is delet protected.
        /// </summary>
        IdDeleteProtected = 0x8000,
        // byte 3
        /// <summary>
        /// Port is not cue init state.
        /// </summary>
        NotInCueInitState = 0x010000,
        /// <summary>
        /// Cue still not done.
        /// </summary>
        CueNotDone = 0x020000,
        /// <summary>
        /// Port is not idle.
        /// </summary>
        PortNotIdle = 0x040000,
        /// <summary>
        /// Port is playing.
        /// </summary>
        PortPlaying = 0x080000,
        /// <summary>
        /// Port is not active.
        /// </summary>
        PortNotActive = 0x100000,
        /// <summary>
        /// Cue failed or operation failed.
        /// </summary>
        CueOrOperationFailed = 0x200000,
        /// <summary>
        /// Network error.
        /// </summary>
        NetworkError = 0x400000,
        /// <summary>
        /// System rebooted.
        /// </summary>
        SystemRebooted = 0x800000
    }

    /// <summary>
    /// Port type settings
    /// </summary>
    [Flags]
    public enum PortSettings : byte
    {
        /// <summary>
        /// Off
        /// </summary>
        Off = 0x01,
        /// <summary>
        /// Composite
        /// </summary>
        Composite = 0x02,
        /// <summary>
        /// S-Video
        /// </summary>
        SVideo = 0x04,
        /// <summary>
        /// YUV 
        /// </summary>
        YUV = 0x08,
        /// <summary>
        /// D1
        /// </summary>
        D1 = 0x10
    }

    #endregion

    /// <summary>
    /// Open model.
    /// </summary>
    public enum VdcpOpenMode
    {
        /// <summary>
        /// Open and let port unlocked.
        /// </summary>
        UnlockedMode = 0,
        /// <summary>
        /// Open and lokc the port.
        /// </summary>
        LockedMode = 1
    }

    /// <summary>
    /// ID status
    /// </summary>
    [Flags]
    public enum VdcpIdRequestStatus
    {
        // byte 1
        /// <summary>
        /// ID present in disk.
        /// </summary>
        InDisk = 0x01,
        /// <summary>
        /// ID on archive transfer list.
        /// </summary>
        InArchiveTransferList = 0x02,
        /// <summary>
        /// ID in archive.
        /// </summary>
        InArchive = 0x04,
        /// <summary>
        /// ID is delete protected.
        /// </summary>
        DeleteProtected = 0x08,
        /// <summary>
        /// ID in offline storage.
        /// </summary>
        InOfflineStorage = 0x10,
        /// <summary>
        /// OD on offline storage transfer list.
        /// </summary>
        InOfflineStorageTransferList = 0x20,
        /// <summary>
        /// ID transfer in progress.
        /// </summary>
        TransferInProgress = 0x40,
        /// <summary>
        /// Query pending.
        /// </summary>
        QueryPending = 0x80,
        // byte 2
        /// <summary>
        /// Not ready to play.
        /// </summary>
        NotReadyToPlay = 0x0100,
        /// <summary>
        /// Not ready to transfer.
        /// </summary>
        NotReadyToTransfer = 0x0200,
        /// <summary>
        /// Not ready to archive.
        /// </summary>
        NotReadyToArchive = 0x0400
    }

    /// <summary>
    /// Vide compresion types.
    /// </summary>
    [Flags]
    public enum VideoCompresionType : byte
    {
        /// <summary>
        /// Default compresion.
        /// </summary>
        Default = 0,
        /// <summary>
        /// Jpeg compresion.
        /// </summary>
        Jpeg = 1,
        /// <summary>
        /// MPEG 4-2-0 compresion.
        /// </summary>
        Mpeg420 = 2,
        /// <summary>
        /// MPEG 4-2-2 compresion.
        /// </summary>
        Mpeg422 = 3
    }

    /// <summary>
    /// E-E modes.
    /// </summary>
    public enum VdcpEEMode :byte
    {
        /// <summary>
        /// E-E off.
        /// </summary>
        Off = 0,
        /// <summary>
        /// E-E on.
        /// </summary>
        On = 1,
        /// <summary>
        /// E-E auto
        /// </summary>
        Auto = 2
    }

    /// <summary>
    /// Timecode types
    /// </summary>
    public enum VdcpTimecodeType : byte
    {
        /// <summary>
        /// NTSC drop frame.
        /// </summary>
        DropFrame = 0,
        /// <summary>
        /// NTSC non drop frame.
        /// </summary>
        NonDropFrame = 1,
        /// <summary>
        /// PAL.
        /// </summary>
        Pal = 2
    }

    /// <summary>
    /// Systeme status bitmap.
    /// </summary>
    [Flags]
    public enum SystemStatusBitmap : byte
    {
        /// <summary>
        /// Obtains status byte 1.
        /// </summary>
        SystemStatus1 = 0x01,
        /// <summary>
        /// Obtains status byte 2.
        /// </summary>
        SystemStatus2 = 0x02,
        /// <summary>
        /// Obtains status byte 3.
        /// </summary>
        SystemStatus3 = 0x04,
        /// <summary>
        /// Obtains status byte 4.
        /// </summary>
        SystemStatus4 = 0x08,
        /// <summary>
        /// Obtains status byte 5.
        /// </summary>
        SystemStatus5 = 0x10,
        /// <summary>
        /// Obtains status byte 6.
        /// </summary>
        SystemStatus6 = 0x20,
        /// <summary>
        /// Obtains extended status bytes.
        /// </summary>
        Extended_SS1_SS2 = 0x40
    }

    /// <summary>
    /// Disk status
    /// </summary>
    [Flags]
    public enum DiskStatus : byte
    {
        /// <summary>
        /// Disk is full.
        /// </summary>
        DiskFull = 0x01,
        /// <summary>
        /// System is down.
        /// </summary>
        SystemDown = 0x02,
        /// <summary>
        /// Disk is down.
        /// </summary>
        DiskDown = 0x03,
        /// <summary>
        /// Remote control is disabled.
        /// </summary>
        RemoteControlDisabled = 0x04
    }

    /// <summary>
    /// Sustem status.
    /// </summary>
    [Flags]
    public enum SubsytemStatus
    {
        // byte 1
        /// <summary>
        /// Archive is available.
        /// </summary>
        ArchiveAvailable = 0x01,
        /// <summary>
        /// Archive is full.
        /// </summary>
        ArchiveFull = 0x02,
        // byte 2
        /// <summary>
        /// Local offline storage is available.
        /// </summary>
        LocalOfflineStorageAvailable = 0x0100,
        /// <summary>
        /// System offline storage is available.
        /// </summary>
        SystemOfflineStorageAvailable = 0x0200,
        /// <summary>
        /// Local offline storage is full.
        /// </summary>
        LocalOfflineStorageFull = 0x0400,
        /// <summary>
        /// System offline storage is full.
        /// </summary>
        SystemOfflineStorageFull = 0x0800,
    }

    #region Enumeration Definition

    /// <summary>
    /// Port securiry modes.
    /// </summary>
    public enum PortSecurityMode : byte
    {
        /// <summary>
        /// Port is unlocked.
        /// </summary>
        Unlocked = 0,
        /// <summary>
        /// Port is locked.
        /// </summary>
        Locked = 1
    }

    /// <summary>
    /// Position type
    /// </summary>
    [Flags]
    public enum PositionType : byte
    {
        /// <summary>
        /// Remaining positon.
        /// </summary>
        Remaining = 0,
        /// <summary>
        /// Absolute position.
        /// </summary>
        Absolute = 1,
        /// <summary>
        /// Relative position.
        /// </summary>
        Relative = 2
    }

    #endregion
}