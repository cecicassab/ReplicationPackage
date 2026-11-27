def transpose(text):
    lines = text.splitlines()
    max_len = max(len(line) for line in lines)
    transposed = []
    for i in range(max_len):
        transposed_line = ''
        for line in lines:
            if i < len(line):
                transposed_line += line[i]
            else:
                transposed_line += ' '
        transposed.append(transposed_line)
    return '\n'.join(transposed)