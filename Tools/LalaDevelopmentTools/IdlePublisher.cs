using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace Lala.Development
{
    // Same Windows rename semantics as the external pulse publisher. Only the
    // replaceable advertisement has this path. Never overwrite a command.
    internal static class IdlePublisher
    {
        [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
        static extern SafeFileHandle CreateFile(string path, uint access, FileShare share, IntPtr security,
            FileMode mode, uint flags, IntPtr template);
        [DllImport("kernel32.dll", SetLastError=true)]
        static extern bool SetFileInformationByHandle(SafeFileHandle file, int type, IntPtr value, int length);
        internal static void Publish(string target, byte[] bytes)
        {
            string path=Path.GetFullPath(target);
            if (Path.GetFileName(path)!="idle.json" || bytes.Length==0 || bytes.Length>8192)
                throw new InvalidDataException("Unexpected advertisement");
            string source=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            using (var output=File.Open(source,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                output.Write(bytes,0,bytes.Length);
                output.Flush(true);
            }
            // Release exclusive write access before the atomic rename.
            // The only surviving source handle permits read and delete.
            const int FileRenameInfoEx=22;
            const uint Delete=0x10000;
            const int ReplaceIfExists=1, PosixSemantics=2;
            byte[] name=Encoding.Unicode.GetBytes(path);
            int offset=2*IntPtr.Size;
            int length=offset+4+name.Length+2;
            IntPtr buffer=Marshal.AllocHGlobal(length);
            try {
                // FILE_RENAME_INFO flags, aligned RootDirectory, byte count, UTF-16 name.
                Marshal.WriteIntPtr(buffer,IntPtr.Zero);
                Marshal.WriteInt32(buffer,ReplaceIfExists|PosixSemantics);
                Marshal.WriteIntPtr(buffer,IntPtr.Size,IntPtr.Zero);
                Marshal.WriteInt32(buffer,offset,name.Length);
                Marshal.Copy(name,0,IntPtr.Add(buffer,offset+4),name.Length);
                Marshal.WriteInt16(buffer,length-2,0);
                using (var file=CreateFile(source,Delete,FileShare.Read|FileShare.Delete,IntPtr.Zero,FileMode.Open,0,IntPtr.Zero)) {
                    if (file.IsInvalid || !SetFileInformationByHandle(file,FileRenameInfoEx,buffer,length))
                        throw new Win32Exception(Marshal.GetLastWin32Error(),"Idle publication failed");
                }
            } finally { Marshal.FreeHGlobal(buffer); }
        }
    }
}
