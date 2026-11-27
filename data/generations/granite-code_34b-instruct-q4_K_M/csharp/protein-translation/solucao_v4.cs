public static class ProteinTranslation
{
    public static string[] Proteins(string strand)
    {
        var codons = new Dictionary<string, string>
        {
            { "AUG", "Methionine" },
            { "UUU", "Phenylalanine" },
            { "UUC", "Phenylalanine" },
            { "UUA", "Leucine" },
            { "UUG", "Leucine" },
            { "UCU", "Serine" },
            { "UCC", "Serine" },
            { "UCA", "Serine" },
            { "UCG", "Serine" },
            { "UAU", "Tyrosine" },
            { "UAC", "Tyrosine" },
            { "UGU", "Cysteine" },
            { "UGC", "Cysteine" },
            { "UGG", "Tryptophan" },
            { "UAA", "STOP" },
            { "UAG", "STOP" },
            { "UGA", "STOP" }
        };

        var proteins = new List<string>();
        var i = 0;
        while (i < strand.Length)
        {
            var codon = strand.Substring(i, 3);
            if (codons.ContainsKey(codon))
            {
                if (codon == "UAA" || codon == "UAG" || codon == "UGA")
                {
                    break;
                }
                proteins.Add(codons[codon]);
                i += 3;
            }
            else
            {
                throw new ArgumentException("Invalid codon found in RNA strand");
            }
        }

        return proteins.ToArray();
    }
}