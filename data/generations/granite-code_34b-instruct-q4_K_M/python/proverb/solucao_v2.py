def proverb(items, qualifier=""):
    template = "For want of a {} the {} was lost."
    result = []
    for i in range(len(items) - 1):
        result.append(template.format(items[i], items[i + 1]))
    result.append(f"And all for the want of a {items[0]}.")
    if qualifier:
        result[-1] = result[-1].replace("want of", f"want of {qualifier}")
    return "\n".join(result)