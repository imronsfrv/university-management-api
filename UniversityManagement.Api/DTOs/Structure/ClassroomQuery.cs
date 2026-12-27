using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Structure;

public class ClassroomQuery : PageRequest
{
    public int? BuildingId { get; set; }
    public int? ClassroomTypeId { get; set; }
    public short? Floor { get; set; }
    public short? MinCapacity { get; set; }
}
