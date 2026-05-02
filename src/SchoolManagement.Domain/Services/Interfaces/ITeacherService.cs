using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Entities.Teacher;

namespace SchoolManagement.Domain.Services.Interfaces;

public interface ITeacherService
{
    Task<IEnumerable<Mark>> GetMarksByClassAsync(int classId, int subjectId, string examName);
    Task<IEnumerable<Mark>> GetMarksByStudentAsync(int studentId);
    Task<Mark> EnterMarkAsync(Mark mark);
    Task UpdateMarkAsync(Mark mark);

    Task<IEnumerable<Assignment>> GetAssignmentsAsync(int classId, int? subjectId = null);
    Task<Assignment> CreateAssignmentAsync(Assignment assignment);
    Task DeleteAssignmentAsync(int id);

    Task<IEnumerable<Homework>> GetHomeworkAsync(int classId, int? subjectId = null);
    Task<Homework> CreateHomeworkAsync(Homework homework);
    Task DeleteHomeworkAsync(int id);

    Task<IEnumerable<StudyMaterial>> GetStudyMaterialsAsync(int? classId = null, int? subjectId = null);
    Task<StudyMaterial> CreateStudyMaterialAsync(StudyMaterial material);
    Task DeleteStudyMaterialAsync(int id);
}
