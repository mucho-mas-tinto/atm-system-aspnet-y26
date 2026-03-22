using SourceKit.Generators.Builder.Annotations;

namespace ATM.System.Application.Abstractions.Persistence.Queries;

[GenerateBuilder]
public partial record SessionQuery(IReadOnlyCollection<Guid> Ids);