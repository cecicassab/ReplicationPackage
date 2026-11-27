import java.util.ArrayList;
import java.util.List;

class ProteinTranslator {

    List<String> translate(String rnaSequence) {
        List<String> proteins = new ArrayList<>();
        for (int i = 0; i < rnaSequence.length(); i += 3) {
            String codon = rnaSequence.substring(i, i + 3);
            if (codon.equals("UAA") || codon.equals("UAG") || codon.equals("UGA")) {
                break;
            }
            switch (codon) {
                case "AUG":
                    proteins.add("Methionine");
                    break;
                case "UUU":
                case "UUC":
                    proteins.add("Phenylalanine");
                    break;
                case "UUA":
                case "UUG":
                    proteins.add("Leucine");
                    break;
                case "UCU":
                case "UCC":
                case "UCA":
                case "UCG":
                    proteins.add("Serine");
                    break;
                case "UAU":
                case "UAC":
                    proteins.add("Tyrosine");
                    break;
                case "UGU":
                case "UGC":
                    proteins.add("Cysteine");
                    break;
                case "UGG":
                    proteins.add("Tryptophan");
                    break;
                default:
                    break;
            }
        }
        return proteins;
    }
}