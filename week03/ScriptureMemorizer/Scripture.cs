using System.IO.Pipelines;

public class Scripture
{
    private Reference _reference;
    private List<Word> _words = new List<Word>();


    public Scripture(Reference reference, string text)
    {
        _reference = reference;

        string[] splittedText = text.Split(" ");
        foreach (string word in splittedText)
        {
            Word newWord = new Word(word);
            _words.Add(newWord);
        }
    }


    public void HideRandomWords(int numberToHide)
    {
        Random randomGenerator = new Random();
        int wordsHidden = 0;

        while (wordsHidden < numberToHide)
        {
            if (IsCompletelyHidden()) { wordsHidden = numberToHide; }

            int indexToHide = randomGenerator.Next(0, _words.Count);
            Word wordToHide = _words[indexToHide];

            if (!wordToHide.IsHidden())
            {
                wordToHide.Hide();
                wordsHidden++;
            }
        }
    }

    public string GetDisplayText()
    {
        List<string> listOfWords = new List<string>();
        foreach (Word word in _words)
        {
            listOfWords.Add(word.GetDisplayText());
        }

        string referenceText = _reference.GetDisplayText();
        string scriptureText = string.Join(" ", listOfWords);

        return $"{referenceText} {scriptureText}";
    }

    public bool IsCompletelyHidden()
    {
        bool result = true;

        foreach (Word word in _words)
        {
            if (word.IsHidden() == false) { result = false; break; }
        }

        return result;
    }
}