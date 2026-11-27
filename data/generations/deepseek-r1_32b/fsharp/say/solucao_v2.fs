To solve this problem, we need to convert a given number into its English word representation. The number can range from 0 up to 999,999,999,999, which includes handling up to trillions. The solution involves breaking down the number into manageable parts and converting each part into words, then combining these parts with appropriate scale words (like thousand, million, etc.).

### Approach
1. **Break Down the Number**: Split the number into groups of three digits, starting from the least significant digits. Each group can be processed separately.
2. **Convert Each Group**: For each group of three digits, convert it into words. This involves handling hundreds, tens, and ones places.
3. **Handle Scales**: After converting each group, append the appropriate scale word (like thousand, million, etc.) based on the group's position.
4. **Combine Results**: Combine the converted words of all groups into a single string, ensuring the correct order and formatting.

### Solution Code
```fsharp
module Say

let convertOneDigit (n: int64) : string =
    match n with
    | 0L -> ""
    | 1L -> "one"
    | 2L -> "two"
    | 3L -> "three"
    | 4L -> "four"
    | 5L -> "five"
    | 6L -> "six"
    | 7L -> "seven"
    | 8L -> "eight"
    | 9L -> "nine"
    | 10L -> "ten"
    | 11L -> "eleven"
    | 12L -> "twelve"
    | 13L -> "thirteen"
    | 14L -> "fourteen"
    | 15L -> "fifteen"
    | 16L -> "sixteen"
    | 17L -> "seventeen"
    | 18L -> "eighteen"
    | 19L -> "nineteen"
    | _ -> ""

let convertTens (n: int64) : string =
    match n with
    | 2L -> "twenty"
    |