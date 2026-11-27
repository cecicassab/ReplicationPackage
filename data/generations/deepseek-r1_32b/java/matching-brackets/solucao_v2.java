import java.util.ArrayDeque;
import java.util.Deque;
import java.util.HashMap;
import java.util.Map;

class BracketChecker {

    private String expression;
    private static final Map<Character, Character> BRACKETS;

    static {
        BRACKETS = new HashMap<>();
        BRACKETS.put(')', '(');
        BRACKETS.put('}', '{');
        BRACKETS.put(']', '[');
    }

    BracketChecker(String expression) {
        this.expression = expression != null ? expression : "";
    }

    boolean areBracketsMatchedAndNestedCorrectly() {
        Deque<Character> stack = new ArrayDeque<>();
        for (char c : expression.toCharArray()) {
            if (c == '(' || c == '{' || c == '[') {
                stack.push(c);
            } else if (c == ')' || c == '}' || c == ']') {
                if (stack.isEmpty()) {
                    return false;
                }
                char expected = BRACKETS.get(c);
                char actual = stack.pop();
                if (actual != expected) {
                    return false;
                }
            }
        }
        return stack.isEmpty();
    }
}