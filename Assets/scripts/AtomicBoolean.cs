public class AtomicBoolean
{
    private bool _bool = false;

    public bool Value { get { return _bool; } }

    public bool CompareAndSet(bool expectedValue, bool newValue)
    {

        if (_bool == expectedValue)
        {
            lock (this)
            {
                if (_bool == expectedValue)
                {
                    _bool = newValue;
                    return true;
                }
            }
        }

        return false;
    }
}