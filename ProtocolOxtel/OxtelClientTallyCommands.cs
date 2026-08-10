// --------------------------------------------------------------------------------------------------------------------
// <copyright file="OxtelClientTallyCommands.cs" company="">
//   2020
// </copyright>
// <summary>
//   Oxtel protocol class(Tally Mode).
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;

namespace ProtocolOxtel
{
    /// <summary>
    /// Oxtel protocol class(Tally Mode).
    /// </summary>
    public partial class OxtelClientTallyMode
    {
        /// <summary>
        /// Enable video tally.
        /// </summary>
        /// <param name="onoff">
        /// Onoff.
        /// </param>
        public void EnableVideoTally(bool onoff = true)
        {
            string t = string.Format("Y6{0:X01}", onoff ? 1 : 0);
            SendTally(t);
        }
    }
}