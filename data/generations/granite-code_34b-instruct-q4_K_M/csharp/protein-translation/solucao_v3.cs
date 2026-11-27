public static class ProteinTranslation
{
    public static string[] Proteins(string strand)
    {
        if (string.IsNullOrEmpty(strand) || strand.Length % 3 != 0)
        {
            return new string[0];
        }

        var proteins = new List<string>();
        var codons = strand.ToCharArray().Batch(3).Select(x => new string(x));

        foreach (var codon in codons)
        {
            if (codon == "AUG")
            {
                proteins.Add("Methionine");
            }
            else if (codon == "UUU" || codon == "UUC")
            {
                proteins.Add("Phenylalanine");
            }
            else if (codon == "UUA" || codon == "UUG")
            {
                proteins.Add("Leucine");
            }
            else if (codon == "UCU" || codon == "UCC" || codon == "UCA" || codon == "UCG")
            {
                proteins.Add("Serine");
            }
            else if (codon == "UAU" || codon == "UAC")
            {
                proteins.Add("Tyrosine");
            }
            else if (codon == "UGU" || codon == "UGC")
            {
                proteins.Add("Cysteine");
            }
            else if (codon == "UGG")
            {
                proteins.Add("Tryptophan");
            }
            else if (codon == "UAA" || codon == "UAG" || codon == "UGA")
            {
                break;
            }
        }

        return proteins.ToArray();
    }
}