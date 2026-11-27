def transpose(text):
    return "\n".join("".join(col) for col in zip(*text.splitlines()))