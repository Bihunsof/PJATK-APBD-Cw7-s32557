namespace PJATK_APBD_Cw7_s32557.DTOs;

public record PcResponseDto(
    int Id,
    string Name,
    double Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock
);