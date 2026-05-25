using APBD_Cw4_s30587.DTOs;
using APBD_Cw4_s30587.Models;

namespace APBD_Cw4_s30587.Services;

public interface IPCService
{
    Task<IEnumerable<GetPcDTO>> GetAllAsync(CancellationToken cancellationToken);
    Task<SinglePcDTO> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<GetPcDTO> CreateAsync(ModifyPcDTO pc, CancellationToken cancellationToken);
    Task UpdateAsync(int id, ModifyPcDTO pc, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}