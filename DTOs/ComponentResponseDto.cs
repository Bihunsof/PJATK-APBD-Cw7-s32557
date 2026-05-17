namespace PJATK_APBD_Cw7_s32557.DTOs;

public record ComponentResponseDto(
    string Code,
    string Name,
    string Description,
    ComponentManufacturerResponseDto Manufacturer,
    ComponentTypeResponseDto Type
);