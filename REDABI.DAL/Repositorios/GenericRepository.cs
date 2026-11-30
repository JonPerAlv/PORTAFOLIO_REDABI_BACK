using Microsoft.EntityFrameworkCore;
using REDABI.DAL.DBContext;
using REDABI.DAL.Repositorios.Contrato;
using System.Linq.Expressions;

namespace REDABI.DAL.Repositorios
{
    public class GenericRepository<TModelo> : IGenericRepository<TModelo> where TModelo : class
    {
        private readonly admin_REDABIContext _dbContext;

        public GenericRepository(admin_REDABIContext dbContext)
        {
            _dbContext = dbContext;
        }

        public admin_REDABIContext DBContext => _dbContext;

        public async Task<TModelo> Obtener(Expression<Func<TModelo, bool>> filtro)
        {
            try
            {
                TModelo modelo = await _dbContext.Set<TModelo>().AsNoTracking().FirstOrDefaultAsync(filtro);

                return modelo;
            }
            catch
            {
                throw;
            }
        }

        public async Task<TModelo> Crear(TModelo modelo)
        {
            try
            {
                _dbContext.Set<TModelo>().Add(modelo);
                await _dbContext.SaveChangesAsync();

                return modelo;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(TModelo modelo)
        {
            try
            {
                _dbContext.Set<TModelo>().Update(modelo);
                await _dbContext.SaveChangesAsync();

                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Eliminar(TModelo modelo)
        {
            try
            {
                _dbContext.Set<TModelo>().Remove(modelo);
                await _dbContext.SaveChangesAsync();

                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IQueryable<TModelo>> Consultar(Expression<Func<TModelo, bool>> filtro = null)
        {
            try
            {
                IQueryable<TModelo> queryModelo = filtro == null 
                    ? _dbContext.Set<TModelo>().AsNoTracking() 
                    : _dbContext.Set<TModelo>().AsNoTracking().Where(filtro);

                return queryModelo;
            }
            catch
            {
                throw;
            }
        }
    }
}

