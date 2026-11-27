import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class ProteinTranslator {

    List<String> translate(String rnaSequence) {
        List<String> result = new ArrayList<>();

        if (rnaSequence == null) {
            return result;
        }

        int length = rnaSequence.length();

        Map<String, String> codonMap = new HashMap<>();
        codonMap.put("AUG", "Methionine");
        codonMap.put("UUU", "Phenylalanine");
        codonMap.put("UUC", "Phenylalanine");
        codonMap.put("UUA", "Leucine");
        codonMap.put("UUG", "Leucine");
        codonMap.put("UCU", "Serine");
        codonMap.put("UCC", "Serine");
        codonMap.put("UCA", "Serine");
        codonMap.put("UCG", "Serine");
        codonMap.put("UAU", "Tyrosine");
        codonMap.put("UAC", "Tyrosine");
        codonMap.put("UGU", "Cysteine");
        codonMap.put("UGC", "Cysteine");
        codonMap.put("UGG", "Tryptophan");
        codonMap.put("UAA", "STOP");
        codonMap.put("UAG", "STOP");
        codonMap.put("UGA", "STOP");

        for (int i = 0; i < length; i += 3) {
            if (i + 3 > length) {
                break;
            }
            String codon = rnaSequence.substring(i, i + 3);
            String amino = codonMap.get(codon);
            if (amino == null) {
                continue;
            }
            if (amino.equals("STOP")) {
                break;
            }
            result.add(amino);
        }

        return result;
    }
}