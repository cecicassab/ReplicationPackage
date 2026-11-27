def transpose(text):
    return '\n'.join(
        ' '.join(line[i] for line in text.splitlines())
        for i in range(max(len(line) for line in text.splitlines()))
    )