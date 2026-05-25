namespace APBD_Cw4_s30587.DTOs;

public record ModifyPcDTO(
    string name,
    float weight,
    int warranty,
    DateTime createdAt,
    int stock
);