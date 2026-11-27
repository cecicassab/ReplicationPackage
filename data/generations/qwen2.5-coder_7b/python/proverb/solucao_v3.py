def proverb(items, qualifier=None):
    lines = [f"For want of a {item} the {items[i+1]} was lost." for i, item in enumerate(items[:-1])]
    if qualifier:
        lines.append(f"And all for the want of a {qualifier} {items[0]}.")
    else:
        lines.append(f"And all for the want of a {items[0]}.")
    return lines