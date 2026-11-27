def is_paired(input_string):
    stack = []
    matching_bracket = {')': '(', '}': '{', ']': '['}
    
    for char in input_string:
        if char in matching_bracket.values():
            stack.append(char)
        elif char in matching_bracket.keys():
            if stack == [] or matching_bracket[char] != stack.pop():
                return False
    
    return stack == []