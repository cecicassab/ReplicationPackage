import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class ProteinTranslator {

    List<String> translate(String rnaSequence) {
        List<String> protein = new ArrayList<>();
        String codon;
        for (int i = 0; i < rnaSequence.length() - 2; i += 3) {
            codon = rnaSequence.substring(i, i + 3);
            if (codon.equals("AUG")) {
                protein.add("Methionine");
            } else if (codon.equals("UUU") || codon.equals("UUC")) {
                protein.add("Phenylalanine");
            } else if (codon.equals("UUA") || codon.equals("UUG")) {
                protein.add("Leucine");
            } else if (codon.equals("UCU") || codon.equals("UCC") || codon.equals("UCA") || codon.equals("UCG")) {
                protein.add("Serine");
            } else if (codon.equals("UAU") || codon.equals("UAC")) {
                protein.add("Tyrosine");
            } else if (codon.equals("UGU") || codon.equals("UGC")) {
                protein.add("Cysteine");
            } else if (codon.equals("UGG")) {
                protein.add("Tryptophan");
            } else if (codon.equals("UAA") || codon.equals("UAG") || codon.equals("UGA")) {
                break;
            }
        }
        return protein;
    }
}