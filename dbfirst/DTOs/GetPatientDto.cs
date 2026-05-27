namespace dbfirst.DTOs;

public class GetPatientDto
{
    public string Pesel { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Sex { get; set; } = string.Empty;
    public IEnumerable<GetAdmissionDto> Admissions { get; set; } = [];
    public IEnumerable<GetBedAssignmentDto> BedAssignments { get; set; } = [];
}

public class GetAdmissionDto
{
    public int Id { get; set; }
    public DateTime AdmissionDate { get; set; }
    public DateTime? DischargeDate { get; set; }
    public GetWardDto Ward { get; set; } = null!;
}

public class GetBedAssignmentDto
{
    public int Id { get; set; }
    public DateTime From { get; set; }
    public DateTime? To { get; set; }
    public GetBedDto Bed { get; set; } = null!;
}

public class GetBedDto
{
    public int Id { get; set; }
    public GetBedTypeDto BedType { get; set; } = null!;
    public GetRoomDto Room { get; set; } = null!;
}

public class GetBedTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class GetRoomDto
{
    public string Id { get; set; } = string.Empty;
    public bool HasTv { get; set; }
    public GetWardDto Ward { get; set; } = null!;
}

public class GetWardDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}