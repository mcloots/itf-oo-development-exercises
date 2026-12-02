public class Locker
{
    private string _number;
    private bool _isRented;

    public Locker(string number)
    {
        _number = number;
    }

    public string GetNumber()
    {
        return _number;
    }

    public bool GetIsRented()
    {
        return _isRented;
    }

    public bool Rent()
    {
        if(_isRented) return false;
        _isRented = true;
        return true;
    }

    public bool ReturnKey()
    {
        if(!_isRented) return false;
        _isRented = false;
        return true;
    }
}