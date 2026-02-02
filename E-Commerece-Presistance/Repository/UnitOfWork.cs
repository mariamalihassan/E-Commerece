using E_Commerece_Domain.Contracts;
using E_Commerece_Domain.Entities;
using E_Commerece_Presistance.Data.DBContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Presistance.Repository
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly StoreDbContext _dbContext;
		private readonly Dictionary<Type, object> _repositories = [];

		public UnitOfWork(StoreDbContext dbContext)
		{
			_dbContext = dbContext;
		}
		public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
		{
			var entityType = typeof(TEntity);

			if (_repositories.TryGetValue(entityType, out object? repository))
			{
				return (IGenericRepository<TEntity, TKey>)repository;
			}

			var newRepo = new GenericRepository<TEntity, TKey>(_dbContext);
			_repositories[entityType] = newRepo;
			return newRepo;
		}

		public async Task<int> SaveChangesAsync()=> await _dbContext.SaveChangesAsync();

	}
}
