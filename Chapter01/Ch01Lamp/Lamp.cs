public class Lamp
{
    private string _label;
    private bool _isOn;

    public Lamp(string label)
    {
        _label = label;
        _isOn = false;
    }

    public string GetLabel()
    {
        return _label;
    }

    public bool GetIsOn()
    {
        return _isOn;
    }

    public bool TurnOn()
    {
        if (_isOn) return false;
        _isOn = true;
        return true;
    }

    public bool TurnOff()
    {
        if (!_isOn) return false;
        _isOn = false;
        return true;
    }
}