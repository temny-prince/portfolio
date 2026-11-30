using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class GroupRepository(AppDbContext appDbContext, IMapper mapper, ILogger<GroupRepository> logger) : IGroupRepository
{
    public async Task<IEnumerable<GroupDTO>> GetAllAsync()
    {
        logger.LogInformation("Получение списка групп.");

        var groups = await appDbContext.Groups
            .AsNoTracking()
            .Include(g => g.Direction)
            .Include(g => g.Course)
            .Include(g => g.Project)
            .Include(g => g.Students)
                .ThenInclude(s => s.User)
            .ToListAsync();

        logger.LogInformation("Получено {Count} групп.", groups.Count);

        return mapper.Map<IEnumerable<GroupDTO>>(groups);
    }

    public async Task<GroupDTO> GetByIdAsync(int id)
    {
        logger.LogInformation("Попытка получить группу по id {GroupId}.", id);

        var group = await appDbContext.Groups
            .AsNoTracking()
            .Include(g => g.Direction)
            .Include(g => g.Course)
            .Include(g => g.Project)
            .Include(g => g.Students)
                .ThenInclude(s => s.User)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (group is null)
        {
            logger.LogWarning("Группа с id {GroupId} не найдена.", id);
            throw new EntityNotFoundException("Группа не найдена.");
        }

        logger.LogInformation("Группа с id {GroupId} успешно найдена.", id);

        return mapper.Map<GroupDTO>(group);
    }

    public async Task<int> CreateAsync(GroupDTO groupDto)
    {
        logger.LogInformation("Создание группы \"{GroupName}\".", groupDto.Name);

        var group = mapper.Map<Group>(groupDto);

        await appDbContext.Groups.AddAsync(group);
        await appDbContext.SaveChangesAsync();

        logger.LogInformation("Группа создана успешно. Id={GroupId}.", group.Id);

        return group.Id;
    }

    public async Task UpdateAsync(GroupDTO groupDto)
    {
        logger.LogInformation("Обновление группы с id {GroupId}.", groupDto.Id);

        var group = await appDbContext.Groups
            .FirstOrDefaultAsync(g => g.Id == groupDto.Id);

        if (group is null)
        {
            logger.LogWarning("Попытка обновления несуществующей группы с id {GroupId}.", groupDto.Id);
            throw new EntityNotFoundException("Группа не найдена.");
        }

        group.Name = groupDto.Name;
        group.DirectionId = groupDto.DirectionId;
        group.CourseId = groupDto.CourseId;
        group.ProjectId = groupDto.ProjectId;

        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Группа с id {GroupId} успешно обновлена.", groupDto.Id);
    }

    public async Task DeleteAsync(int id)
    {
        logger.LogInformation("Удаление группы с id {GroupId}.", id);

        var group = await appDbContext.Groups
            .FirstOrDefaultAsync(g => g.Id == id);

        if (group is null)
        {
            logger.LogWarning("Попытка удаления несуществующей группы с id {GroupId}.", id);
            throw new EntityNotFoundException("Группа не найдена.");
        }

        appDbContext.Groups.Remove(group);
        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Группа с id {GroupId} успешно удалена.", id);
    }
}