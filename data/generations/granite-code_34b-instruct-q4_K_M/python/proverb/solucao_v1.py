def proverb(items, qualifier=""):
    template = "For want of a {} the {} was lost."
    proverb_lines = [template.format(item, items[i + 1]) for i, item in enumerate(items[:-1])]
    proverb_lines.append("And all for the want of a {}.".format(items[0]))
    if qualifier:
        proverb_lines[-1] = proverb_lines[-1].replace("want of", f"want of {qualifier}")
    return "\n".join(proverb_lines)