namespace APBD_Cw4_s30587.DTOs;

public record GetComponentDTO(
    string Name,
    string Description,
    string code,
    int stock,
    GetManufacturerDTO manufacturer,
    GetTypeDTO type
);