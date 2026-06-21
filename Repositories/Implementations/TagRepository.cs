using DataAccessObjects.DAO;
using BusinessObjects.Models;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class TagRepository : ITagRepository
{
    public Task<List<Tag>> GetAllAsync() => TagDao.Instance.GetAllAsync();
}