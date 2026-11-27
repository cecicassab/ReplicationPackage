using System.Collections.Generic;

public static class ProteinTranslation
{
    public static string[] Proteins(string strand)
    {
        if (string.IsNullOrEmpty(strand))
        {
            return new string[0];
        }

        var codonMap = new Dictionary<string, string>
        {
            {"AUG", "Methionine"},
            {"UUU", "Phenylalanine"},
            {"UUC", "Phenylalanine"},
            {"UUA", "Leucine"},
            {"UUG", "Leucine"},
            {"UCU", "Serine"},
            {"UCC", "Serine"},
            {"UCA", "Serine"},
            {"UCG", "Serine"},
            {"UAU", "Tyrosine"},
            {"UAC", "Tyrosine"},
            {"UGU", "Cysteine"},
            {"UGC", "Cysteine"},
            {"UGG", "Tryptophan"},
            {"UAA", "STOP"},
            {"UAG", "STOP"},
            {"UGA", "STOP"}
        };

        List<string> proteins = new List<string>();

        for (int i = 0; i < strand.Length; i += 3)
        {
            if (i + 3 > strand.Length)
                break;

            string codon = strand.Substring(i, 3);

            if (codonMap.TryGetValue(codon, out string amino))
            {
                if (amino == "STOP")
                {
                    break;
                }
                proteins.Add(amino);
            }
        }

        return proteins.ToArray();
    }
}