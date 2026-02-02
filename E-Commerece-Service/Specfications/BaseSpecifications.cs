using E_Commerece_Domain.Contracts;
using E_Commerece_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Service.Specfications
{
	public class BaseSpecifications<TEntity, Tkey> : ISpecifications<TEntity, Tkey> where TEntity : BaseEntity<Tkey>
	{
		public ICollection<Expression<Func<TEntity, object>>> IncludesExpression { get; } = [];


		protected void AddInclude(Expression<Func<TEntity, object>> includeExpression)
		{
			IncludesExpression.Add(includeExpression);
		}
		public Expression<Func<TEntity, bool>> Criteria { get; }

	

		protected BaseSpecifications(Expression<Func<TEntity, bool>> CreiteriaExpression)
		{
			Criteria = CreiteriaExpression;

		}
		#region order by
		public Expression<Func<TEntity, object>> OrderBy { get; private set; }
		protected void AddOrderBy(Expression<Func<TEntity, object>> orderByExpression)
		{
			OrderBy = orderByExpression;
		}

		public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }
		protected void AddOrderByDescending(Expression<Func<TEntity, object>> orderByDescExpression)
		{
			OrderByDescending = orderByDescExpression;
		}
		#endregion
		#region Pagination
		public int Take { get; private set; }
		public int Skip { get; private set; }
		public bool IsPaginated { get; private set; } 
		protected void ApplyPagination(int pagesize, int pageindex)
		{
			IsPaginated = true;
			Take = pagesize;
			Skip =  (pageindex - 1)* pagesize;
		}
		#endregion


	}
}
