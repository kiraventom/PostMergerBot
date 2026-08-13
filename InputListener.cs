using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace PostMergerBot;

public class InputListener
{
    private readonly List<Input> _inputs = new List<Input>();
    public IReadOnlyCollection<Input> Inputs => new ReadOnlyCollection<Input>(_inputs);

    public void AddInput(Input input)
    {
        _inputs.Add(input);
    }
}
