using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace FFBatch
{
    public static class ProcessExtensions
    {
        public static IEnumerable<Process> GetChildProcesses(this Process process)
        {
            List<Process> children = new List<Process>();
            ManagementObjectSearcher mos = new ManagementObjectSearcher(String.Format("Select * From Win32_Process Where ParentProcessID={0}", process.Id));

            foreach (ManagementObject mo in mos.Get())
            {
                try { children.Add(Process.GetProcessById(Convert.ToInt32(mo["ProcessID"]))); } catch { }
            }

            return children;
        }

        private const uint PROCESS_SUSPEND_RESUME = 0x0800;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr handle);

        [DllImport("ntdll.dll")]
        private static extern int NtSuspendProcess(IntPtr handle);

        [DllImport("ntdll.dll")]
        private static extern int NtResumeProcess(IntPtr handle);

        public static bool Suspend(this Process process) => Call(process, NtSuspendProcess);
        public static bool Resume(this Process process) => Call(process, NtResumeProcess);

        private static bool Call(Process process, Func<IntPtr, int> action)
        {
            IntPtr h = OpenProcess(PROCESS_SUSPEND_RESUME, false, process.Id);
            if (h == IntPtr.Zero) return false;
            try { return action(h) >= 0; }   // NTSTATUS >= 0 = éxito
            finally { CloseHandle(h); }
        }
    }
}