import java.util.ArrayList;
import java.util.List;

class ProteinTranslator {

    List<String> translate(String rnaSequence) {
        List<String> proteins = new ArrayList<>();
        String[] codons = rnaSequence.split("(?<=\\G.{3})");
        
        for (String codon : codons) {
            if (codon.equals("AUG")) {
                proteins.add("Methionine");
            } else if (codon.matches("UUU|UUC")) {
                proteins.add("Phenylalanine");
            } else if (codon.matches("UUA|UUG")) {
                proteins.add("Leucine");
            } else if (codon.matches("UCU|UCC|UCA|UCG")) {
                proteins.add("Serine");
            } else if (codon.matches("UAU|UAC")) {
                proteins.add("Tyrosine");
            } else if (codon.matches("UGU|UGC")) {
                proteins.add("Cysteine");
            } else if (codon.equals("UGG")) {
                proteins.add("Tryptophan");
            } else if (codon.matches("UAA|UAG|UGA")) {
                break;
            }
        }
        
        return proteins;
    }
}