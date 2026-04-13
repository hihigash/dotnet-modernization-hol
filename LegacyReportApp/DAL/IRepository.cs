using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace LegacyReportApp.DAL
{
    public interface IRepository<TEntity> where TEntity : class
    {
        TEntity GetById(int id);
        IQueryable<TEntity> GetAll();
        IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate);
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        void Delete(int id);
        int Count(Expression<Func<TEntity, bool>> predicate = null);
        bool Exists(Expression<Func<TEntity, bool>> predicate);
        void SaveChanges();
    }
}
