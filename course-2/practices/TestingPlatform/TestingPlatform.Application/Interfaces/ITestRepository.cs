using TestingPlatform.Application.DTOs;

namespace TestingPlatform.Application.Interfaces;

public interface ITestRepository
{
    Task<IEnumerable<TestDTO>> GetAllAsync(bool? IsPublic, List<int> groupsIds, List<int> studentIds);
    Task<TestDTO> GetByIdAsync(int id);
    Task<TestDTO> GetForStudentByIdAsync(int id, int studentId);
    Task<int> CreateAsync(TestDTO testDto);
    Task UpdateAsync(TestDTO testDto);
    Task DeleteAsync(int id);
}
