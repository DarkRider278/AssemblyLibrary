// --------------------------------------------------------------------------------------------------------------------
// <copyright file="OxtelClientEnum.cs" company="">
//   2020
// </copyright>
// <summary>
//   Oxtel protocol class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ProtocolOxtel
{
    /// <summary>
    /// Oxtel protocol class.
    /// </summary>
    public partial class OxtelClient
    {
        /// <summary>
        /// Keyer flag.
        /// </summary>
        public enum KeyerFlag
        {
            /// <summary>
            /// Down.
            /// </summary>
            Down = 0x0,

            /// <summary>
            /// Up.
            /// </summary>
            Up = 0x1,

            /// <summary>
            /// Toggle.
            /// </summary>
            Toggle = 0x2
        }

        /// <summary>
        /// Mixer change.
        /// </summary>
        public enum MixerChange
        {
            /// <summary>
            /// Cut to A.
            /// </summary>
            CuttoA = 0,

            /// <summary>
            /// Cut to B.
            /// </summary>
            CuttoB = 1,

            /// <summary>
            /// Fade to A.
            /// </summary>
            FadetoA = 2,

            /// <summary>
            /// Fade to B.
            /// </summary>
            FadetoB = 3,

            /// <summary>
            /// Cut A/B.
            /// </summary>
            CutAB = 4,

            /// <summary>
            /// Fade A/B.
            /// </summary>
            FadeAB = 5
        }

        /// <summary>
        /// Mixer transition type.
        /// </summary>
        public enum MixerTransitionType
        {
            /// <summary>
            /// V fade.
            /// </summary>
            VFade = 0x1,

            /// <summary>
            /// X fade.
            /// </summary>
            XFade = 0x3,

            /// <summary>
            /// Cut.
            /// </summary>
            Cut = 0x5
        }

        /// <summary>
        /// Stop flag.
        /// </summary>
        public enum StopFlag
        {
            /// <summary>
            /// Complete cycle.
            /// </summary>
            CompleteCycle = 0x0,

            /// <summary>
            /// Immediately.
            /// </summary>
            Immediately = 0x1
        }

        /// <summary>
        /// Text update flag.
        /// </summary>
        public enum TextUpdateFlag
        {
            /// <summary>
            /// No render/append.
            /// </summary>
            NoRenderAppend = 0x0,

            /// <summary>
            /// Render.
            /// </summary>
            Render = 0x1,

            /// <summary>
            /// Append.
            /// </summary>
            Append = 0x2,

            /// <summary>
            /// Render + append.
            /// </summary>
            RenderAppend = 0x3
        }
    }
}