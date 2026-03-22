using SourceKit.Generators.Builder.Annotations;

namespace ATM.System.Application.Abstractions.Persistence.Queries;

[GenerateBuilder]
public partial record OperationQuery(
    IReadOnlyCollection<string> AccountNumbers,
    int PageSize,
    long? Cursor = null);