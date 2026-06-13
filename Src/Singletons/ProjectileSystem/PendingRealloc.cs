using System.Threading;

namespace SpaceRoguelike;

public class PendingRealloc
{
    private const ulong BUFFER_IN_USE = ulong.MaxValue;
    private const ulong IDLE = 0;
    
    private ulong capacity = IDLE;

    public PendingRealloc() { }

    public void QueueRealloc(ulong newCapacity)
    {
        // spin lock until the value is idle again
        do { } while (Interlocked.CompareExchange(ref capacity, newCapacity, IDLE) != IDLE);
    }
    
    // check out the buffer, and returns a new minimum capacity, if one is pending
    public bool TryCheckOutBuffer(out nuint newCapacity)
    {
        newCapacity = (nuint) Interlocked.Exchange(ref capacity, BUFFER_IN_USE);
        return newCapacity != IDLE;
    }
    
    public void ReleaseBuffer()
    {
        Interlocked.Exchange(ref capacity, IDLE);
    }
}