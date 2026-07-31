namespace EmployeeMan.Application.Mappings
{
    public class EmployeeMappingProfile : Profile
    {
        public EmployeeMappingProfile()
        {
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.DepartmentName,
                    opt => opt.MapFrom(src =>
                        src.DepartmentNav != null ? src.DepartmentNav.Name : string.Empty))
                .ForMember(dest => dest.ProfileBio,
                    opt => opt.MapFrom(src =>
                        src.Profile != null ? src.Profile.Bio : null))
                .ForMember(dest => dest.ProjectNames, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.ProjectNames = src.Projects != null
                        ? src.Projects.Select(p => p.Name).ToList()
                        : new List<string>();
                });
        }
    }
}