 Usb6009KeyboardTrigger.cs

 Description:
 This Unity C# script interfaces with a National Instruments (NI) USB-6009
 data acquisition device using the NI-DAQmx driver library (`nicaiu.dll`).
 It allows real-time analog and digital signal output directly from Unity
 via keyboard input.

 Press 'S' → Sends a HIGH (5 V) analog and digital signal  
 Press 'E' → Sends a LOW  (0 V) analog and digital signal

-------------------------------------------------------------------------------
 Key Features:
 • Calls NI-DAQmx API functions directly through system DLL imports  
   (no extra Unity plugins required)
 • Configures one analog output channel (`Dev2/ao1`) and one digital output
   line (`Dev2/port0/line2`)
 • Maintains persistent task handles for stable runtime communication
 • Provides unified analog + digital write with error handling
 • Ideal for triggering external devices (e.g., EMG systems, cameras, robots)
   from Unity experiments

-------------------------------------------------------------------------------
 Requirements:
 • NI USB-6009 (or compatible NI DAQ device)  
 • NI-DAQmx driver installed on the PC  
 • Unity 2020 or later (C# scripting backend)  
 • Windows OS — `nicaiu.dll` is installed automatically with NI-DAQmx and
   must remain in the system path (do *not* copy it manually)

-------------------------------------------------------------------------------
 Usage:
 1. Attach this script to any GameObject in your Unity scene  
 2. Update the device and channel names (e.g., `"Dev2/ao1"`) to match your setup  
 3. Enter Play Mode and press **S** or **E** to toggle outputs
