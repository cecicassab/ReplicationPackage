import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class ProteinTranslator {

    List<String> translate(String rnaSequence) {
        List<String> proteins = new ArrayList<>();
        String protein = "";
        for (int i = 0; i < rnaSequence.length(); i += 3) {
            String codon = rnaSequence.substring(i, i + 3);
            if (codon.equals("AUG")) {
                protein = "";
            } else if (codon.equals("UAA") || codon.equals("UAG") || codon.equals("UGA")) {
                proteins.add(protein);
                break;
            } else {
                protein += codonToAminoAcid(codon);
            }
        }
        return proteins;
    }

    private String codonToAminoAcid(String codon) {
        switch (codon) {
            case "UUU":
            case "UUC":
                return "F";
            case "UUA":
            case "UUG":
                return "L";
            case "UCU":
            case "UCC":
            case "UCA":
            case "UCG":
                return "S";
            case "UAU":
            case "UAC":
                return "Y";
            case "UGU":
            case "UGC":
                return "C";
            case "UGG":
                return "W";
            default:
                return "";
        }
    }
}