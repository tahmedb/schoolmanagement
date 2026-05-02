using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Data;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Domain.Services;

public class TeacherService : ITeacherService
{
    private readonly AppDbContext _context;

    public TeacherService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Mark>> GetMarksByClassAsync(int classId, int subjectId, string examName)
    {
        return await _context.Marks
            .Include(m => m.Student).ThenInclude(s => s.User)
            .Include(m => m.Subject)
            .Where(m => m.Student.ClassId == classId && m.SubjectId == subjectId && m.ExamName == examName && !m.IsDeleted)
            .OrderBy(m => m.Student.User.FullName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Mark>> GetMarksByStudentAsync(int studentId)
    {
        return await _context.Marks
            .Include(m => m.Subject)
            .Where(m => m.StudentId == studentId && !m.IsDeleted)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
    }

    public async Task<Mark> EnterMarkAsync(Mark mark)
    {
        mark.CreatedAt = DateTime.UtcNow;
        _context.Marks.Add(mark);
        await _context.SaveChangesAsync();
        return mark;
    }

    public async Task UpdateMarkAsync(Mark mark)
    {
        mark.UpdatedAt = DateTime.UtcNow;
        _context.Marks.Update(mark);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Assignment>> GetAssignmentsAsync(int classId, int? subjectId = null)
    {
        var query = _context.Assignments
            .Include(a => a.Class)
            .Include(a => a.Subject)
            .Include(a => a.PostedBy)
            .Where(a => a.ClassId == classId && !a.IsDeleted);

        if (subjectId.HasValue)
            query = query.Where(a => a.SubjectId == subjectId.Value);

        return await query.OrderByDescending(a => a.DueDate).ToListAsync();
    }

    public async Task<Assignment> CreateAssignmentAsync(Assignment assignment)
    {
        assignment.CreatedAt = DateTime.UtcNow;
        _context.Assignments.Add(assignment);
        await _context.SaveChangesAsync();
        return assignment;
    }

    public async Task DeleteAssignmentAsync(int id)
    {
        var assignment = await _context.Assignments.FindAsync(id);
        if (assignment != null)
        {
            assignment.IsDeleted = true;
            assignment.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Homework>> GetHomeworkAsync(int classId, int? subjectId = null)
    {
        var query = _context.Homeworks
            .Include(h => h.Class)
            .Include(h => h.Subject)
            .Include(h => h.PostedBy)
            .Where(h => h.ClassId == classId && !h.IsDeleted);

        if (subjectId.HasValue)
            query = query.Where(h => h.SubjectId == subjectId.Value);

        return await query.OrderByDescending(h => h.DueDate).ToListAsync();
    }

    public async Task<Homework> CreateHomeworkAsync(Homework homework)
    {
        homework.CreatedAt = DateTime.UtcNow;
        _context.Homeworks.Add(homework);
        await _context.SaveChangesAsync();
        return homework;
    }

    public async Task DeleteHomeworkAsync(int id)
    {
        var homework = await _context.Homeworks.FindAsync(id);
        if (homework != null)
        {
            homework.IsDeleted = true;
            homework.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<StudyMaterial>> GetStudyMaterialsAsync(int? classId = null, int? subjectId = null)
    {
        var query = _context.StudyMaterials
            .Include(s => s.Class)
            .Include(s => s.Subject)
            .Include(s => s.PostedBy)
            .Where(s => !s.IsDeleted);

        if (classId.HasValue)
            query = query.Where(s => s.ClassId == classId.Value);
        if (subjectId.HasValue)
            query = query.Where(s => s.SubjectId == subjectId.Value);

        return await query.OrderByDescending(s => s.CreatedAt).ToListAsync();
    }

    public async Task<StudyMaterial> CreateStudyMaterialAsync(StudyMaterial material)
    {
        material.CreatedAt = DateTime.UtcNow;
        _context.StudyMaterials.Add(material);
        await _context.SaveChangesAsync();
        return material;
    }

    public async Task DeleteStudyMaterialAsync(int id)
    {
        var material = await _context.StudyMaterials.FindAsync(id);
        if (material != null)
        {
            material.IsDeleted = true;
            material.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}
