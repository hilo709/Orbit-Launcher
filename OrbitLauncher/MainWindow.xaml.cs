using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
namespace OrbitLauncher;
public partial class MainWindow : Window
{
 [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Auto)] private class MEMORYSTATUSEX { public uint dwLength=(uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX)); public uint dwMemoryLoad; public ulong ullTotalPhys,ullAvailPhys,ullTotalPageFile,ullAvailPageFile,ullTotalVirtual,ullAvailVirtual,ullAvailExtendedVirtual; }
 [StructLayout(LayoutKind.Sequential)] private struct FILETIME { public uint Low,High; }
 [DllImport("kernel32.dll",SetLastError=true)] private static extern bool GlobalMemoryStatusEx([In,Out] MEMORYSTATUSEX s);
 [DllImport("kernel32.dll",SetLastError=true)] private static extern bool GetSystemTimes(out FILETIME idle,out FILETIME kernel,out FILETIME user);
 private ulong lastIdle,lastKernel,lastUser; private readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromSeconds(1)}; private readonly List<(string Name,string Path)> apps=new();
 public MainWindow(){InitializeComponent();LoadApps();SystemInfo.Text=$"{Environment.OSVersion} • {Environment.ProcessorCount} logical processors • {Environment.MachineName}";timer.Tick+=(_,_)=>RefreshStats();timer.Start();RefreshStats();}
 private static ulong ToU(FILETIME f)=>((ulong)f.High<<32)|f.Low;
 private void RefreshStats(){var m=new MEMORYSTATUSEX();if(GlobalMemoryStatusEx(m)){RamValue.Text=$"{m.dwMemoryLoad}%";RamDetail.Text=$"{(m.ullTotalPhys-m.ullAvailPhys)/1073741824d:F1} GB used of {m.ullTotalPhys/1073741824d:F1} GB";}if(GetSystemTimes(out var i,out var k,out var u)){ulong ii=ToU(i),kk=ToU(k),uu=ToU(u);if(lastKernel!=0){ulong total=(kk-lastKernel)+(uu-lastUser),busy=total-(ii-lastIdle);CpuValue.Text=total==0?"0%":$"{Math.Clamp((int)(100d*busy/total),0,100)}%";}lastIdle=ii;lastKernel=kk;lastUser=uu;}var d=DriveInfo.GetDrives().FirstOrDefault(x=>x.IsReady&&x.Name.StartsWith(Path.GetPathRoot(Environment.SystemDirectory)!,StringComparison.OrdinalIgnoreCase));if(d!=null){DiskValue.Text=$"{100d*(d.TotalSize-d.AvailableFreeSpace)/d.TotalSize:F0}%";DiskDetail.Text=$"{(d.TotalSize-d.AvailableFreeSpace)/1073741824d:F0} GB used";}}
 private void Show(string p){PageTitle.Text=p;OverviewPanel.Visibility=p=="Overview"?Visibility.Visible:Visibility.Collapsed;LibraryPanel.Visibility=p=="App Library"?Visibility.Visible:Visibility.Collapsed;AppearancePanel.Visibility=p=="Appearance"?Visibility.Visible:Visibility.Collapsed;PerformancePanel.Visibility=p=="Performance"?Visibility.Visible:Visibility.Collapsed;SettingsPanel.Visibility=p=="Settings"?Visibility.Visible:Visibility.Collapsed;}
 private void Overview_Click(object s,RoutedEventArgs e)=>Show("Overview"); private void Library_Click(object s,RoutedEventArgs e)=>Show("App Library"); private void Appearance_Click(object s,RoutedEventArgs e)=>Show("Appearance"); private void Performance_Click(object s,RoutedEventArgs e)=>Show("Performance"); private void Settings_Click(object s,RoutedEventArgs e)=>Show("Settings");
 private void Launch_Click(object s,RoutedEventArgs e){if(s is Button b&&b.Tag is string t)TryLaunch(t);} private void TryLaunch(string p){try{Process.Start(new ProcessStartInfo(p){UseShellExecute=true});}catch(Exception ex){MessageBox.Show(ex.Message,"Orbit Launcher",MessageBoxButton.OK,MessageBoxImage.Warning);}}
 private void LoadApps(){foreach(var root in new[]{Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),Environment.GetFolderPath(Environment.SpecialFolder.StartMenu)})if(Directory.Exists(root))foreach(var f in Directory.EnumerateFiles(root,"*.lnk",SearchOption.AllDirectories))apps.Add((Path.GetFileNameWithoutExtension(f),f));apps.Sort((a,b)=>StringComparer.OrdinalIgnoreCase.Compare(a.Name,b.Name));UpdateApps("");}
 private void UpdateApps(string q)=>AppsList.ItemsSource=apps.Where(a=>a.Name.Contains(q,StringComparison.OrdinalIgnoreCase)).Select(a=>a.Name).Distinct().Take(350).ToList(); private void SearchBox_TextChanged(object s,TextChangedEventArgs e)=>UpdateApps(SearchBox.Text);
 private void AppsList_MouseDoubleClick(object s,MouseButtonEventArgs e){if(AppsList.SelectedItem is string n){var a=apps.FirstOrDefault(x=>x.Name==n);if(a.Path!=null)TryLaunch(a.Path);}}
 private void Theme_Click(object s,RoutedEventArgs e){if(s is Button b&&b.Tag is string t)ThemeStatus.Text=$"Selected visual preset: {t}";}
 private void Opacity_ValueChanged(object s,RoutedPropertyChangedEventArgs<double> e){if(IsInitialized)Opacity=e.NewValue;}
 private void Storage_Click(object s,RoutedEventArgs e)=>TryLaunch("ms-settings:storagesense"); private void Startup_Click(object s,RoutedEventArgs e)=>TryLaunch("ms-settings:startupapps");
}
