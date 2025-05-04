namespace ObjectSimulator.Domain.Dtos;

public class ClassListDto(List<ClassBasicInfoDto> classes)
{
    public List<ClassBasicInfoDto> Classes { get; set; } = classes;
}
