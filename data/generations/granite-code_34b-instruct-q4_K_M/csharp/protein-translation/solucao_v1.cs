public static class ProteinTranslation
{
    public static string[] Proteins(string strand)
    {
        var proteins = new List<string>();
        var codons = new Queue<string>(strand.Match(new Regex(".{1,3}")));

        while (codons.Any())
        {
            var codon = codons.Dequeue();

            if (codon == "UAA")
            {
                break;
            }

            if (codon == "UAG")
            {
                break;
            }

            if (codon == "UGA")
            {
                break;
            }

            proteins.Add(AminoAcid(codon));
        }

        return proteins.ToArray();
    }

    private static string AminoAcid(string codon)
    {
        switch (codon)
        {
            case "AUG":
                return "Methionine";
            case "UUU":
            case "UUC":
                return "Phenylalanine";
            case "UUA":
            case "UUG":
                return "Leucine";
            case "UCU":
            case "UCC":
            case "UCA":
            case "UCG":
                return "Serine";
            case "UAU":
            case "UAC":
                return "Tyrosine";
            case "UGU":
            case "UGC":
                return "Cysteine";
            case "UGG":
                return "Tryptophan";
            default:
                throw new ArgumentException("Invalid codon: " + codon);
        }
    }
}