using PJATK_APBD_Cw7_s32557.DTOs;

namespace PJATK_APBD_Cw7_s32557.Services;

public interface IPcService
{
    Task<List<PcResponseDto>> GetAllAsync();
    Task<PcWithComponentsResponseDto?> GetByIdWithComponentsAsync(int id);
    Task<PcResponseDto> CreateAsync(CreatePcRequestDto request);
    Task<PcResponseDto?> UpdateAsync(int id, UpdatePcRequestDto request);
    Task<bool> DeleteAsync(int id);
}