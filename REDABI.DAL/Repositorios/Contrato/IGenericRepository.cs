using System.Linq.Expressions;

namespace REDABI.DAL.Repositorios.Contrato
{
    public interface IGenericRepository<TModel> where TModel : class
    {
        Task<TModel> Obtener(Expression<Func<TModel, bool>> filtro);

        Task<TModel> Crear(TModel modelo);

        Task<bool> Editar(TModel modelo);

        Task<bool> Eliminar(TModel modelo);

        Task<IQueryable<TModel>> Consultar(Expression<Func<TModel, bool>> filtro = null);
        REDABI.DAL.DBContext.admin_REDABIContext DBContext { get; }
    }
}
