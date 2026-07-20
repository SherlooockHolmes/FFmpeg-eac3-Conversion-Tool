using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace FFmpeg_eac3_Conversion_Tool
{
    public partial class MainWindow : Window
    {
        public static Class_GlobalVariables GlobalVariables { get; set; } = new Class_GlobalVariables { eac3FileName = string.Empty, FinalCode = string.Empty };
        public MainWindow()
        {
            InitializeComponent();
        }
        private void ButtonOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Select Dolby or DTS file to decode.";
            openFileDialog.Filter = "Dolby Digital or Dolby Digital Plus or Dolby TrueHD or Dolby Atmos or DTS or DTS-HD|*.ac3; *.eac3; *.thd; *.atmos; *.dts; *.dtshd|All Files|*.*";
            openFileDialog.FilterIndex = 1;
            openFileDialog.Multiselect = false;
            openFileDialog.RestoreDirectory = true;
            if (openFileDialog.ShowDialog() == true)
            {
                GlobalVariables.eac3FileName = openFileDialog.FileName;
                UpdateFinalCode();
            }
        }
        private void TextBoxFileName_PreviewDragOver(object sender, DragEventArgs e)
        {
            e.Handled = true;
        }
        private void TextBoxFileName_Drop(object sender, DragEventArgs e)
        {
            e.Handled = true;
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                GlobalVariables.eac3FileName = files[0];
                UpdateFinalCode();
            }
        }
        private void ComboBoxes_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (!(ComboBoxNumberOfChannels == null || ComboBoxBitDepth == null))
            {
                UpdateFinalCode();
            }
        }
        private void ButtonRunConversion_Click(object sender, RoutedEventArgs e)
        {
            RunFFmpeg();
        }
        private void UpdateFinalCode()
        {
            string eac3FileName = !string.IsNullOrEmpty(GlobalVariables.eac3FileName) ? Path.GetFileName(GlobalVariables.eac3FileName) : "[SOURCE_FILE]";
            string eac3FileNameWithoutExtension = !string.IsNullOrEmpty(GlobalVariables.eac3FileName) ? Path.GetFileNameWithoutExtension(GlobalVariables.eac3FileName) : "[SOURCE_FILE]";
            string eac3FileNamePathOnly = !string.IsNullOrEmpty(GlobalVariables.eac3FileName) ? Path.GetDirectoryName(GlobalVariables.eac3FileName) : "[SOURCE_FILE]";
            string eac3FileNameWithPath = !string.Equals(eac3FileName, "[SOURCE_FILE]") ? Path.Combine(eac3FileNamePathOnly, eac3FileName) : "[SOURCE_FILE]";
            string eac3FileNameWithoutExtensioWithPath = !string.Equals(eac3FileNameWithoutExtension, "[SOURCE_FILE]") ? Path.Combine(eac3FileNamePathOnly, eac3FileNameWithoutExtension) : "[SOURCE_FILE]";

            string channels = (ComboBoxNumberOfChannels.SelectedIndex == 0) ? "6" : "8";
            string layout = $"{(char)34}channelsplit=channel_layout={(decimal.Parse(channels) - 0.9m).ToString().Replace('/', '.')}[FL][FR][C][LFE]{((channels == "8") ? "[SSL][SSR]" : string.Empty)}[SL][SR]{(char)34}";
            string codec = $"pcm_s{(ComboBoxBitDepth.SelectedItem as System.Windows.Controls.ComboBoxItem).Content.ToString().Substring(0, 2)}le";

            GlobalVariables.FinalCode = $"ffmpeg -i {(char)34}{eac3FileNameWithPath}{(char)34} -filter_complex {layout}";

            for (int i = 0; i <= 7; i++)
            {
                if ((i == 4 || i == 5) && int.Parse(channels) == 6) continue;
                string[] mappings = { "FL", "FR", "C", "LFE", "SSL", "SSR", "SL", "SR" };
                GlobalVariables.FinalCode = GlobalVariables.FinalCode + $" -map {(char)34}[{mappings[i]}]{(char)34} -c:a {codec} {(char)34}{eac3FileNameWithoutExtensioWithPath}_{mappings[i]}.wav{(char)34}";
            }
        }
        private void RunFFmpeg()
        {
            if (!File.Exists("ffmpeg.exe"))
            {
                MessageBox.Show("FFmpeg does not exist near me!", "FFmpeg missing.", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string batchContent = $@"
@echo off
:: Set the FFmpeg command
set {(char)34}ffmpegCommand={GlobalVariables.FinalCode}{(char)34}

:: Display the FFmpeg command
echo %ffmpegCommand%
echo.

:: Execute the FFmpeg command
%ffmpegCommand%

:: Wait for user to press a key
echo.
echo Press any key to close this window...
pause >nul
";

            string batchFilePath = Path.Combine(Path.GetTempPath(), "run_ffmpeg_script.bat");
            File.WriteAllText(batchFilePath, batchContent);

            Process process = new Process();
            process.StartInfo.FileName = batchFilePath;
            process.Start();
            process.WaitForExit();
            File.Delete(batchFilePath);
        }
    }
}
