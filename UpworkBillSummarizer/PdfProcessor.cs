using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.IO;

namespace UpworkBillSummarizer
{
    internal class PdfProcessor
    {
        private readonly string outputFolder;
        private readonly List<(string Name, Stream Stream)> inputStreams;
        private readonly int serviceFeePageIndex;
        private readonly int earningsPageIndex;

        public PdfProcessor(
            string outputFolder,
            List<(string Name, Stream Stream)> inputStreams,
            int serviceFeePageIndex,
            int earningsPageIndex)
        {
            this.outputFolder = outputFolder;
            this.inputStreams = inputStreams;
            this.serviceFeePageIndex = serviceFeePageIndex;
            this.earningsPageIndex = earningsPageIndex;
        }

        public void ProcessPdfs()
        {
            PdfDocument earningsDocument = new();
            PdfDocument serviceFeesDocument = new();

            foreach (var (name, stream) in inputStreams)
            {
                using PdfDocument inputDocument = PdfReader.Open(stream, PdfDocumentOpenMode.Import);

                //if (inputDocument.PageCount <= serviceFeePageIndex || inputDocument.PageCount <= earningsPageIndex)
                //    throw new InvalidOperationException($"File '{name}' does not have enough pages.");

                if (inputDocument.PageCount == 3)
                {
                    serviceFeesDocument.AddPage(inputDocument.Pages[serviceFeePageIndex]);
                    earningsDocument.AddPage(inputDocument.Pages[earningsPageIndex]);
                }

                
            }

            string earningsFile = Path.Combine(outputFolder, "EarningsInvoices.pdf");
            string serviceFile = Path.Combine(outputFolder, "ServiceInvoices.pdf");

            earningsDocument.Save(earningsFile);
            serviceFeesDocument.Save(serviceFile);
        }
    }
}
