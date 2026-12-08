# Algorithms for different situations 
But they might me useful in other situations too.

## Contents
- [Contents](#contents)
- [Boyer–Moore and Boyer–Moore–Horspool algorithms](#boyermoore-and-boyermoorehorspool-algorithms)
  - [Boyer–Moore–Horspool algorithm](#boyermoorehorspool-algorithm)
  - [Boyer–Moore algorithm](#boyermoore-algorithm)


## Boyer–Moore and Boyer–Moore–Horspool algorithms
Main goal: search of a substring in string.
Profit: allows to skip several symbols (not checking each one).
Code example: [C# realization](/General/Algorithms/materials/SubStringSearch.cs)
### Boyer–Moore–Horspool algorithm
Boyer–Moore–Horspool is usually faster in practice for normal text searches, even though it has a slower worst-case time complexity.
#### Algorithm
- **Step 1**: *Build the Shift Table (Preprocessing)*: Create a table storing the exact jump distance for every character in the pattern except the last character (0 to m - 2).
  - Formula for pattern characters (0 to m - 2): `shift[char] = m - 1 - i` (if a character appears multiple times, the rightmost index before the end overwrites earlier ones).
  - Default for all other characters (including the last character if it doesn't appear earlier): `shift[default] = m - 1 - i`.
```
Example for P = "indeed" (m = 6):
- i (index 0) → 5 - 0 = 5
- n (index 1) → 5 - 1 = 4
- d (index 2) → 5 - 2 = 3 (index 5 is ignored!)
- e (index 4, overwrites index 3) → 5 - 4 = 1
- Any other character → 6
```
- **Step 2**: *Align and Compare Right-to-Left*:
  1. Align the start of the pattern P at text index s = 0.
  2. Compare P and T[s ... s + m - 1] from right to left (j = m - 1 down to 0).
  3. If all characters match, record a match at index s.

- **Step 3**: *Shift Using ONLY the Last Window Character*: Whether a mismatch happened at the end, in the middle, or you found a full match:
  1. Look at the character in the text currently lined up under the very last character of the pattern: lastWindowChar = T[s + m - 1].
  2. Advance s by shift[lastWindowChar].
  3. Repeat until s + m > T.Length.
#### Example
```
Index: 0 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15
Text:  a _ f r i e n d _ i n _ n e e d _ is _ a _ f r i e n d _ i n d e e d
Pat:   i n d e e d
                 ^ (Index 5 in Text is 'e'!)
Pat:     i n d e e d
                   ^ (Index 6 in Text is 'n')
Pat:             i n d e e d
                           ^ (In Text is 'n')
Pat:                     i n d e e d
                                   ^ (In Text is 'e')
Pat:                       i n d e e d
                               ^     ^ (miss-match at 'n', at the end 'd' in text is 'd')
Pat:                             i n d e e d
                                           ^ ('s')
Pat:                                         i n d e e d
                                                       ^ ('i')
Pat:                                                   i n d e e d
                                                                 ^ ('i')
Pat:                                                             i n d e e d 
                                                                    (found)
```

### Boyer–Moore algorithm
Boyer–Moore is faster on small alphabets with lots of repetition (like DNA sequences ACGT or binary data 010101), where Horspool degrades to O(n x m) worst-case time while Boyer–Moore stays linear O(n).
#### Main idea
When you are looking for a substring position you move the substring along the main string comparing characters from the end of substring. 2 rules are used to determine how far can our comparing move (how many characters can be skipped):
- **Bad Character Rule**: If the symbol of the substring and the symbol of the string differ.
  - If there is no instance of the symbol in  substring move the substring along the string for the `substring.MissMatchIndex + 1`.
    ```
    TEXT:     A B C X A B C D     => TEXT:     A B C X A B C D
    PATTERN:  A B C D             => PATTERN:          A B C D
                    ↑                                        ↑

    TEXT:     A B C X A B C D     => TEXT:     A B C X A B C D
    PATTERN:  A B M X             => PATTERN:        A B M X
                  ↑                                        ↑
    ```
  - If there is the instance of the symbol in the substring move the comparison point for the `Max(substring.MissMatchIndex - symbol.Last_position)` (`Max` is needed for the case when the next last position of the symbol in the substring is greater than current miss-match).
    ```
    TEXT:     A B C A B D     => TEXT:     A B C A B D
    PATTERN:  A B C D         => PATTERN:        A B C D
                    ↑                                  ↑

    TEXT:     A B C A B D         => TEXT:     A B C A B D
    PATTERN:  A B A B C D         => PATTERN:    A B A B C D            // 4 - 3 = 1
                      ↑                                    ↑                
    ```
- **Good Suffix Rule**: If a part of string an substring symbols already matched and then we got mismatch, the matching part is a *good suffix*.
  - If there is another occurrence of the good suffix int the substring: Shift the pattern so that the rightmost occurrence of the good suffix (that is not preceded by the same character that caused the mismatch) lines up with the current good suffix in the text.
    ```
    TEXT:     A B C Y D B C D K L M     => TEXT:     A B C Y D B C D K L M
    PATTERN:  Y B C D X B C D           => PATTERN:          Y B C D X B C D
                _____ ↑ _____                                              ↑

    TEXT:     A B C Y D D C D K L M     => TEXT:     A B C Y D D C D K L M
    PATTERN:  C D A C D A C D           => PATTERN:            C D A C D A C D
              ___   --- ↑ ___                                                ↑
    ```
  - No full occurrence of the good suffix exists in the substring: Look for the longest prefix of the pattern that is a suffix of the good suffix. Align that prefix with the end of the good suffix. 
    ```
    TEXT:     A B C Y D B C D K L M     => TEXT:     A B C Y D B C D K L M
    PATTERN:  C D C D M B C D           => PATTERN:              C D C D M B C D
              ===     ↑ __===                                                  ↑
    ```
  - If nothing matches, shift the pattern completely past the good suffix (skip all word).
    ```
    TEXT:     A B C Y D B C D K L M     => TEXT:     A B C Y D B C D K L M
    PATTERN:  A D C D M B C D           => PATTERN:                  A D C D M B C D
                      ↑ __===                                                      ↑                 
    ```

#### Life hacks
- A table of movement can be created for all the unique substring characters and all suffixes so they won't be calculated every time.
#### Steps
1. Take the text and pattern.
2. Align the pattern relative to the beginning of the text.
3. We start the comparison from the last character of the pattern.
4. If the symbols match, move the comparison point left.
5. If all the characters match, we have found a substring.
6. If there is a mismatch, we calculate the shift using two rules.
7. We choose the maximum of two shifts (symbol or suffix).
8. We repeat,until the pattern goes beyond the text.  

    ![Boyer–Moore](/General/Algorithms/media/Boyer_Moore.png "Example in Russian")
    - Example in this picture uses only **Bad Character Rule**.
