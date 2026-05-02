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
                Role.Accounts => "Accounts",
                _ => role.ToString()
            };
        }
        return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string str)
        {
            return str switch
            {
                "Super Admin" => Role.SuperAdmin,
                "Admin" => Role.Admin,
                "Principal" => Role.Principal,
                "Teacher" => Role.Teacher,
                "Parent" => Role.Parent,
                "Student" => Role.Student,
                "Accounts" => Role.Accounts,
                _ => Enum.TryParse<Role>(str, out var r) ? r : Role.Admin
            };
        }
        return Role.Admin;
    }
}
