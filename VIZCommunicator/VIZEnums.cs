namespace VIZCommunicator
{
    public enum VIZLayer { FRONT_LAYER, MAIN_LAYER, BACK_LAYER };
    public enum VIZAnimCommand { START, STOP, RESET, CONTINUE, REVERSE_CONTINUE, SET_POSITION };
    public enum VIZContentType { TEXT, IMAGE, GEOM, CRAWLTEXT };
    public enum VIZGeomType { POSITION, ROTATION, SCALING };
    public enum VIZDirectorActionType { TASK, COMMAND };

    public enum VIZCameraSettingTyp
    {
        PAN,
        TILT,
        ZOOM
    };

    public enum VIZVCGetSet
    {
        VIDEO_SET,
        VIDEO_GET,
        VIDEO_ENUMERATE,
        KEY_SET,
        KEY_GET,
        AUDIO_SET,
        AUDIO_GET,
        AUDIO_ENUMERATE,
        VBI_SET,
        VBI_GET,
        VBI_ENUMERATE,
        PROXY_SET,
        PROXY_GET,
        PROXY_ENUMERATE,
    };

    public enum VIZVCCommands
    {
        CREATE,
        RESOLUTION,
        CONTAINER,
        CODEC,
        OPTION,
        NAME,
        CONTROL
    }

    public enum VIZVCVideoContainer
    {
        AVI,
        MPG,
        P2_MXF,
        XDCAM_MXF,
        DVCPRO_MXF,
        MATROX_MOV,
        QT_MOV,
        ASF,
        WMV
    }

    public enum VIZVCAudioContainer
    {
        WAV,
        W64,
        AIFF,
        MXF
    }

    public enum VIZVCOptionGroup
    {
        ALL,
        AUDIO,
        IFRAME,
        VBI,
        TC,
        ASFAUDIO,
        ASFVIDEO,
        QTCODEC,
        QTVIDEO
    }

    public enum VIZVCRecordCMDs
    {
        RECORD,
        PAUSE,
        FLUSH
    }

    public enum VIZVCQueryClipsValues
    {
        GET_REQUESTED_DURATION,
        GET_RECORDED_DURATION,
        GET_TOTAL_DURATION
    }

    public enum VIZSync
    {
        BLACKBURST,
        DIGITAL_INPUT_1,
        DIGITAL_INPUT_2
    }

    /// <summary>
    /// Container Position
    /// </summary>
    public enum VIZTreePosition
    {
        /// <summary>
        /// as Child, same as Down
        /// </summary>
        RIGHT,
        /// <summary>
        /// as Child, same as RIGHT
        /// </summary>
        DOWN,
        /// <summary>
        /// same Level above, same as PREVIOUS, without container->first in tree
        /// </summary>
        TOP,
        /// <summary>
        /// same Level above, same as PREVIOUS, without container->first in tree
        /// </summary>
        PREVIOUS,
        /// <summary>
        /// same Level under, same as NEXT
        /// </summary>
        BOTTOM,
        /// <summary>
        /// same Level under, same as BOTTOM
        /// </summary>
        NEXT,
        /// <summary>
        /// as Parent, same as UP
        /// </summary>
        LEFT,
        /// <summary>
        /// as Parent, same as LEFT
        /// </summary>
        UP
    }

    public enum VIZContainerTransformation
    {
        _3D,
        BOX
    }

    public enum VizTextureType
    {
        IMAGE,
        LIVE,
        CLIP,
        GFX,
        /// <summary>
        /// only as TEXTURE
        /// </summary>
        AUX,
        /// <summary>
        /// only as DVE
        /// </summary>
        SUPERCHANNEL,
        /// <summary>
        /// only as DVE
        /// </summary>
        IMAGECHANNEL,
        FOREGROUND,
        BACKGROUND,
        /// <summary>
        /// only on Container
        /// </summary>
        DYNAMIC_SCENE,
        /// <summary>
        /// only on Container
        /// </summary>
        DYNAMIC_TEXTURE,
        /// <summary>
        /// only on Container
        /// </summary>
        VIEWPORT_TILE
    }

}