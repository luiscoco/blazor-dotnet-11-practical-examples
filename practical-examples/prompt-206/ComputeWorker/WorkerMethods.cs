using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

namespace ComputeWorker;
[SupportedOSPlatform("browser")]
public static partial class WorkerMethods
{
    [JSExport]
    public static int CountPrimes(int limit)
    {
        var count = 0;
        for (int n = 2; n <= limit; n++)
        {
            var prime = true;
            for (int d = 2; d * d <= n; d++)
            {
                if (n % d == 0)
                {
                    prime = false;
                    break;
                }
            }

            if (prime)
                count++;
        }

        return count;
    }
}
