def is_paired(input_string):
    filtered = [c for c in input_string if c in '(){}[]']
    stack = []
    closing_to_opening = {')': '(', '}': '{', ']': '['}
    for char in filtered:
        if char in '({[':
            stack.append(char)
        else:
            if not stack:
                return False
            last_open = stack.pop()
            if last_open != closing_to_opening[char]:
                return False
    return len(stack) == 0