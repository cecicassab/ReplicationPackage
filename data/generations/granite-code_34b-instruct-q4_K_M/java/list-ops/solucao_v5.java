import java.util.ArrayList;
import java.util.List;
import java.util.function.BiFunction;
import java.util.function.Function;
import java.util.function.Predicate;

class ListOps {

    static <T> List<T> append(List<T> list1, List<T> list2) {
        List<T> appendedList = new ArrayList<>(list1);
        appendedList.addAll(list2);
        return appendedList;
    }

    static <T> List<T> concat(List<List<T>> listOfLists) {
        List<T> concatenatedList = new ArrayList<>();
        for (List<T> list : listOfLists) {
            concatenatedList.addAll(list);
        }
        return concatenatedList;
    }

    static <T> List<T> filter(List<T> list, Predicate<T> predicate) {
        List<T> filteredList = new ArrayList<>();
        for (T item : list) {
            if (predicate.test(item)) {
                filteredList.add(item);
            }
        }
        return filteredList;
    }

    static <T> int size(List<T> list) {
        return list.size();
    }

    static <T, U> List<U> map(List<T> list, Function<T, U> transform) {
        List<U> mappedList = new ArrayList<>();
        for (T item : list) {
            mappedList.add(transform.apply(item));
        }
        return mappedList;
    }

    static <T> List<T> reverse(List<T> list) {
        List<T> reversedList = new ArrayList<>(list);
        int size = list.size();
        for (int i = 0; i < size / 2; i++) {
            T temp = reversedList.get(i);
            reversedList.set(i, reversedList.get(size - i - 1));
            reversedList.set(size - i - 1, temp);
        }
        return reversedList;
    }

    static <T, U> U foldLeft(List<T> list, U initial, BiFunction<U, T, U> f) {
        U accumulator = initial;
        for (T item : list) {
            accumulator = f.apply(accumulator, item);
        }
        return accumulator;
    }

    static <T, U> U foldRight(List<T> list, U initial, BiFunction<T, U, U> f) {
        U accumulator = initial;
        for (int i = list.size() - 1; i >= 0; i--) {
            accumulator = f.apply(list.get(i), accumulator);
        }
        return accumulator;
    }

    private ListOps() {
        // No instances.
    }

}