public static class ProteinTranslation
{
    public static string[] Proteins(string strand)
    {
        var proteins = new List<string>();
        var codons = new Queue<string>(strand.Match(new Regex(@"[AUG][UUA][UCA]")).Cast<Match>().Select(m => m.Value));

        while (codons.Any())
        {
            var codon = codons.Dequeue();

            if (codon == "AUG")
            {
                proteins.Add(Readmino(codons));
            }
        }

        return proteins.ToArray();
    }

    private static string Readmino(Queue<string> codons)
    {
        var codon = codons.Peek();

        if (codon == "UAA")
        {
            codons.Dequeue();
            return "STOP";
        }
        else if (codon == "UAG")
        {
            codons.Dequeue();
            return "STOP";
        }
        else if (codon == "UGA")
        {
            codons.Dequeue();
            return "STOP";
        }
        else
        {
            codons.Dequeue();
            return Amino(codon) + Readmino(codons);
        }
    }

    private static string Amino(string codon)
    {
        switch (codon)
        {
            case "AUG": return "Methionine";
            case "UUU": return "Phenylalanine";
            case "UUC": return "Phenylalanine";
            case "UUA": return "Leucine";
            case "UUG": return "Leucine";
            case "UCU": return "Serine";
            case "UCC": return "Serine";
            case "UCA": return "Serine";
            case "UCG": return "Serine";
            case "UAU": return "Tyrosine";
            case "UAC": return "Tyrosine";
            case "UGU": return "Cysteine";
            case "UGC": return "Cysteine";
            case "UGG": return "Tryptophan";
            default: throw new ArgumentException("Invalid codon: " + codon);
        }
    }
}