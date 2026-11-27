using System;
using System.Collections.Generic;

public static class Proverb
{
    public static string[] Recite(string[] subjects)
    {
        if (subjects == null || subjects.Length == 0)
            return new string[0];
        
        List<string> result = new List<string>();
        
        for (int i = 0; i < subjects.Length - 1; i++)
        {
            string current = subjects[i];
            string next = subjects[i + 1];
            result.Add($"For want of a {current} the {next} was lost.");
        }
        
        result.Add($"And all for the want of a {subjects[0]}.");
        
        return result.ToArray();
    }
}