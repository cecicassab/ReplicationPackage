class BracketChecker {

    private String expression;
    private Stack<Character> stack = new Stack<>();

    BracketChecker(String expression) {
        this.expression = expression;
    }

    boolean areBracketsMatchedAndNestedCorrectly() {
        for (char c : expression.toCharArray()) {
            if (c == '[' || c == '{' || c == '(') {
                stack.push(c);
            } else if (c == ']' || c == '}' || c == ')') {
                if (stack.isEmpty()) {
                    return false;
                }
                char openingBracket = stack.pop();
                if (!isMatchingPair(c, openingBracket)) {
                    return false;
                }
            }
        }
        return stack.isEmpty();
    }

    private boolean isMatchingPair(char c, char openingBracket) {
        if ((c == ']' && openingBracket == '[') || (c == '}' && openingBracket == '{') || (c == ')' && openingBracket == '(')) {
            return true;
        }
        return false;
    }

}