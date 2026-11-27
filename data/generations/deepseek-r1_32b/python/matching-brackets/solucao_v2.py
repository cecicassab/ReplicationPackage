def is_paired(input_string):
    stack = []
    closing_to_opening = {')': '(', '}': '{', ']': '['}
    for char in input_string:
        if char in '({[':
            stack.append(char)
        elif char in closing_to_opening:
            if not stack:
                return False
            top = stack.pop()
            if top != closing_to_opening[char]:
                return False
    return len(stack) == 0