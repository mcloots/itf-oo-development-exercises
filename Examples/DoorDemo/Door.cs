namespace DoorDemo;

public class Door
{
    private string _name;
    private bool _isOpen;

    public Door(string name)
    {
        _name = name;
        _isOpen = false;
    }

    public string GetName()
    {
        return _name;
    }

    public bool GetIsOpen()
    {
        return _isOpen;
    }

    public bool Open()
    {
        if (_isOpen)
        {
            return false;
        }

        _isOpen = true;
        return true;
    }
}