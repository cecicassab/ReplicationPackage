def append(list1, list2):
    new_list = []
    for item in list1:
        new_list.append(item)
    for item in list2:
        new_list.append(item)
    return new_list

def concat(lists):
    result = []
    for lst in lists:
        for item in lst:
            result.append(item)
    return result

def filter(function, list):
    result = []
    for item in list:
        if function(item):
            result.append(item)
    return result

def length(list):
    count = 0
    for _ in list:
        count += 1
    return count

def map(function, list):
    result = []
    for item in list:
        result.append(function(item))
    return result

def foldl(function, list, initial):
    acc = initial
    for item in list:
        acc = function(acc, item)
    return acc

def foldr(function, list, initial):
    acc = initial
    for i in range(len(list)-1, -1, -1):
        item = list[i]
        acc = function(item, acc)
    return acc

def reverse(list):
    reversed_list = []
    for i in range(len(list)-1, -1, -1):
        reversed_list.append(list[i])
    return reversed_list