using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

public static class Mpk3
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct MIDIINCAPS { public ushort wMid, wPid; public uint vDriverVersion; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string szPname; public uint dwSupport; }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct MIDIOUTCAPS { public ushort wMid, wPid; public uint vDriverVersion; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string szPname; public ushort wTechnology, wVoices, wNotes, wChannelMask; public uint dwSupport; }
    [StructLayout(LayoutKind.Sequential)]
    struct MIDIHDR { public IntPtr lpData; public uint dwBufferLength, dwBytesRecorded; public IntPtr dwUser; public uint dwFlags; public IntPtr lpNext, reserved; public uint dwOffset; [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)] public IntPtr[] dwReserved; }

    [DllImport("winmm.dll")] static extern uint midiInGetNumDevs();
    [DllImport("winmm.dll")] static extern uint midiOutGetNumDevs();
    [DllImport("winmm.dll", CharSet = CharSet.Unicode)] static extern uint midiInGetDevCaps(UIntPtr id, out MIDIINCAPS caps, uint size);
    [DllImport("winmm.dll", CharSet = CharSet.Unicode)] static extern uint midiOutGetDevCaps(UIntPtr id, out MIDIOUTCAPS caps, uint size);
    [DllImport("winmm.dll")] static extern uint midiInOpen(out IntPtr h, uint id, IntPtr cb, IntPtr inst, uint flags);
    [DllImport("winmm.dll")] static extern uint midiOutOpen(out IntPtr h, uint id, IntPtr cb, IntPtr inst, uint flags);
    [DllImport("winmm.dll")] static extern uint midiInClose(IntPtr h);
    [DllImport("winmm.dll")] static extern uint midiOutClose(IntPtr h);
    [DllImport("winmm.dll")] static extern uint midiInStart(IntPtr h);
    [DllImport("winmm.dll")] static extern uint midiInStop(IntPtr h);
    [DllImport("winmm.dll")] static extern uint midiInReset(IntPtr h);
    [DllImport("winmm.dll")] static extern uint midiInPrepareHeader(IntPtr h, IntPtr hdr, uint size);
    [DllImport("winmm.dll")] static extern uint midiInUnprepareHeader(IntPtr h, IntPtr hdr, uint size);
    [DllImport("winmm.dll")] static extern uint midiInAddBuffer(IntPtr h, IntPtr hdr, uint size);
    [DllImport("winmm.dll")] static extern uint midiOutPrepareHeader(IntPtr h, IntPtr hdr, uint size);
    [DllImport("winmm.dll")] static extern uint midiOutUnprepareHeader(IntPtr h, IntPtr hdr, uint size);
    [DllImport("winmm.dll")] static extern uint midiOutLongMsg(IntPtr h, IntPtr hdr, uint size);

    const uint MHDR_DONE = 1;
    public const int MsgLen = 254;

    public static List<string> Ports()
    {
        var l = new List<string>();
        for (uint i = 0; i < midiInGetNumDevs(); i++) { MIDIINCAPS c; midiInGetDevCaps((UIntPtr)i, out c, (uint)Marshal.SizeOf(typeof(MIDIINCAPS))); l.Add("in " + i + ": " + c.szPname); }
        for (uint i = 0; i < midiOutGetNumDevs(); i++) { MIDIOUTCAPS c; midiOutGetDevCaps((UIntPtr)i, out c, (uint)Marshal.SizeOf(typeof(MIDIOUTCAPS))); l.Add("out " + i + ": " + c.szPname); }
        return l;
    }

    static int FindIn() { for (uint i = 0; i < midiInGetNumDevs(); i++) { MIDIINCAPS c; midiInGetDevCaps((UIntPtr)i, out c, (uint)Marshal.SizeOf(typeof(MIDIINCAPS))); if (c.szPname.StartsWith("MPK mini 3")) return (int)i; } return -1; }
    static int FindOut() { for (uint i = 0; i < midiOutGetNumDevs(); i++) { MIDIOUTCAPS c; midiOutGetDevCaps((UIntPtr)i, out c, (uint)Marshal.SizeOf(typeof(MIDIOUTCAPS))); if (c.szPname.StartsWith("MPK mini 3")) return (int)i; } return -1; }

    static IntPtr Hdr(int len, out IntPtr data)
    {
        data = Marshal.AllocHGlobal(len);
        var h = new MIDIHDR { lpData = data, dwBufferLength = (uint)len, dwReserved = new IntPtr[8] };
        IntPtr p = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MIDIHDR)));
        Marshal.StructureToPtr(h, p, false);
        return p;
    }

    static void SendSysex(IntPtr hOut, byte[] msg)
    {
        IntPtr data; IntPtr hdr = Hdr(msg.Length, out data);
        Marshal.Copy(msg, 0, data, msg.Length);
        uint sz = (uint)Marshal.SizeOf(typeof(MIDIHDR));
        Check(midiOutPrepareHeader(hOut, hdr, sz), "midiOutPrepareHeader");
        Check(midiOutLongMsg(hOut, hdr, sz), "midiOutLongMsg");
        for (int i = 0; i < 200; i++) { if ((((MIDIHDR)Marshal.PtrToStructure(hdr, typeof(MIDIHDR))).dwFlags & MHDR_DONE) != 0) break; Thread.Sleep(5); }
        midiOutUnprepareHeader(hOut, hdr, sz);
        Marshal.FreeHGlobal(hdr); Marshal.FreeHGlobal(data);
    }

    static void Check(uint r, string what) { if (r != 0) throw new Exception(what + " failed (MMSYSERR " + r + ")"); }

    // Returns the 254-byte program message from the device, retrying a few
    // times because a query is occasionally lost.
    public static byte[] Read(int pgm)
    {
        Exception last = null;
        for (int attempt = 0; attempt < 4; attempt++)
        {
            try { return ReadOnce(pgm); }
            catch (Exception e) { last = e; Thread.Sleep(150); }
        }
        throw last;
    }

    static byte[] ReadOnce(int pgm)
    {
        if (pgm < 0 || pgm > 8) throw new ArgumentException("program 0-8");
        int iIn = FindIn(), iOut = FindOut();
        if (iIn < 0 || iOut < 0) throw new Exception("MPK mini 3 not found");
        IntPtr hIn, hOut;
        Check(midiInOpen(out hIn, (uint)iIn, IntPtr.Zero, IntPtr.Zero, 0), "midiInOpen");
        try
        {
            Check(midiOutOpen(out hOut, (uint)iOut, IntPtr.Zero, IntPtr.Zero, 0), "midiOutOpen");
            try
            {
                IntPtr data; IntPtr hdr = Hdr(1024, out data);
                uint sz = (uint)Marshal.SizeOf(typeof(MIDIHDR));
                Check(midiInPrepareHeader(hIn, hdr, sz), "midiInPrepareHeader");
                Check(midiInAddBuffer(hIn, hdr, sz), "midiInAddBuffer");
                Check(midiInStart(hIn), "midiInStart");
                SendSysex(hOut, new byte[] { 0xF0, 0x47, 0x7F, 0x49, 0x66, 0x00, 0x01, (byte)pgm, 0xF7 });
                byte[] result = null;
                for (int i = 0; i < 120; i++)
                {
                    var h = (MIDIHDR)Marshal.PtrToStructure(hdr, typeof(MIDIHDR));
                    if ((h.dwFlags & MHDR_DONE) != 0 && h.dwBytesRecorded > 0)
                    {
                        var buf = new byte[h.dwBytesRecorded]; Marshal.Copy(data, buf, 0, buf.Length);
                        if (buf.Length == MsgLen && buf[0] == 0xF0 && buf[1] == 0x47 && buf[2] == 0x00 && buf[3] == 0x49 && buf[4] == 0x67 && buf[7] == pgm) { result = buf; break; }
                        // Not ours: re-queue the buffer and keep waiting.
                        midiInUnprepareHeader(hIn, hdr, sz);
                        h.dwBytesRecorded = 0; h.dwFlags = 0; Marshal.StructureToPtr(h, hdr, false);
                        midiInPrepareHeader(hIn, hdr, sz); midiInAddBuffer(hIn, hdr, sz);
                    }
                    Thread.Sleep(10);
                }
                midiInStop(hIn); midiInReset(hIn); midiInUnprepareHeader(hIn, hdr, sz);
                Marshal.FreeHGlobal(hdr); Marshal.FreeHGlobal(data);
                if (result == null) throw new Exception("No reply from the MPK for program " + pgm);
                return result;
            }
            finally { midiOutClose(hOut); }
        }
        finally { midiInClose(hIn); }
    }

    // Writes a 254-byte program message (as read) back to program slot pgm.
    public static void Write(int pgm, byte[] msg)
    {
        if (pgm < 0 || pgm > 8) throw new ArgumentException("program 0-8");
        if (msg == null || msg.Length != MsgLen) throw new ArgumentException("message must be 254 bytes");
        var m = (byte[])msg.Clone();
        m[0] = 0xF0; m[1] = 0x47; m[2] = 0x7F; m[3] = 0x49; m[4] = 0x64; m[5] = 0x01; m[6] = 0x76; m[7] = (byte)pgm; m[253] = 0xF7;
        for (int i = 1; i < 253; i++) if (m[i] > 0x7F) throw new ArgumentException("data byte " + i + " out of range");
        int iOut = FindOut();
        if (iOut < 0) throw new Exception("MPK mini 3 not found");
        IntPtr hOut;
        Check(midiOutOpen(out hOut, (uint)iOut, IntPtr.Zero, IntPtr.Zero, 0), "midiOutOpen");
        try { SendSysex(hOut, m); } finally { midiOutClose(hOut); }
    }
}
