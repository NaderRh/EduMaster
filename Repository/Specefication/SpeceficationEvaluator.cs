using Core.Specefications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Specefication
{
  public static  class SpeceficationEvaluator<T> where T : class
    {
        public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecefications<T> Spec)
        {
            var Query = inputQuery;
            if (Spec.Criteria is not null)
            {
                Query = Query.Where(Spec.Criteria);
            }
            if (Spec.OrderBy is not null)
            {
                Query = Query.OrderBy(Spec.OrderBy);
            }
            if (Spec.OrderByDescending is not null)
            {
                Query = Query.OrderByDescending(Spec.OrderByDescending);
            }
            if (Spec.Includes != null)
            {
                Query = Spec.Includes.Aggregate(Query, (current, include) => current.Include(include));
            }
            if (Spec.IncludeString != null)
            {
                Query = Spec.IncludeString.Aggregate(Query, (current, include) => current.Include(include));
            }
            if (Spec.IsPagingEnabled)
            {
                Query = Query.Skip(Spec.Skip).Take(Spec.Take);
            }


            // Query = Spec.IncludeString.Aggregate(Query, (CurrentQuery, IncludeExpression) => CurrentQuery.Include(IncludeExpression));
            return Query;
        }

    }
}
