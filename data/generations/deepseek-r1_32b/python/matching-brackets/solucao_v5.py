def is_paired(input_string):
    stack = []
    opening = {'(', '{', '['}
    closing = {')': '(', '}': '{', ']': '['}
    for char in input_string:
        if char in opening:
            stack.append(char)
        elif char in closing:
            if not stack:
                return False
            last_open = stack.pop()
            if last_open != closing[char]:
                return False
    return len(stack) == 0