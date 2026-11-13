public class Word
{
    private string _text;
    private bool _isHidden = false;


    public Word(string text)
    {
        _text = text;
    }


    public void Hide()
    {
        _isHidden = true;
    }

    public void Show()
    {
        _isHidden = false;
    }

    public bool IsHidden()
    {
        return _isHidden;
    }

    public string GetDisplayText()
    {
        if (!IsHidden()) { return _text; }
        else
        {
            return new string('_', _text.Length);
        }
    }
}