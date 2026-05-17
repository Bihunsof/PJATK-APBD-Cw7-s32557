using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw7_s32557.Data;
using PJATK_APBD_Cw7_s32557.DTOs;
using PJATK_APBD_Cw7_s32557.Models;

namespace PJATK_APBD_Cw7_s32557.Services;

public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PcResponseDto>> GetAllAsync()
    {
        return await _context.Pcs
            .AsNoTracking()
            .Select(pc => new PcResponseDto(
                pc.Id,
                pc.Name,
                pc.Weight,
                pc.Warranty,
                pc.CreatedAt,
                pc.Stock
            ))
            .ToListAsync();
    }

    public async Task<PcWithComponentsResponseDto?> GetByIdWithComponentsAsync(int id)
    {
        return await _context.Pcs
            .AsNoTracking()
            .Where(pc => pc.Id == id)
            .Select(pc => new PcWithComponentsResponseDto(
                pc.Id,
                pc.Name,
                pc.Weight,
                pc.Warranty,
                pc.CreatedAt,
                pc.Stock,
                pc.PcComponents.Select(pcComponent => new PcComponentResponseDto(
                    pcComponent.Amount,
                    new ComponentResponseDto(
                        pcComponent.Component.Code,
                        pcComponent.Component.Name,
                        pcComponent.Component.Description,
                        new ComponentManufacturerResponseDto(
                            pcComponent.Component.ComponentManufacturer.Id,
                            pcComponent.Component.ComponentManufacturer.Abbreviation,
                            pcComponent.Component.ComponentManufacturer.FullName,
                            pcComponent.Component.ComponentManufacturer.FoundationDate
                        ),
                        new ComponentTypeResponseDto(
                            pcComponent.Component.ComponentType.Id,
                            pcComponent.Component.ComponentType.Abbreviation,
                            pcComponent.Component.ComponentType.Name
                        )
                    )
                )).ToList()
            ))
            .FirstOrDefaultAsync();
    }

    public async Task<PcResponseDto> CreateAsync(CreatePcRequestDto request)
    {
        var pc = new Pc
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        _context.Pcs.Add(pc);
        await _context.SaveChangesAsync();

        return MapToResponseDto(pc);
    }

    public async Task<PcResponseDto?> UpdateAsync(int id, UpdatePcRequestDto request)
    {
        var pc = await _context.Pcs
            .FirstOrDefaultAsync(pc => pc.Id == id);

        if (pc is null)
        {
            return null;
        }

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;

        await _context.SaveChangesAsync();

        return MapToResponseDto(pc);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _context.Pcs
            .FirstOrDefaultAsync(pc => pc.Id == id);

        if (pc is null)
        {
            return false;
        }

        _context.Pcs.Remove(pc);
        await _context.SaveChangesAsync();

        return true;
    }

    private static PcResponseDto MapToResponseDto(Pc pc)
    {
        return new PcResponseDto(
            pc.Id,
            pc.Name,
            pc.Weight,
            pc.Warranty,
            pc.CreatedAt,
            pc.Stock
        );
    }
}