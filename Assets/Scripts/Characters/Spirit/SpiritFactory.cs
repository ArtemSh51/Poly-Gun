using System;
using System.Collections.Generic;

public static class SpiritFactory
{
    private static Random _random = new Random();

    public static Spirit Create(List<Spirit> spirits, List<float> chancesOccurrence)
    {
        Spirit spirit = null;

        if (chancesOccurrence[0] >= _random.NextDouble())
        {
            spirit = spirits[0];
        }
        else if (chancesOccurrence[1] >= _random.NextDouble())
        {
            spirit = spirits[1];
        }
        else 
        {
            spirit = spirits[2];
        }
        
        return spirit;
    }
}
