To solve this problem, we need to convert a given set of three color codes into their corresponding resistance value in ohms, and then express this value using the appropriate metric prefix if it exceeds certain thresholds. The metric prefixes considered are tera, giga, mega, kilo, and the base unit ohms.

### Approach
1. **Color to Value Mapping**: Each color corresponds to a specific digit. We use a predefined mapping to convert each color code into its respective digit.
2. **Calculate Main Value**: The first two colors are used to form a two-digit number, which represents the main value of the resistance.
3. **Calculate Exponent**: The third color determines the exponent, which is used to scale the main value by a power of 10.
4. **Compute Total Ohms**: Multiply the main value by 10 raised to the power of the exponent to get the total resistance in ohms.
5. **Determine Metric Prefix**: Check the total resistance against predefined thresholds to determine the appropriate metric prefix (tera, giga, mega, kilo, or none).
6. **Format the Result**: Convert the total resistance into the appropriate unit using the determined metric prefix and format the result as a string.

### Solution Code
```fsharp
module ResistorColorTrio

let