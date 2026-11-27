def proverb(items, qualifier=""):
    if not items:
        return []
    
    proverbs = [f"For want of a {item} the {items[i+1]} was lost." for i, item in enumerate(items[:-1])]
    proverbs.append(f"And all for the want of a {qualifier}nail." if qualifier else "And all for the want of a nail.")
    
    return proverbs