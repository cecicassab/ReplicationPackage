def proverb(words, qualifier="nail"):
    output = []
    for i in range(len(words) - 1):
        output.append(f"For want of a {words[i]} the {words[i+1]} was lost.")
    output.append(f"And all for the want of a {qualifier}.")
    return "\n".join(output)