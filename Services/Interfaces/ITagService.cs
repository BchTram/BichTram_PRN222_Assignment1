using BusinessObjects.Models;

namespace Services.Interfaces;

public interface ITagService
{
    Task<List<Tag>> GetAllAsync();
}

