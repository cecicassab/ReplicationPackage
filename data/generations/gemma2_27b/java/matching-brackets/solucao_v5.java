import java.util.HashMap;
import java.util.Stack;

class BracketChecker {

    private String expression;

    BracketChecker(String expression) {
        this.expression = expression;
    }

    boolean areBracketsMatchedAndNestedCorrectly() {
        HashMap<Character, Character> bracketPairs = new HashMap<>();
        bracketPairs.put(')', '(');
        bracketPairs.put('}', '{');
        bracketPairs.put(']', '[');

        Stack<Character> bracketStack = new Stack<>();

        for (char c : expression.toCharArray()) {
            if (bracketPairs.containsValue(c)) {
                bracketStack.push(c);
            } else if (bracketPairs.containsKey(c)) {
                if (bracketStack.isEmpty() || bracketStack.pop() != bracketPairs.get(c)) {
                    return false;
                }
            }
        }

        return bracketStack.isEmpty();
    }
}