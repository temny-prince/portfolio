using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class DirectionRepository(AppDbContext appDbContext, IMapper mapper, ILogger<DirectionRepository> logger) : IDirectionRepository
{
    public async Task<IEnumerable<DirectionDTO>> GetAllAsync()
    {
        logger.LogInformation("Получение списка направлений.");

        var directions = await appDbContext.Directions
            .AsNoTracking()
            .ToListAsync();

        logger.LogInformation("Получено {Count} направлений.", directions.Count);

        return mapper.Map<IEnumerable<DirectionDTO>>(directions);
    }

    public async Task<DirectionDTO> GetByIdAsync(int id)
    {
        logger.LogInformation("Попытка получить направление по id {DirectionId}.", id);

        var direction = await appDbContext.Directions
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id);

        if (direction is null)
        {
            logger.LogWarning("Направление с id {DirectionId} не найдено.", id);
            throw new EntityNotFoundException("Направление не найдено.");
        }

        logger.LogInformation("Направление с id {DirectionId} успешно найдено.", id);

        return mapper.Map<DirectionDTO>(direction);
    }

    public async Task<int> CreateAsync(DirectionDTO directionDto)
    {
        logger.LogInformation("Создание направления \"{DirectionName}\".", directionDto.Name);

        var direction = mapper.Map<Direction>(directionDto);

        await appDbContext.Directions.AddAsync(direction);
        await appDbContext.SaveChangesAsync();

        logger.LogInformation("Направление создано успешно. Id={DirectionId}.", direction.Id);

        return direction.Id;
    }

    public async Task UpdateAsync(DirectionDTO directionDto)
    {
        logger.LogInformation("Обновление направления с id {DirectionId}.", directionDto.Id);

        var direction = await appDbContext.Directions
            .FirstOrDefaultAsync(d => d.Id == directionDto.Id);

        if (direction is null)
        {
            logger.LogWarning("Попытка обновления несуществующего направления с id {DirectionId}.", directionDto.Id);
            throw new EntityNotFoundException("Направление не найдено.");
        }

        direction.Name = directionDto.Name;

        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Направление с id {DirectionId} успешно обновлено.", directionDto.Id);
    }

    public async Task DeleteAsync(int id)
    {
        logger.LogInformation("Удаление направления с id {DirectionId}.", id);

        var direction = await appDbContext.Directions
            .FirstOrDefaultAsync(d => d.Id == id);

        if (direction is null)
        {
            logger.LogWarning("Попытка удаления несуществующего направления с id {DirectionId}.", id);
            throw new EntityNotFoundException("Направление не найдено.");
        }

        appDbContext.Directions.Remove(direction);
        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Направление с id {DirectionId} успешно удалено.", id);
    }
}
