import java.util.HashMap;
import java.util.Map;
import java.util.Stack;

class BracketChecker {

    private String expression;

    BracketChecker(String expression) {
        this.expression = expression;
    }

    boolean areBracketsMatchedAndNestedCorrectly() {
        Map<Character, Character> bracketPairs = new HashMap<>();
        bracketPairs.put(')', '(');
        bracketPairs.put('}', '{');
        bracketPairs.put(']', '[');

        Stack<Character> bracketStack = new Stack<>();

        for (char character : expression.toCharArray()) {
            if (bracketPairs.containsValue(character)) {
                bracketStack.push(character);
            } else if (bracketPairs.containsKey(character)) {
                if (bracketStack.isEmpty() || bracketStack.pop() != bracketPairs.get(character)) {
                    return false;
                }
            }
        }

        return bracketStack.isEmpty();
    }
}