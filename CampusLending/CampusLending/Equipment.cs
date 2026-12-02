namespace CampusLending;

public class Equipment
{
    private string _code; // Private field
    private bool _isBorrowed; // Private field

    // Constructor
    public Equipment(string code)
    {
        _code = code;
        _isBorrowed = false;
    }

    // Public method
    public string GetCode() { return _code; }
    // Public method
    public bool GetIsBorrowed() { return _isBorrowed; }

    // Public method
    public bool Borrow()
    {
        // TODO: refuse if already borrowed; otherwise change state and accept.
        return false;
    }

    // Public method
    public bool Return()
    {
        // TODO: refuse if already available; otherwise change state and accept.
        return false;
    }
}
