public static class ProteinTranslation
{
    public static string[] Proteins(string strand)
    {
        var codonTable = new Dictionary<string, string>()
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

        var proteins = new List<string>();
        for (int i = 0; i < strand.Length; i += 3)
        {
            string codon = strand.Substring(i, Math.Min(3, strand.Length - i));
            if (codonTable.ContainsKey(codon))
            {
                string aminoAcid = codonTable[codon];
                if (aminoAcid == "STOP")
                {
                    break;
                }
                proteins.Add(aminoAcid);
            }
        }

        return proteins.ToArray();
    }
}