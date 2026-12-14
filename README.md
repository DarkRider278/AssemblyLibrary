# AssemblyLibrary

This repository contains controls, communication drivers, protocol implementations and helper classes for .NET 8 / WPF.

> [!IMPORTANT]
> **Disclaimer:**
> I developed the following functions/controls for my own projects, as I needed them.
> Therefore, some functions may be limited or currently only suitable for specific use cases.

[![Nuget Version](https://img.shields.io/nuget/v/AssemblyLibrary)](https://www.nuget.org/packages/AssemblyLibrary)
[![GitHub License](https://img.shields.io/github/license/DarkRider278/AssemblyLibrary)](LICENSE)
![Nuget Downloads](https://img.shields.io/nuget/dt/AssemblyLibrary)

## Projects

| Project | Target | Description |
|---|---|---|
| [GUIObj](#guiobj) | net8.0-windows | WPF user controls and dialogs |
| [HelpUtility](#helputility) | net8.0 | Helper functions (serialization, strings, time, video) |
| [BaseCommunication](#basecommunication) | net8.0 | TCP / serial communication base, VDCP and Sony 9-pin drivers |
| [ControlEVS](#controlevs) | net8.0 | EVS control via Sony 9-pin |
| [ProtocolOxtel](#protocoloxtel) | net8.0 | Oxtel protocol client |
| [ProtocolSCTE104](#protocolscte104) | net8.0 | SCTE-104 commands |
| [VIZCommunicator](#vizcommunicator) | net8.0 | Communication with the Viz RT system |
| [OptaReader](#optareader) | net8.0-windows | Reader for Opta XML data |
| [TCPServerPlugin](#tcpserverplugin) / [TCPClientPlugin](#tcpclientplugin) | net8.0 | Simple TCP server / client |
| [UDPServerPlugin](#udpserverplugin) / [UDPClientPlugin](#udpclientplugin) | net8.0 | Simple UDP server / client |
| [CPLoader](#cploader) | net8.0 | Loader for CP files |

All projects write their output to `Libs80\`. Version, author and copyright are defined per project in its `Directory.Build.props`.

# GUIObj
User controls + dialogs

## Controls
### CustomTable
Customizable table based on a StackPanel and base controls.

**Available column types:**
- Sorter
- TextBox
- CheckBox
- ComboBox
- Label

### DataBar
Control to save/load the content/state of controls in a file.
Needs to be placed on a panel.

**Supported controls:**
- TextBox
- ComboBox
- RadioButton
- CustomTable

### PicSelector
Control to read all images (png) from a folder and display them in a selectable list.

### RotationSelector
Control to select a rotation (in 45° steps).

### SpinnerInt / SpinnerDouble
Controls to input numbers.

### TimeCheckerGui
Control to set up a DateTime check for a specific time/day.

### TimeLineControl
Control to create a simple timeline (up to 8 channels).

## Dialogs
### CameraControl
Dialog to control position and viewpoint of a virtual camera.

### PropertyWindow
Simple dialog to show properties.

### TranslateWindow
Simple frontend for a dictionary.

# HelpUtility
Some helpful functions.

## SerializeHelper
### SerializeDictonary / DeSerializeDictonary
Serialize/deserialize a dictionary in/from an XML string.

### LoadXml / SaveXml
Load/save an object as XML file.

## StringHelpers
### GetSubString / GetSubStringIncludeStartEnd
Get a substring from a string, with or without the start and end markers.

### GetSubStrings / GetSubStringsRegEx
Get all substrings from a string between a start and an end marker.

### SplitbyChars / SplitbySpace
Split a string by the given characters.

### EscapeStringJSon
Escape special characters in a JSON string.

### NormalizeEmptyString
Return the default string value for empty strings.

## TimeChecker
### IsValid
Check the status of a configured time and day (day of week / hour + minute).

### SetConfig / GetConfig
Set/get the config string for the TimeChecker.

## Utility
### HSVtoRGB
Convert HSV values to RGB values.

### GetPan
Calculate the pan value of 2 points.

### GetTilt
Calculate the tilt value of 2 points.

## VideoUtils
### EncodeFrames / DecodeFrames
Convert frames to hours/minutes/seconds or vice versa.

### FramesToTimeCode / TimeCodeToFrames
Convert frames to a byte timecode or vice versa.

### FramesToStrTimeCode / StrTimeCodeToFrames
Format frames to a string or vice versa.

# BaseCommunication
Base classes for TCP and serial communication (`Communicator`, `TcpChannel`, `TcpChannelServer`, `SerialChannel`) with checksum helpers (`Summators`).

## Drivers
- **VDCP** - driver, parser and event arguments for the Video Disk Control Protocol
- **Sony 9-pin** - `Sony9PinDriver`

# ControlEVS
`ControlEvs` - control of EVS servers (based on the Sony 9-pin driver of BaseCommunication).

# ProtocolOxtel
`OxtelClient` - client for the Oxtel protocol including tally commands.

# ProtocolSCTE104
`SCTE104Cmd` / `Scte104CmdConfig` - creation of SCTE-104 commands.

# VIZCommunicator
Communication with the Viz RT system: base commands (`VizCommandsBase`), `VIZEdit`, clip capture (`VizCommandsClipCapture`) and shared memory commands (`VizSharedMemoryCommands`).

# OptaReader
`COptaReader` - reads Opta XML feeds (F1, F3, F9, F24, F28, F30, F40) and provides games, teams, players, standings, statistics and events.

# TCPServerPlugin
Simple TCP server.

# TCPClientPlugin
Simple TCP client.

# UDPServerPlugin
Simple UDP server.

# UDPClientPlugin
Simple UDP client.

# CPLoader
Class to handle CP files (simple text-based database).
