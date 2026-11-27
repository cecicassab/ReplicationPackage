def proverb(items, qualifier=""):
    template = "For want of a {} the {} was lost."
    last_template = "And all for the want of a {}."
    if len(items) == 0:
        return ""
    if len(items) == 1:
        return last_template.format(items[0])
    return "\n".join(
        template.format(item, items[i + 1])
        for i, item in enumerate(items[:-1])
    ) + "\n" + last_template.format(items[-1]) + " " + qualifier