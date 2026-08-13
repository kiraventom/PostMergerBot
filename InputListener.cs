using System.Collections.Generic;

namespace PostMergerBot;

public class InputListener
{
    public List<Input> Inputs { get; } = new List<Input>();

    public void AddInput(Input input)
    {
        Inputs.Add(input);
    }
}
