import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class ProteinTranslator {

    List<String> translate(String rnaSequence) {
        Map<String, String> codonToAminoAcid = new HashMap<>();
        codonToAminoAcid.put("AUG", "Methionine");
        codonToAminoAcid.put("UUU", "Phenylalanine");
        codonToAminoAcid.put("UUC", "Phenylalanine");
        codonToAminoAcid.put("UUA", "Leucine");
        codonToAminoAcid.put("UUG", "Leucine");
        codonToAminoAcid.put("UCU", "Serine");
        codonToAminoAcid.put("UCC", "Serine");
        codonToAminoAcid.put("UCA", "Serine");
        codonToAminoAcid.put("UCG", "Serine");
        codonToAminoAcid.put("UAU", "Tyrosine");
        codonToAminoAcid.put("UAC", "Tyrosine");
        codonToAminoAcid.put("UGU", "Cysteine");
        codonToAminoAcid.put("UGC", "Cysteine");
        codonToAminoAcid.put("UGG", "Tryptophan");
        codonToAminoAcid.put("UAA", "STOP");
        codonToAminoAcid.put("UAG", "STOP");
        codonToAminoAcid.put("UGA", "STOP");

        List<String> protein = new ArrayList<>();
        for (int i = 0; i < rnaSequence.length(); i += 3) {
            String codon = rnaSequence.substring(i, Math.min(i + 3, rnaSequence.length()));
            String aminoAcid = codonToAminoAcid.get(codon);
            if (aminoAcid == null) {
                break; // Invalid codon, stop processing
            }
            if ("STOP".equals(aminoAcid)) {
                break; // STOP codon encountered, stop processing
            }
            protein.add(aminoAcid);
        }
        return protein;
    }
}