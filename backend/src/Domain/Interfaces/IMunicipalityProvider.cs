using iDez.Domain.DTOs;

namespace iDez.Domain.Interfaces;

public interface IMunicipalityProvider
{
    Task<IEnumerable<MunicipalityDto>> GetByStateAsync(string uf, CancellationToken cancellationToken = default);
}
