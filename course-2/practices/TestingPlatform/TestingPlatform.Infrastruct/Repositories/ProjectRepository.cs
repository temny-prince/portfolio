using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class ProjectRepository(AppDbContext appDbContext, IMapper mapper, ILogger<ProjectRepository> logger) : IProjectRepository
{
    public async Task<IEnumerable<ProjectDTO>> GetAllAsync()
    {
        logger.LogInformation("Получение списка проектов.");

        var projects = await appDbContext.Projects
            .AsNoTracking()
            .ToListAsync();

        logger.LogInformation("Получено {Count} проектов.", projects.Count);

        return mapper.Map<IEnumerable<ProjectDTO>>(projects);
    }

    public async Task<ProjectDTO> GetByIdAsync(int id)
    {
        logger.LogInformation("Попытка получить проект по id {ProjectId}.", id);

        var project = await appDbContext.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project is null)
        {
            logger.LogWarning("Проект с id {ProjectId} не найден.", id);
            throw new EntityNotFoundException("Проект не найден.");
        }

        logger.LogInformation("Проект с id {ProjectId} успешно найден.", id);

        return mapper.Map<ProjectDTO>(project);
    }

    public async Task<int> CreateAsync(ProjectDTO projectDto)
    {
        logger.LogInformation("Создание проекта \"{ProjectName}\".", projectDto.Name);

        var project = mapper.Map<Project>(projectDto);

        await appDbContext.Projects.AddAsync(project);
        await appDbContext.SaveChangesAsync();

        logger.LogInformation("Проект создан успешно. Id={ProjectId}.", project.Id);

        return project.Id;
    }

    public async Task UpdateAsync(ProjectDTO projectDto)
    {
        logger.LogInformation("Обновление проекта с id {ProjectId}.", projectDto.Id);

        var project = await appDbContext.Projects
            .FirstOrDefaultAsync(p => p.Id == projectDto.Id);

        if (project is null)
        {
            logger.LogWarning("Попытка обновления несуществующего проекта с id {ProjectId}.", projectDto.Id);
            throw new EntityNotFoundException("Проект не найден.");
        }

        project.Name = projectDto.Name;

        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Проект с id {ProjectId} успешно обновлён.", projectDto.Id);
    }

    public async Task DeleteAsync(int id)
    {
        logger.LogInformation("Удаление проекта с id {ProjectId}.", id);

        var project = await appDbContext.Projects
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project is null)
        {
            logger.LogWarning("Попытка удаления несуществующего проекта с id {ProjectId}.", id);
            throw new EntityNotFoundException("Проект не найден.");
        }

        appDbContext.Projects.Remove(project);
        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Проект с id {ProjectId} успешно удалён.", id);
    }
}
