import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class ProteinTranslator {

    List<String> translate(String rnaSequence) {
        Map<String, String> codonToAminoAcidMap = new HashMap<>();
        codonToAminoAcidMap.put("AUG", "Methionine");
        codonToAminoAcidMap.put("UUU", "Phenylalanine");
        codonToAminoAcidMap.put("UUC", "Phenylalanine");
        codonToAminoAcidMap.put("UUA", "Leucine");
        codonToAminoAcidMap.put("UUG", "Leucine");
        codonToAminoAcidMap.put("UCU", "Serine");
        codonToAminoAcidMap.put("UCC", "Serine");
        codonToAminoAcidMap.put("UCA", "Serine");
        codonToAminoAcidMap.put("UCG", "Serine");
        codonToAminoAcidMap.put("UAU", "Tyrosine");
        codonToAminoAcidMap.put("UAC", "Tyrosine");
        codonToAminoAcidMap.put("UGU", "Cysteine");
        codonToAminoAcidMap.put("UGC", "Cysteine");
        codonToAminoAcidMap.put("UGG", "Tryptophan");
        codonToAminoAcidMap.put("UAA", "STOP");
        codonToAminoAcidMap.put("UAG", "STOP");
        codonToAminoAcidMap.put("UGA", "STOP");

        List<String> proteins = new ArrayList<>();
        for (int i = 0; i < rnaSequence.length(); i += 3) {
            String codon = rnaSequence.substring(i, i + 3);
            String aminoAcid = codonToAminoAcidMap.get(codon);
            if (aminoAcid == null) {
                break;
            }
            if (aminoAcid.equals("STOP")) {
                break;
            }
            proteins.add(aminoAcid);
        }
        return proteins;
    }
}