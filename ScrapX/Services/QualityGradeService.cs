using Microsoft.EntityFrameworkCore;
using ScrapX.Data;
using ScrapX.DTOs;

namespace ScrapX.Services;

public interface IQualityGradeService
{
    Task<List<QualityGradeDto>> GetAllAsync();
}

public class QualityGradeService(ScrapXContext db) : IQualityGradeService
{
    public async Task<List<QualityGradeDto>> GetAllAsync()
        => await db.QualityGrades
            .AsNoTracking()
            .OrderBy(q => q.QualityId)
            .Select(q => new QualityGradeDto
            {
                QualityId = q.QualityId,
                NameEn = q.NameEn,
                NameUr = q.NameUr
            })
            .ToListAsync();
}