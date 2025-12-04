using BasicPipeFlowApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp.Services
{
    public sealed class ExportService : IExportService
    {
        public Task ExportAsync(ExportRequest request, CancellationToken ct = default) => Task.Run(() =>
        {
            ct.ThrowIfCancellationRequested();
            var exporter = new ProfileExporter(request.flow.position, request.flow.velocity);
            exporter.exportTextFile(request.path, request.includeHeader);
        }, ct);

        public async Task ExportToStreamAsync(ExportRequest request, Stream destination, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var exporter = new ProfileExporter(request.flow.position, request.flow.velocity);
            using var writer = new StreamWriter(destination, new UTF8Encoding(false), 4096, leaveOpen: true);
            exporter.exportTextWriter(writer, request.includeHeader);
            await writer.FlushAsync().ConfigureAwait(false);
        }
    }
}
