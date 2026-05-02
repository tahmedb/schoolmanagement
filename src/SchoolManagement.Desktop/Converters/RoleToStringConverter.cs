using System.Globalization;
using System.Windows.Data;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Desktop.Converters;

public class RoleToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Role role)
        {
            return role switch
            {
                Role.SuperAdmin => "Super Admin",
                Role.Admin => "Admin",
                Role.Principal => "Principal",
                Role.Teacher => "Teacher",
                Role.Parent => "Parent",
                Role.Student => "Student",
                _ => role.ToString()
            };
        }
        return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
