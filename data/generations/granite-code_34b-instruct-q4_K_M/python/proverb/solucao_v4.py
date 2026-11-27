def proverb(items, qualifier=""):
    template = "For want of a {} the {} was lost."
    result = []
    for index, item in enumerate(items):
        if index == len(items) - 1:
            result.append(f"And all for the want of a {item}.")
        else:
            next_item = items[index + 1]
            result.append(template.format(item, next_item))
    return "\n".join(result) + f"\n{qualifier}"