using System.Collections.Generic;
using System.Threading;
using System.Threading.Channels;

namespace REDABI.Utility.Logging
{
    public class ErrorLogQueue : IErrorLogQueue
    {
        private readonly Channel<LogErrorItem> _channel;

        public ErrorLogQueue(int capacity = 5000)
        {
            var options = new BoundedChannelOptions(capacity)
            {
                FullMode = BoundedChannelFullMode.DropOldest,
                SingleReader = true,
                SingleWriter = false
            };

            _channel = Channel.CreateBounded<LogErrorItem>(options);
        }

        public bool Enqueue(LogErrorItem item)
        {
            if (item == null) return false;
            return _channel.Writer.TryWrite(item);
        }

        public IAsyncEnumerable<LogErrorItem> ReadAllAsync(CancellationToken cancellationToken)
        {
            return _channel.Reader.ReadAllAsync(cancellationToken);
        }
    }
}
