using Mapster;

namespace Application.Common.Mappings;

public abstract class BaseMappingProfile : IRegister
{
    public abstract void Register(TypeAdapterConfig config);
}