using System.Threading;

namespace DistinctDamageDescriptionsSDV.Config.Reader;
/// <summary>
/// A config reader to read large amounts of config data
/// </summary>
internal interface IDDDConfigReader
{
    /// <summary>
    /// Read the config data.
    /// </summary>
    void Read();

    /// <summary>
    /// Get the name of this reader
    /// </summary>
    /// <returns>The name of this reader</returns>
    string GetName();

    /// <summary>
    /// Should this reader be timed?
    /// </summary>
    /// <returns>true if this reader should be timed for benchmarking purposes</returns>
    bool ShouldTime();

    /// <summary>
    /// Get this reader as a Thread whose execution is <code>Read</code>. For multithreading.
    /// </summary>
    /// <returns>A Thread that executes <code>Read</code> when run.</returns>
    Thread GetAsThread()
    {
        Thread t = new(Read)
        {
            IsBackground = true
        };
        return t;
    }
}