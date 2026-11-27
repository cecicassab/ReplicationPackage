using System;
using System.Collections.Generic;

public static class ProteinTranslation
{
    public static string[] Proteins(string strand)
    {
        Dictionary<string, string> codonToAminoAcid = new Dictionary<string, string>
        {
            { "AUG", "Methionine" },
            { "UUU", "Phenylalanine" }, { "UUC", "Phenylalanine" },
            { "UUA", "Leucine" }, { "UUG", "Leucine" },
            { "UCU", "Serine" }, { "UCC", "Serine" }, { "UCA", "Serine" }, { "UCG", "Serine" },
            { "UAU", "Tyrosine" }, { "UAC", "Tyrosine" },
            { "UGU", "Cysteine" }, { "UGC", "Cysteine" },
            { "UGG", "Tryptophan" },
            { "UAA", "STOP" }, { "UAG", "STOP" }, { "UGA", "STOP" }
        };

        List<string> proteins = new List<string>();
        for (int i = 0; i < strand.Length; i += 3)
        {
            string codon = strand.Substring(i, 3);
            if (codonToAminoAcid[codon] == "STOP")
            {
                break;
            }
            proteins.Add(codonToAminoAcid[codon]);
        }

        return proteins.ToArray();
    }
}