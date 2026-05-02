using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Entities.Admin;

namespace SchoolManagement.Domain.Services.Interfaces;

public interface IAdminService
{
    Task<IEnumerable<User>> GetUsersBySchoolAsync(int schoolId);
    Task<IEnumerable<User>> GetUsersBySchoolAndRoleAsync(int schoolId, string role);
    Task<User> CreateUserAsync(User user, string password);
    Task<User> UpdateUserAsync(User user);
    Task ToggleUserActiveAsync(int userId);

    Task<IEnumerable<Class>> GetClassesAsync(int schoolId);
    Task<Class> CreateClassAsync(Class cls);
    Task<Class> UpdateClassAsync(Class cls);
    Task DeleteClassAsync(int id);

    Task<IEnumerable<Subject>> GetSubjectsAsync(int schoolId);
    Task<Subject> CreateSubjectAsync(Subject subject);
    Task<Subject> UpdateSubjectAsync(Subject subject);
    Task DeleteSubjectAsync(int id);

    Task<IEnumerable<Event>> GetEventsAsync(int schoolId);
    Task<Event> CreateEventAsync(Event evt);
    Task<Event> UpdateEventAsync(Event evt);
    Task DeleteEventAsync(int id);

    Task<IEnumerable<News>> GetNewsAsync(int schoolId);
    Task<News> CreateNewsAsync(News news);
    Task<News> UpdateNewsAsync(News news);
    Task DeleteNewsAsync(int id);

    Task<IEnumerable<Student>> GetStudentsBySchoolAsync(int schoolId);
    Task<Student> CreateStudentAsync(Student student);
    Task<IEnumerable<Teacher>> GetTeachersBySchoolAsync(int schoolId);
    Task<IEnumerable<Parent>> GetParentsBySchoolAsync(int schoolId);

    Task<AboutCollege?> GetAboutCollegeAsync(int schoolId);
    Task<AboutCollege> SaveAboutCollegeAsync(AboutCollege about);

    Task<IEnumerable<Configuration>> GetConfigurationsAsync(int schoolId);
    Task<Configuration> CreateConfigurationAsync(Configuration config);
    Task<Configuration> UpdateConfigurationAsync(Configuration config);
    Task DeleteConfigurationAsync(int id);

    Task<IEnumerable<UserLog>> GetUserLogsAsync(int schoolId);

    Task<IEnumerable<DataEntryOperator>> GetDataEntryOperatorsAsync(int schoolId);
    Task<DataEntryOperator> CreateDataEntryOperatorAsync(DataEntryOperator op);
    Task DeleteDataEntryOperatorAsync(int id);

    Task<IEnumerable<Librarian>> GetLibrariansAsync(int schoolId);
    Task<Librarian> CreateLibrarianAsync(Librarian lib);
    Task DeleteLibrarianAsync(int id);

    Task<IEnumerable<BusSchedule>> GetBusSchedulesAsync(int schoolId);
    Task<BusSchedule> CreateBusScheduleAsync(BusSchedule schedule);
    Task<BusSchedule> UpdateBusScheduleAsync(BusSchedule schedule);
    Task DeleteBusScheduleAsync(int id);

    Task<IEnumerable<Holiday>> GetHolidaysAsync(int schoolId);
    Task<Holiday> CreateHolidayAsync(Holiday holiday);
    Task<Holiday> UpdateHolidayAsync(Holiday holiday);
    Task DeleteHolidayAsync(int id);

    Task<IEnumerable<Promotion>> GetPromotionsAsync(int schoolId);
    Task<Promotion> CreatePromotionAsync(Promotion promotion);
    Task<Promotion> UpdatePromotionAsync(Promotion promotion);
    Task DeletePromotionAsync(int id);
}
