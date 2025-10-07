using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class Usb6009KeyboardTrigger : MonoBehaviour
{
    // ------- NI-DAQmx constants & DLL imports -------------------
    private const int DAQmx_Val_Volts = 10348;
    private const double TIMEOUT = 10.0;          // seconds

    [DllImport("nicaiu.dll", CharSet = CharSet.Ansi)]
    static extern int DAQmxCreateTask(string name, out IntPtr taskHandle);

    [DllImport("nicaiu.dll", CharSet = CharSet.Ansi)]
    static extern int DAQmxCreateAOVoltageChan(
        IntPtr taskHandle, string physicalChannel, string nameToAssignToChannel,
        double minVal, double maxVal, int units, string customScaleName);

    [DllImport("nicaiu.dll")]
    static extern int DAQmxWriteAnalogScalarF64(
        IntPtr taskHandle, bool autoStart, double timeout, double value, IntPtr reserved);

    [DllImport("nicaiu.dll")]
    static extern int DAQmxCreateDOChan(
        IntPtr taskHandle, string lines, string nameToAssignToLines, int lineGrouping);

    [DllImport("nicaiu.dll")]
    static extern int DAQmxWriteDigitalLines(
        IntPtr taskHandle, int numSampsPerChan, bool autoStart, double timeout,
        bool dataLayout, byte[] writeArray, out int sampsPerChanWritten, IntPtr reserved);

    [DllImport("nicaiu.dll")]
    static extern int DAQmxStopTask(IntPtr taskHandle);

    [DllImport("nicaiu.dll")]
    static extern int DAQmxClearTask(IntPtr taskHandle);

    // ------- Handles kept for the whole run ---------------------
    private IntPtr aoTask = IntPtr.Zero;
    private IntPtr doTask = IntPtr.Zero;

    // ------------------------------------------------------------
    void Start()
    {
        // ----- configure AO once --------------------------------
        int err = DAQmxCreateTask("", out aoTask);
        if (err == 0)
            err = DAQmxCreateAOVoltageChan(aoTask, "Dev2/ao1", "",
                                           0.0, 5.0, DAQmx_Val_Volts, null);
        if (err != 0)
            Debug.LogError($"[DAQ] Error initialising AO: {err}");

        // ----- configure DO once --------------------------------
        err = DAQmxCreateTask("", out doTask);
        if (err == 0)
            err = DAQmxCreateDOChan(doTask, "Dev2/port0/line2", "", 0);   // single line
        if (err != 0)
            Debug.LogError($"[DAQ] Error initialising DO: {err}");

        WriteSignals(0.0, false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
            WriteSignals(5.0, true);    // HIGH analog & HIGH digital

        if (Input.GetKeyDown(KeyCode.E))
            WriteSignals(0.0, false);   // LOW  analog & LOW  digital
    }

    // ---------- unified write -----------------------------------
    private void WriteSignals(double voltage, bool digitalState)
    {
        string ts = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

        // 1) analog
        int err = DAQmxWriteAnalogScalarF64(aoTask, true, TIMEOUT, voltage, IntPtr.Zero);
        if (err != 0)
            Debug.LogError($"[DAQ] {ts} | AO write error: {err}");

        // 2) digital immediately after
        byte[] data = { (byte)(digitalState ? 1 : 0) };
        int written;
        err = DAQmxWriteDigitalLines(doTask, 1, true, TIMEOUT, false, data, out written, IntPtr.Zero);
        if (err != 0)
            Debug.LogError($"[DAQ] {ts} | DO write error: {err}");

        Debug.Log($"[DAQ] {ts} | AO={voltage:0.0} V  DO={(digitalState ? "HIGH" : "LOW")}");
    }

    // ---------- clean-up ----------------------------------------
    void OnDestroy()
    {
        if (aoTask != IntPtr.Zero) { DAQmxStopTask(aoTask); DAQmxClearTask(aoTask); }
        if (doTask != IntPtr.Zero) { DAQmxStopTask(doTask); DAQmxClearTask(doTask); }
    }
}
