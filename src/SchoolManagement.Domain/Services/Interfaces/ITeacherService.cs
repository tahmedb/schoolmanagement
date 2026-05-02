using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Entities.Admin;

namespace SchoolManagement.Domain.Services.Interfaces;

public interface ITeacherService
{
    Task<IEnumerable<Mark>> GetMarksByClassAsync(int classId, int subjectId, string examName);
    Task<IEnumerable<Mark>> GetMarksByStudentAsync(int studentId);
    Task<Mark> EnterMarkAsync(Mark mark);
    Task UpdateMarkAsync(Mark mark);

    Task<IEnumerable<Assignment>> GetAssignmentsAsync(int classId, int? subjectId = null);
    Task<Assignment> CreateAssignmentAsync(Assignment assignment);
    Task<Assignment> UpdateAssignmentAsync(Assignment assignment);
    Task DeleteAssignmentAsync(int id);

    Task<IEnumerable<Homework>> GetHomeworkAsync(int classId, int? subjectId = null);
    Task<Homework> CreateHomeworkAsync(Homework homework);
    Task<Homework> UpdateHomeworkAsync(Homework homework);
    Task DeleteHomeworkAsync(int id);

    Task<IEnumerable<StudyMaterial>> GetStudyMaterialsAsync(int? classId = null, int? subjectId = null);
    Task<StudyMaterial> CreateStudyMaterialAsync(StudyMaterial material);
    Task<StudyMaterial> UpdateStudyMaterialAsync(StudyMaterial material);
    Task DeleteStudyMaterialAsync(int id);

    Task<IEnumerable<Book>> GetBooksAsync(int schoolId);
    Task<Book> CreateBookAsync(Book book);
    Task<Book> UpdateBookAsync(Book book);
    Task DeleteBookAsync(int id);

    Task<IEnumerable<Holiday>> GetHolidaysAsync(int schoolId);

    Task<Library?> GetLibraryAsync(int schoolId);
    Task<Library> SaveLibraryAsync(Library library);

    Task<IEnumerable<Question>> GetQuestionsAsync(int? subjectId = null);
    Task<Question> AnswerQuestionAsync(int questionId, string answer, int answeredByUserId);

    Task<IEnumerable<SchoolDressKit>> GetSchoolDressKitsAsync(int schoolId);
    Task<SchoolDressKit> CreateSchoolDressKitAsync(SchoolDressKit kit);
    Task<SchoolDressKit> UpdateSchoolDressKitAsync(SchoolDressKit kit);
    Task DeleteSchoolDressKitAsync(int id);

    Task<IEnumerable<TutorialNote>> GetTutorialNotesAsync(int? classId = null, int? subjectId = null);
    Task<TutorialNote> CreateTutorialNoteAsync(TutorialNote note);
    Task<TutorialNote> UpdateTutorialNoteAsync(TutorialNote note);
    Task DeleteTutorialNoteAsync(int id);

    Task<IEnumerable<Event>> GetEventsAsync(int schoolId);
    Task<IEnumerable<ExamSchedule>> GetExamSchedulesAsync(int schoolId, int? classId = null);
    Task<IEnumerable<Fee>> GetFeesAsync(int schoolId, int? studentId = null);
    Task<IEnumerable<Attendance>> GetAttendanceByClassAsync(int classId, DateTime date);
    Task MarkAttendanceAsync(Attendance attendance);
    Task<IEnumerable<TimeTable>> GetTimeTableAsync(int schoolId, int? classId = null);
    Task<IEnumerable<StudentReport>> GetStudentReportsAsync(int studentId);
}
