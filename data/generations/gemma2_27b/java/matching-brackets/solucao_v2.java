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

        Stack<Character> stack = new Stack<>();

        for (char c : expression.toCharArray()) {
            if (bracketPairs.containsValue(c)) {
                stack.push(c);
            } else if (bracketPairs.containsKey(c)) {
                if (stack.isEmpty() || stack.pop() != bracketPairs.get(c)) {
                    return false;
                }
            }
        }

        return stack.isEmpty();
    }
}