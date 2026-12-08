# Algorithms for different situations 
But they might me useful in other situations too.

## Contents
- [Contents](#contents)
- [Boyer–Moore algorithm](#boyermoore-algorithm)

## Boyer–Moore algorithm
Main goal: search of a substring in string.
Profit: allows to skip several symbols (not checking each one).
### Main idea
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
  - If there is the instance of the symbol in the substring move the comparison point for the `substring.MissMatchIndex - symbol.Last_position`.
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

### Life hacks
- A table of movement can be created for all the unique substring characters and all suffixes so they won't be calculated every time.
### Steps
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
