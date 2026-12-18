using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.DTOs;
using StudentApi.Models;

namespace StudentApi.Services;

public class DuplicateEmailException(string email)
    : Exception($"A student with email '{email}' already exists.");

public interface IStudentService
{
    Task<List<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task<Student> CreateAsync(CreateStudentDto dto);
    Task<bool> UpdateAsync(int id, UpdateStudentDto dto);
    Task<bool> DeleteAsync(int id);
}

public class StudentService(ApplicationDbContext db) : IStudentService
{
    public Task<List<Student>> GetAllAsync() =>
        db.Students.AsNoTracking().OrderBy(s => s.Id).ToListAsync();

    public Task<Student?> GetByIdAsync(int id) =>
        db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);

    public async Task<Student> CreateAsync(CreateStudentDto dto)
    {
        var email = dto.Email.Trim();
        if (await db.Students.AnyAsync(s => s.Email == email))
            throw new DuplicateEmailException(email);

        var student = new Student
        {
            Name = dto.Name.Trim(),
            Email = email,
            Course = dto.Course.Trim(),
            Age = dto.Age
        };
        db.Students.Add(student);
        await SaveAsync(email);
        return student;
    }

    public async Task<bool> UpdateAsync(int id, UpdateStudentDto dto)
    {
        var student = await db.Students.FindAsync(id);
        if (student is null) return false;

        var email = dto.Email.Trim();
        if (await db.Students.AnyAsync(s => s.Email == email && s.Id != id))
            throw new DuplicateEmailException(email);

        student.Name = dto.Name.Trim();
        student.Email = email;
        student.Course = dto.Course.Trim();
        student.Age = dto.Age;
        await SaveAsync(email);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await db.Students.FindAsync(id);
        if (student is null) return false;
        db.Students.Remove(student);
        await db.SaveChangesAsync();
        return true;
    }

    // The unique index is the final guard against concurrent duplicate inserts.
    private async Task SaveAsync(string email)
    {
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE") == true)
        {
            throw new DuplicateEmailException(email);
        }
    }
}
