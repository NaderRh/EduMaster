using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Core.Enteties;

namespace Core.Specefications
{
    public abstract class BaseSpecification<T>
    {
        public List<Expression<Func<T, object>>> Includes { get; } = new List<Expression<Func<T, object>>>();

        protected void AddInclude(Expression<Func<T, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }
    }

    public class studentbyteacherspec : BaseSpecification<Enrollment>
    {
        public studentbyteacherspec(int teacherId)
            : base()
        {
           
            AddInclude(e => e.Student);
            AddInclude(e => e.Course);
        }
    }
}
