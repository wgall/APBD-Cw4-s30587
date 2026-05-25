namespace APBD_Cw4_s30587.DTOs;

public record SinglePcDTO(
    int Id,
    string Name,
    int Warranty,
    DateTime CreatedAt,
    int Stock,
    float Weight,
    List<GetComponentDTO> Components);