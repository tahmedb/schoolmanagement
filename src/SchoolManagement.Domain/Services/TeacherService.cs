using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Data;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Admin;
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

    public async Task<Assignment> UpdateAssignmentAsync(Assignment assignment)
    {
        assignment.UpdatedAt = DateTime.UtcNow;
        _context.Assignments.Update(assignment);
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

    public async Task<Homework> UpdateHomeworkAsync(Homework homework)
    {
        homework.UpdatedAt = DateTime.UtcNow;
        _context.Homeworks.Update(homework);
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

    public async Task<StudyMaterial> UpdateStudyMaterialAsync(StudyMaterial material)
    {
        material.UpdatedAt = DateTime.UtcNow;
        _context.StudyMaterials.Update(material);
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

    public async Task<IEnumerable<Book>> GetBooksAsync(int schoolId)
    {
        return await _context.Books
            .Where(b => b.SchoolId == schoolId && !b.IsDeleted && b.IsActive)
            .OrderBy(b => b.Title)
            .ToListAsync();
    }

    public async Task<Book> CreateBookAsync(Book book)
    {
        book.CreatedAt = DateTime.UtcNow;
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<Book> UpdateBookAsync(Book book)
    {
        book.UpdatedAt = DateTime.UtcNow;
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task DeleteBookAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book != null)
        {
            book.IsDeleted = true;
            book.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Holiday>> GetHolidaysAsync(int schoolId)
    {
        return await _context.Holidays
            .Where(h => h.SchoolId == schoolId && !h.IsDeleted)
            .OrderBy(h => h.Date)
            .ToListAsync();
    }

    public async Task<Library?> GetLibraryAsync(int schoolId)
    {
        return await _context.Libraries
            .FirstOrDefaultAsync(l => l.SchoolId == schoolId && !l.IsDeleted);
    }

    public async Task<Library> SaveLibraryAsync(Library library)
    {
        var existing = await _context.Libraries
            .FirstOrDefaultAsync(l => l.SchoolId == library.SchoolId && !l.IsDeleted);
        if (existing != null)
        {
            existing.LibraryName = library.LibraryName;
            existing.LibrarianName = library.LibrarianName;
            existing.ContactPhone = library.ContactPhone;
            existing.Location = library.Location;
            existing.OpenTime = library.OpenTime;
            existing.CloseTime = library.CloseTime;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            library.CreatedAt = DateTime.UtcNow;
            _context.Libraries.Add(library);
        }
        await _context.SaveChangesAsync();
        return existing ?? library;
    }

    public async Task<IEnumerable<Question>> GetQuestionsAsync(int? subjectId = null)
    {
        var query = _context.Questions
            .Include(q => q.Student).ThenInclude(s => s.User)
            .Include(q => q.Subject)
            .Where(q => !q.IsDeleted);

        if (subjectId.HasValue)
            query = query.Where(q => q.SubjectId == subjectId.Value);

        return await query.OrderByDescending(q => q.CreatedAt).ToListAsync();
    }

    public async Task<Question> AnswerQuestionAsync(int questionId, string answer, int answeredByUserId)
    {
        var question = await _context.Questions.FindAsync(questionId)
            ?? throw new KeyNotFoundException($"Question with id {questionId} not found.");
        question.AnswerText = answer;
        question.AnsweredByUserId = answeredByUserId;
        question.AnsweredAt = DateTime.UtcNow;
        question.IsAnswered = true;
        question.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return question;
    }

    public async Task<IEnumerable<SchoolDressKit>> GetSchoolDressKitsAsync(int schoolId)
    {
        return await _context.SchoolDressKits
            .Where(k => k.SchoolId == schoolId && !k.IsDeleted)
            .OrderBy(k => k.KitName)
            .ToListAsync();
    }

    public async Task<SchoolDressKit> CreateSchoolDressKitAsync(SchoolDressKit kit)
    {
        kit.CreatedAt = DateTime.UtcNow;
        _context.SchoolDressKits.Add(kit);
        await _context.SaveChangesAsync();
        return kit;
    }

    public async Task<SchoolDressKit> UpdateSchoolDressKitAsync(SchoolDressKit kit)
    {
        kit.UpdatedAt = DateTime.UtcNow;
        _context.SchoolDressKits.Update(kit);
        await _context.SaveChangesAsync();
        return kit;
    }

    public async Task DeleteSchoolDressKitAsync(int id)
    {
        var kit = await _context.SchoolDressKits.FindAsync(id);
        if (kit != null)
        {
            kit.IsDeleted = true;
            kit.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<TutorialNote>> GetTutorialNotesAsync(int? classId = null, int? subjectId = null)
    {
        var query = _context.TutorialNotes
            .Include(n => n.Class)
            .Include(n => n.Subject)
            .Include(n => n.PostedBy)
            .Where(n => !n.IsDeleted);

        if (classId.HasValue)
            query = query.Where(n => n.ClassId == classId.Value);
        if (subjectId.HasValue)
            query = query.Where(n => n.SubjectId == subjectId.Value);

        return await query.OrderByDescending(n => n.CreatedAt).ToListAsync();
    }

    public async Task<TutorialNote> CreateTutorialNoteAsync(TutorialNote note)
    {
        note.CreatedAt = DateTime.UtcNow;
        _context.TutorialNotes.Add(note);
        await _context.SaveChangesAsync();
        return note;
    }

    public async Task<TutorialNote> UpdateTutorialNoteAsync(TutorialNote note)
    {
        note.UpdatedAt = DateTime.UtcNow;
        _context.TutorialNotes.Update(note);
        await _context.SaveChangesAsync();
        return note;
    }

    public async Task DeleteTutorialNoteAsync(int id)
    {
        var note = await _context.TutorialNotes.FindAsync(id);
        if (note != null)
        {
            note.IsDeleted = true;
            note.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Event>> GetEventsAsync(int schoolId)
    {
        return await _context.Events
            .Where(e => e.SchoolId == schoolId && !e.IsDeleted)
            .OrderByDescending(e => e.EventDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<ExamSchedule>> GetExamSchedulesAsync(int schoolId, int? classId = null)
    {
        var query = _context.ExamSchedules
            .Include(e => e.Class)
            .Include(e => e.Subject)
            .Where(e => e.SchoolId == schoolId && !e.IsDeleted);

        if (classId.HasValue)
            query = query.Where(e => e.ClassId == classId.Value);

        return await query.OrderBy(e => e.ExamDate).ThenBy(e => e.StartTime).ToListAsync();
    }

    public async Task<IEnumerable<Fee>> GetFeesAsync(int schoolId, int? studentId = null)
    {
        var query = _context.Fees
            .Include(f => f.Student).ThenInclude(s => s.User)
            .Where(f => f.Student.SchoolId == schoolId && !f.IsDeleted);

        if (studentId.HasValue)
            query = query.Where(f => f.StudentId == studentId.Value);

        return await query.OrderByDescending(f => f.DueDate).ToListAsync();
    }

    public async Task<IEnumerable<Attendance>> GetAttendanceByClassAsync(int classId, DateTime date)
    {
        return await _context.Attendances
            .Include(a => a.Student).ThenInclude(s => s.User)
            .Where(a => a.Student.ClassId == classId && a.Date.Date == date.Date)
            .ToListAsync();
    }

    public async Task MarkAttendanceAsync(Attendance attendance)
    {
        attendance.CreatedAt = DateTime.UtcNow;
        _context.Attendances.Add(attendance);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<TimeTable>> GetTimeTableAsync(int schoolId, int? classId = null)
    {
        var query = _context.TimeTables
            .Include(t => t.Class)
            .Include(t => t.Subject)
            .Include(t => t.Teacher)
            .Where(t => t.SchoolId == schoolId && !t.IsDeleted);

        if (classId.HasValue)
            query = query.Where(t => t.ClassId == classId.Value);

        return await query.OrderBy(t => t.DayOfWeek).ThenBy(t => t.StartTime).ToListAsync();
    }

    public async Task<IEnumerable<StudentReport>> GetStudentReportsAsync(int studentId)
    {
        return await _context.StudentReports
            .Where(r => r.StudentId == studentId && !r.IsDeleted)
            .OrderByDescending(r => r.GeneratedAt)
            .ToListAsync();
    }
}
