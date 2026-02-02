using E_Commerece_Domain.Contracts;
using E_Commerece_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Presistance
{
	public class SpecificationEvaluator 
	{
		public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery, 
			ISpecifications<TEntity, TKey> spec) where TEntity : BaseEntity<TKey>
		{
			var query = inputQuery;
			if (spec is not null)
			{
				if (spec.IncludesExpression is not null && spec.IncludesExpression.Any())
				{

					query = spec.IncludesExpression
						.Aggregate(query, (current, include) => current.Include(include));
				}

				if (spec.Criteria is not null)
				{
					query = query.Where(spec.Criteria);
				}


				if(spec.OrderBy is not null)
				{
					query = query.OrderBy(spec.OrderBy);
				}
				if (spec.OrderByDescending is not null)
				{
					query = query.OrderByDescending(spec.OrderByDescending);
				}
				if(spec.IsPaginated)
				{
					
					query = query.Skip(spec.Skip).Take(spec.Take);
				}
			}
			return query;
		}
	}
}
