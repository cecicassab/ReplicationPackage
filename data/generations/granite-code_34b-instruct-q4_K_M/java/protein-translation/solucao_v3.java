import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class ProteinTranslator {

    List<String> translate(String rnaSequence) {
        List<String> proteins = new ArrayList<>();
        String current = "";
        for (int i = 0; i < rnaSequence.length(); i += 3) {
            current += rnaSequence.charAt(i);
            if (current.equals("AUG")) {
                proteins.add("Methionine");
                current = "";
            } else if (current.equals("UUU") || current.equals("UUC")) {
                proteins.add("Phenylalanine");
                current = "";
            } else if (current.equals("UUA") || current.equals("UUG")) {
                proteins.add("Leucine");
                current = "";
            } else if (current.equals("UCU") || current.equals("UCC") || current.equals("UCA") || current.equals("UCG")) {
                proteins.add("Serine");
                current = "";
            } else if (current.equals("UAU") || current.equals("UAC")) {
                proteins.add("Tyrosine");
                current = "";
            } else if (current.equals("UGU") || current.equals("UGC")) {
                proteins.add("Cysteine");
                current = "";
            } else if (current.equals("UGG")) {
                proteins.add("Tryptophan");
                current = "";
            } else if (current.equals("UAA") || current.equals("UAG") || current.equals("UGA")) {
                proteins.add("STOP");
                current = "";
            }
        }
        return proteins;
    }
}