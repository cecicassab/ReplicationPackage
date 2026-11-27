To solve this problem, we need to convert a given number into its English words representation. The number can be as large as 999,999,999,999, which is up to the trillions. The approach involves breaking down the number into manageable parts, converting each part into words, and then combining these parts with appropriate scale words (like thousand, million, etc.).

### Approach
1. **Break Down the Number**: Split the number into groups of three digits, starting from the right. Each group will be processed individually.
2. **Convert Three-Digit Groups**: For each group of three digits, convert it into words. This involves handling hundreds, tens, and units.
3. **Handle Two-Digit Numbers**: Numbers from 0-19 are directly mapped to their word equivalents. For numbers 20-99, we handle tens and units separately.
4. **Combine with Scale Words**: After converting each three-digit group into words, append the appropriate scale word (like thousand, million, etc.) based on the group's position.
5. **Combine All Parts**: Reverse the order of the processed groups to ensure the correct sequence and join them into a single string.

### Solution Code
```fsharp
module Say

let say (n: int) : string =
    let onesOrTeens = [| "zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine"; "ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen" |]
    let tens = [| "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety" |]
    let ones = [| "zero"; "one"; "two";