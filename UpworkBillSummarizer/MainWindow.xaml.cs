using Microsoft.Win32;
using System.IO;
using System.IO.Compression;
using System.Windows;
using IOPath = System.IO.Path;
using System.Collections.Generic;

namespace UpworkBillSummarizer
{
    public partial class MainWindow : Window
    {
        private List<(string Name, Stream Stream)> selectedInputStreams = new();
        private string outputFolder;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonGetInputFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDlg = new()
            {
                Filter = "Zip Dateien (*.zip)|*.zip|Alle Dateien (*.*)|*.*"
            };

            bool? result = openFileDlg.ShowDialog();

            if (result == true)
            {
                // Clear previous selections
                selectedInputStreams.Clear();

                // Open ZIP in memory
                using var fs = new FileStream(openFileDlg.FileName, FileMode.Open, FileAccess.Read);
                using var archive = new ZipArchive(fs, ZipArchiveMode.Read);

                foreach (var entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                    {
                        var memoryStream = new MemoryStream();
                        using var entryStream = entry.Open();
                        entryStream.CopyTo(memoryStream);
                        memoryStream.Position = 0; // reset position
                        selectedInputStreams.Add((entry.FullName, memoryStream));
                    }
                }

                txtBlockSourceFile.Text = $"{selectedInputStreams.Count} PDF-Dateien geladen.";
                ValidateSubmitButton();
            }
        }

        private void ButtonGetOutputfile_Click(object sender, RoutedEventArgs e)
        {
            var folderDialog = new OpenFolderDialog
            {
                // Set options here
            };

            if (folderDialog.ShowDialog() == true)
            {
                outputFolder = folderDialog.FolderName;
                txtBlockDestinationFolder.Text = folderDialog.FolderName;
            }

            ValidateSubmitButton();
        }

        private void ButtonSubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int earningsPageIndex = 1;
                int serviceFeePageIndex = 2;

                PdfProcessor processor = new PdfProcessor(
                    outputFolder,
                    selectedInputStreams,
                    serviceFeePageIndex,
                    earningsPageIndex);

                processor.ProcessPdfs();

                MessageBox.Show("PDFs processed successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ValidateSubmitButton()
        {
            btnSubmit.IsEnabled =
                selectedInputStreams != null && selectedInputStreams.Count > 0 &&
                !string.IsNullOrEmpty(outputFolder);
        }
    }
}
