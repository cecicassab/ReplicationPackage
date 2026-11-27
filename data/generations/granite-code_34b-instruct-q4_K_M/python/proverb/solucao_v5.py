def proverb(items, qualifier=""):
    if len(items) == 0:
        return ""

    template = "For want of a {} the {} was lost."
    last_template = "And all for the want of a {}."

    result = []
    for i in range(len(items) - 1):
        result.append(template.format(items[i], items[i + 1]))

    result.append(last_template.format(items[0] + qualifier))
    return "\n".join(result)