using APBD_Cw4_s30587.DTOs;
using APBD_Cw4_s30587.Exceptions;
using APBD_Cw4_s30587.Infrastructure;
using APBD_Cw4_s30587.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD_Cw4_s30587.Services;

public class PCService(DataBaseContext ctx) : IPCService
{
    public async Task<IEnumerable<GetPcDTO>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await ctx.PCs.Select(pc => new GetPcDTO(
            pc.Id,
            pc.Name,
            pc.Warranty,
            pc.CreatedAt,
            pc.Stock,
            pc.Weight
        )).ToListAsync(cancellationToken);
    }

    public async Task<SinglePcDTO> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var result = ctx.PCs.Where(pc => pc.Id == id).Select(pc =>
                new SinglePcDTO(pc.Id, pc.Name, pc.Warranty, pc.CreatedAt, pc.Stock, pc.Weight,
                    new List<GetComponentDTO>()))
            .FirstOrDefaultAsync(cancellationToken).Result;
        if (result != null)
        {
            await ctx.PCComponents.Where(pcc => pcc.PCId == id).Select(n =>
                new GetComponentDTO(
                    n.Component.Name, n.Component.Description, n.Component.Code, n.Amount,
                    new GetManufacturerDTO(n.Component.ComponentManufacturer.Id,
                        n.Component.ComponentManufacturer.Abbreviation,
                        n.Component.ComponentManufacturer.FullName, n.Component.ComponentManufacturer.FoundationDate),
                    new GetTypeDTO(n.Component.ComponentType.Id, n.Component.ComponentType.Abbreviation,
                        n.Component.ComponentType.Name)
                )).ForEachAsync(n => result.Components.Add(n));
            return result;
        }
        else
        {
            throw new NotFoundException($"PC with with id {id} not found");
        }
    }

    public async Task<GetPcDTO> CreateAsync(ModifyPcDTO pcRequest, CancellationToken cancellationToken)
    {
        if (ctx.PCs.Any(pc => pc.Name == pcRequest.name))
        {
            throw new ConflictException($"PC with name {pcRequest.name} is already created");
        }

        PC pc = new PC
        {
            Name = pcRequest.name,
            Warranty = pcRequest.warranty,
            CreatedAt = pcRequest.createdAt,
            Stock = pcRequest.stock,
            Weight = pcRequest.weight,
        };
        ctx.PCs.Add(pc);
        await ctx.SaveChangesAsync(cancellationToken);
        return new GetPcDTO(pc.Id, pc.Name, pc.Warranty, pc.CreatedAt, pc.Stock, pc.Weight);
    }

    public async Task UpdateAsync(int id, ModifyPcDTO request, CancellationToken cancellationToken)
    {
        int affectedRows = await ctx.PCs
            .Where(p => p.Id == id)
            .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.Name, p => request.name)
                    .SetProperty(p => p.Weight, p => request.weight)
                    .SetProperty(p => p.Warranty, p => request.warranty)
                    .SetProperty(p => p.Stock, p => request.stock)
                    .SetProperty(p => p.CreatedAt, p => request.createdAt),
                cancellationToken);

        if (affectedRows == 0)
            throw new NotFoundException($"PC with id {id} not found");
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var pc = await ctx.PCs
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (pc == null)
            throw new NotFoundException($"PC with id {id} not found");

        ctx.PCs.Remove(pc);
        await ctx.SaveChangesAsync(cancellationToken);
    }
}