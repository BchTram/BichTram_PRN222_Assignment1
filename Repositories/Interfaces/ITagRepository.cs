using BusinessObjects.Models;

namespace Repositories.Interfaces;

public interface ITagRepository
{
    Task<List<Tag>> GetAllAsync();
}

