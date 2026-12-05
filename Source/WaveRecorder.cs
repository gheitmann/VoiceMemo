using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace VoiceMemo
{
    internal sealed class WaveRecorder
    {
        private const string Alias = "voicememo";
        private bool recording;

        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(string command, StringBuilder returnValue,
            int returnLength, IntPtr callback);

        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern bool mciGetErrorString(int errorCode, StringBuilder errorText, int errorTextSize);

        internal bool IsRecording
        {
            get { return recording; }
        }

        internal bool Start(out string error)
        {
            error = string.Empty;
            Close();
            int result = mciSendString("open new type waveaudio alias " + Alias, null, 0, IntPtr.Zero);
            if (result != 0)
            {
                error = ErrorText(result);
                return false;
            }
            result = mciSendString("record " + Alias, null, 0, IntPtr.Zero);
            if (result != 0)
            {
                error = ErrorText(result);
                Close();
                return false;
            }
            recording = true;
            return true;
        }

        internal bool Stop(string file, out string error)
        {
            error = string.Empty;
            if (!recording)
            {
                return false;
            }

            int result = mciSendString("stop " + Alias, null, 0, IntPtr.Zero);
            if (result == 0)
            {
                result = mciSendString("save " + Alias + " \"" + file + "\"", null, 0, IntPtr.Zero);
            }
            if (result != 0)
            {
                error = ErrorText(result);
            }

            Close();
            return result == 0 && File.Exists(file);
        }

        internal void Close()
        {
            mciSendString("stop " + Alias, null, 0, IntPtr.Zero);
            mciSendString("close " + Alias, null, 0, IntPtr.Zero);
            recording = false;
        }

        private static string ErrorText(int code)
        {
            StringBuilder text = new StringBuilder(256);
            if (mciGetErrorString(code, text, text.Capacity))
            {
                return text.ToString();
            }
            return "MCI error " + code;
        }
    }
}
