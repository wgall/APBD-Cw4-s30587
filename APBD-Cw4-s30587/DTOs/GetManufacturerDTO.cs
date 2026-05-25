namespace APBD_Cw4_s30587.DTOs;

public record GetManufacturerDTO(
    int id,
    string abbreviation,
    string fullName,
    DateTime foundationDate);