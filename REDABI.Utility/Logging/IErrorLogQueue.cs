using System.Collections.Generic;
using System.Threading;

namespace REDABI.Utility.Logging
{
    public interface IErrorLogQueue
    {
        /// <summary>
        /// Encola un error en memoria de forma inmediata y no bloqueante (< 0.005 ms).
        /// </summary>
        bool Enqueue(LogErrorItem item);

        /// <summary>
        /// Lee los errores encolados de forma asíncrona para procesamiento en segundo plano.
        /// </summary>
        IAsyncEnumerable<LogErrorItem> ReadAllAsync(CancellationToken cancellationToken);
    }
}
