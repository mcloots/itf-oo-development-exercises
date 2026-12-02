namespace CampusLending;

public class Equipment
{
    private string _code;
    private bool _isBorrowed;

    public Equipment(string code)
    {
        _code = code;
        _isBorrowed = false;
    }

    public string GetCode() { return _code; }
    public bool GetIsBorrowed() { return _isBorrowed; }

    public bool Borrow()
    {
        // TODO: refuse if already borrowed; otherwise change state and accept.
        if(_isBorrowed)
        {
            return false;
        } else
        {
            _isBorrowed = true;
        }
        return true;
    }

    public bool Return()
    {
        // TODO: refuse if already available; otherwise change state and accept.
        if(!_isBorrowed)
        {
            return false;
        } else
        {
            _isBorrowed = false;
        }
        return true;
    }
}
