using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace DistinctDamageDescriptionsSDV.Config.Reader;

internal sealed class DDDConfigLoader
{
    private readonly Queue<IDDDConfigReader> _readers;

    private static DDDConfigLoader? _instance;

    public static bool HasReadConfig { get; internal set; }

    private DDDConfigLoader()
    {
        _readers = new Queue<IDDDConfigReader>();
    }

    public void Enqueue(IDDDConfigReader reader)
    {
        _readers.Enqueue(reader);
    }

    public void EnqueueAll(params IDDDConfigReader[] readers)
    {
        EnqueueAll(readers.AsEnumerable());
    }

    public void EnqueueAll(IEnumerable<IDDDConfigReader> readers)
    {
        EnqueueAll(readers.GetEnumerator());
    }

    private void EnqueueAll(IEnumerator<IDDDConfigReader> enumerator)
    {
        while(enumerator.MoveNext())
        {
            Enqueue(enumerator.Current);
        }
    }

    public static DDDConfigLoader GetInstance()
    {
        return _instance ??= new DDDConfigLoader();
    }

    public static void ReadConfig()
    {
        ReadSomeConfig(GetInstance()._readers);
        HasReadConfig = true;
    }
    
    private static void ReadSomeConfig(Queue<IDDDConfigReader> readers)
    {
        IList<Thread> threads = readers.Select((r) => r.GetAsThread()).ToList();
        foreach(Thread t in threads)
        {
            t.Start();
        }
        foreach(Thread t in threads)
        {
            t.Join();
        }
    }
}