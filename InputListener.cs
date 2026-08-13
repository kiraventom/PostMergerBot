using System.Collections.Generic;

namespace PostMergerBot;

public class InputListener
{
    private readonly List<Input> _inputs = new List<Input>();
    public IReadOnlyCollection<Input> Inputs => _inputs;

    public void AddInput(Input input)
    {
        _inputs.Add(input);
    }
}
