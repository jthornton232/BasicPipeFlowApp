using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Grpc.Core;
using Pipeflow.V1;
using BasicPipeFlowApp;
using Microsoft.AspNetCore.Razor.Runtime.TagHelpers;
using Google.Protobuf;

public sealed class ExportGrpcService : ExportService.ExportServiceBase
{
    private readonly IExportService _runner;

    public ExportGrpcService(IExportService runner) => _runner = runner;

    public override async Task<ExportResponse> Export(Pipeflow.V1.ExportRequest request, ServerCallContext context)
    {
        var flow = new BasicPipeFlowApp.FlowResult(new List<double>(request.Flow.Position), new List<double>(request.Flow.Velocity));
        var req = new BasicPipeFlowApp.ExportRequest(flow, request.Path, request.IncludeHeader);

        await using var ms = new MemoryStream();
        await _runner.ExportToStreamAsync(req, ms, context.CancellationToken);
        ms.Position = 0;

        return new ExportResponse
        {
            Data = ByteString.CopyFrom(ms.ToArray())
        };
    }
}
