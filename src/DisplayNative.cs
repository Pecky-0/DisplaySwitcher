using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
public class DisplayNative {
 [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)] public struct Device {
 public int cb; [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string name;
 [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string description;
 public int flags; [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string id;
 [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string key;
 }
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] public struct Mode {
 [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string device;
 public short spec,driver,size,extra; public int fields;
 public int x,y,orientation,fixedOutput;
 public short color,duplex,yResolution,ttOption,collate;
 [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string form;
 public short logPixels; public int bits,width,height,flags,frequency;
 public int icmMethod,icmIntent,media,dither,reserved1,reserved2,panningWidth,panningHeight;
 }
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern bool EnumDisplayDevices(string name,int index,ref Device d,int flags);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern bool EnumDisplaySettings(string name,int index,ref Mode m);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int ChangeDisplaySettingsEx(string name,ref Mode m,IntPtr hwnd,int flags,IntPtr param);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int ChangeDisplaySettingsEx(string name,IntPtr m,IntPtr hwnd,int flags,IntPtr param);
 public static Device[] Devices(){var a=new List<Device>();for(int i=0;;i++){var d=new Device();d.cb=Marshal.SizeOf(d);if(!EnumDisplayDevices(null,i,ref d,0))break;if((d.flags&1)!=0&&(d.flags&8)==0)a.Add(d);}return a.ToArray();}
 public static string Monitor(string name){var d=new Device();d.cb=Marshal.SizeOf(d);return EnumDisplayDevices(name,0,ref d,0)?d.description+" "+d.id:name;}
 public static Mode Current(string name){var m=new Mode();m.size=(short)Marshal.SizeOf(m);if(!EnumDisplaySettings(name,-1,ref m))throw new Exception("Cannot read "+name);return m;}
 public static Mode[] Modes(string name){var a=new List<Mode>();for(int i=0;;i++){var m=new Mode();m.size=(short)Marshal.SizeOf(m);if(!EnumDisplaySettings(name,i,ref m))break;a.Add(m);}return a.ToArray();}
 public static int Test(string n,Mode m){return ChangeDisplaySettingsEx(n,ref m,IntPtr.Zero,2,IntPtr.Zero);}
 public static int Stage(string n,Mode m){return ChangeDisplaySettingsEx(n,ref m,IntPtr.Zero,0x10000001,IntPtr.Zero);}
 public static int Apply(){return ChangeDisplaySettingsEx(null,IntPtr.Zero,IntPtr.Zero,0,IntPtr.Zero);}
}
