using Npgsql;

namespace DbCrud;

// Карточка студента для вывода
public sealed record StudentDto(
    Guid Id,
    string FullName,
    string Email,
    int EnrollmentYear,
    bool IsActive);

public sealed class AdoStudentRepository
{
    private readonly string _connectionString;

    public AdoStudentRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // CREATE: вставка нового студента.
    public void Create(string fullName, string email, int groupId, int enrollmentYear)
    {
        const string sql = "INSERT INTO students (full_name, email, group_id, enrollment_year, is_active) " +
                           "VALUES (@fullName, @email, @groupId, @enrollmentYear, TRUE)";

        using var connection = new NpgsqlConnection(_connectionString);
        using var command = new NpgsqlCommand(sql, connection);

        // Значения передаём ПАРАМЕТРАМИ, а не вклейкой в строку — защита от SQL-инъекций.
        command.Parameters.AddWithValue("fullName", fullName);
        command.Parameters.AddWithValue("email", email);
        command.Parameters.AddWithValue("groupId", groupId);
        command.Parameters.AddWithValue("enrollmentYear", enrollmentYear);

        connection.Open();
        command.ExecuteNonQuery(); // INSERT не возвращает строк
    }

    // READ: все студенты.
    public List<StudentDto> GetAll()
    {
        const string sql = "SELECT id, full_name, email, enrollment_year, is_active " +
                           "FROM students ORDER BY full_name";

        using var connection = new NpgsqlConnection(_connectionString);
        using var command = new NpgsqlCommand(sql, connection);

        connection.Open();
        using var reader = command.ExecuteReader(); // SELECT возвращает строки

        var result = new List<StudentDto>();
        while (reader.Read())
        {
            result.Add(new StudentDto(
                reader.GetGuid(0),      // колонка 0: id
                reader.GetString(1),    // колонка 1: full_name
                reader.GetString(2),    // колонка 2: email
                reader.GetInt32(3),     // колонка 3: enrollment_year
                reader.GetBoolean(4))); // колонка 4: is_active
        }

        return result;
    }

    // UPDATE: меняем флаг активности студента.
    public int UpdateIsActive(string email, bool isActive)
    {
        const string sql = "UPDATE students SET is_active = @isActive WHERE email = @email";

        using var connection = new NpgsqlConnection(_connectionString);
        using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("email", email);
        command.Parameters.AddWithValue("isActive", isActive);

        connection.Open();
        return command.ExecuteNonQuery();
    }

    // DELETE: удаляем студента по email.
    public int Delete(string email)
    {
        const string sql = "DELETE FROM students WHERE email = @email";
        using var connection = new NpgsqlConnection(_connectionString);
        using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("email", email);

        connection.Open();
        return command.ExecuteNonQuery();
    }
}