def proverb(*items, qualifier=None):
    lines = []
    for i in range(len(items) - 1):
        lines.append(f"For want of a {items[i]} the {items[i + 1]} was lost.")
    final_item = items[0]
    if qualifier:
        final_item = f"{qualifier} {final_item}"
    lines.append(f"And all for the want of a {final_item}.")
    return "\n".join(lines)