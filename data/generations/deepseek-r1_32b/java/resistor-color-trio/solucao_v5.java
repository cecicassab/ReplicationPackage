To solve this problem, we need to determine the resistance value of a resistor based on the colors of its bands. Each color corresponds to a specific digit, and the third band indicates the multiplier. The goal is to convert these colors into a numerical value and then express this value using the appropriate metric prefix (gigaohms, megaohms, kiloohms, or ohms).

### Approach
1. **Convert Colors to Digits**: Each color corresponds to a specific digit. For example, black is 0, brown is 1, and so on up to white, which is 9.
2. **Calculate Main Value**: The first two colors give the significant digits of the resistance value. For example, if the first two colors are orange and orange, the main value is 33.
3. **Determine Multiplier**: The third color indicates the multiplier, which is a power of 10. For example, red corresponds to 100 (10^2).
4. **Compute Total Resistance**: Multiply the main value by the multiplier to get the total resistance in ohms.
5. **Apply Metric Prefix**: Convert the total resistance into the largest possible metric unit (gigaohms, megaohms, kiloohms) if it fits exactly. If not, use ohms.

### Solution Code
```java
public class ResistorColorTrio {
    public String label(String[] colors) {
        int digit1 = colorToValue(colors[0]);
        int digit2 = colorToValue(colors[1]);
        int multiplier = colorToValue(colors[2]);
        
        long mainValue = (digit1 * 10) + digit2;
        long multiplierFactor = (long) Math.pow(10, multiplier);
        long totalOhms = mainValue * multiplierFactor;
        
        String[] suffixes = {"gigaohms", "megaohms", "kiloohms