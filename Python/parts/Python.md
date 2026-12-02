# Python 

## Contents




## Other info
### [Interpreter](General_info.md#interpreter)
### [Code style](General_info.md#code-style)

## General
### Comparison
```python
a = 5

print(a <= 10 and a > 0)                #True
print(a <= 10 or a < 0)                 #True
print(0 < a <= 10)                      #True
print(a % 3 == 0 or a % 2 == 0)         #False
print(a % 3 != 0 or a % 2 != 0)         #True
print(not (a % 3 == 0 or a % 2 == 0))   #True
```
- Instead of *&&* and *||* are used *and* and *or*.
- Operator's priority:
    |Operator| Priority|
    |---|---|
    |or|1|
    |and|2|
    |not|3|
  - The Highest priority goes first.

### Conditions
- Condition blocks are defined by **4 spaces**.
- *<* and *>* works faster than *<=* or *>=*.
```python
z = float(input("Enter z: "))
if z < 5 and z > 0:
    print("z is less than 5")
    print("z is positive")
elif 5 <= z <= 10:
    print("z is greater or equal to 5 and less or equal to 10")
    print("do something else here")
elif z > 10:
    print("z is greater than 10")
else:
    print("z is less than 0 or equal to 0")
print("end of block here")
```
#### Ternary operator 
```python
z = float(input("Enter a: "))
z = float(input("Enter b: "))
res = a if a > b else b
print(res)                  # largest number

s = 'python'
par = 'upper'
s = s.upper() if par == 'upper' else s.lower()
print(s)                    # PYTHON

a = 5
b = 8
arr = [1,2,a if (a>b) else b, 6, 7]
print(arr)                  # [1, 2, 8, 6, 7]

line = "a - " + ("even" if a%2 == 0 else "odd") + " number"
print(line)                 # a - odd number
```

### Loops
- **while**
    ```python
    i = -1
    while i <= N and i <= 100:
        i += 1
        if a[i] % 2 == 0
            continue
        s += a[i]
        if s % 5 == 0
            print (s)
        if s == 999
            break
    else:       # will be executed if the loop was exited correctly (not with "break")
        print("all elements or first 100 elements was checked")
    ```
  - **for**
    ```python
    d = [1,2,3,4,5]
    for i in d:
        print(i)
        i = 0       # i only reference elements of the array so you can't change it that way
    print(d)        # [1, 2, 3, 4, 5]

    for i in range(len(d)):
        d[i] = 0
    print(d)        # [0, 0, 0, 0, 0]

    for x in "python":
        print(x)
    ```
    - Checkout: [Enumerate](#enumerate)

### Iterator
Allows going through iterable objects one by one once in one direction.
```python
s = "python"
l = [5, 3, true, -5.5]
r = range(5)
i = 5

it = iter(s)
print(next(it))         # p
print(next(it))         # y

it = iter(l)
print(next(it))         # 5
print(next(it))         # 3
print(next(it))         # true
print(next(it))         # -5.5  
print(next(it))         # Error
it = iter(l)
print(next(it))         # 5 

print(next(r))          # 0
print(next(r))          # 1
print(next(r))          # 2
print(next(r))          # 3
print(next(r))          # 4 
print(next(r))          # Error 

it = iter(i)            # Error
```
- `for x in range(5)` - cycle `for` when used this way basically use iterators too.


## Variables
### Types
Python is [dynamically typed language](/General/Dictionaty.md#dynamically-typed-languages).

***Example***:
```python
a=7
print(type(a))      # <class 'int'>
a=4.5
print(type(a))      # <class 'float'>
a="Hello"
print(type(a))      # <class 'str'>
```
- ```type(...)``` allows to get the type of the variable.

#### Changeable vs Unchangeable
| Category          | Immutable (Unchangeable)                  | Mutable (Changeable)              |
|-------------------|-------------------------------------------|-----------------------------------|
| **Numeric**       | `int`, `float`, `complex`                 | -                                 |
| **Boolean**       | `bool`                                    | -                                 |
| **Sequences**     | `str`, `tuple`(кортеж), `bytes`           | `list`, `bytearray`               |
| **Sets**          | `frozenset`                               | `set`                             |
| **Mappings**      | -                                         | `dict` (not keys)                 |
| **Others**        | `NoneType` (`None`)                       | User-defined class instances      |   
* Immutable: Once created, the object's value cannot be modified. Operations that appear to "change" them actually create a new object (e.g., `s = s + "world"` creates a new string).
* Mutable: The object's content can be changed in place without creating a new object (e.g., `lst.append(42)` modifies the list directly).
* Most custom classes are mutable by default (you can add/change attributes).
* Tuples (кортежи) are immutable, but if they contain mutable objects (e.g., lists), those inner objects can still be modified.
* *frozenset* is the immutable version of set.

#### Type casting
- **To numbers**:
    ```python
    a = 5.8     #5.8    --> float
    b = int(a)  #5      --> int
    #*

    a = "5"     #"5"    --> str
    b = int(a)  #5      --> int
    # but
    a = "5.5"   #"5.5"  --> str
    b = int(a)  #error
    b=float(a)  #5.5    --> float
    #*
    ```
    - Can truncate numbers.
    - Can cast numbers from strings, but only if the format is correct (for int there must be only digits).

- **To strings**:
    ```python
    a = 5
    b = "Answer = "
    c = b + str(a)  #Answer = 5
    c = str(55.5)   #"55.5"
    c = str(True)   #"True"
    ```

### References
- Any variable is a reference to the data.
    ```python
    a=5
    b=a         # reference the same object (does not copy data into new one)
    ``` 
- Every object has an ID:
    ```python
    a=5
    b=a
    print (id(a), id(b))  # will get two identical numbers

    a=55    
    b=a 
    print(a)        # 55
    print(b)        # 55
    print(id(a))    # 11757416       
    print(id(b))    # 11757416    

    a-=5
    print(a)        # 50
    print(b)        # 55
    print(id(a))    # 11757256
    print(id(b))    # 11757416
    ```

#### Multiple assignment     
Other names: **unpacking assignment**, **simultaneous assignment**, **tuple unpacking**, **множественное присваивание**.

***Example***:
```python
# "multiple assignment"
a, b = 10, 20
print(a, b)         # 10 20

a, b = b, a
print(a, b)          # 20 10

# "tuple unpacking"
x, y, z = (1, 2, 3)
print(x, y, z)      # 1 2 3

# "unpacking assignment" (официальный термин в документации)
first, *middle, last = [10, 20, 30, 40, 50]
print(first, middle, last)          # 10 [20, 30, 40] 50 
```

## Input && Output 

### Output
#### `Print` parameters
```python
a=5
b=6.5
print(a,b)              # 5 6.5
print(a,b, sep=" | ")   # 5 | 6.5
#* 

print("Hello")
print("world")
# Hello
# world
print("Hello", end=" ")
print("world")
# Hello world
#*

print("*" * 5)          # *****
#**
```
- **\***:
  - ```sep``` - sets the separator between arguments (default is space);
  - ```end``` - sets parameter to the end on print (default is new line ('\n')).
- **\*\***: checkout [strings](#strings).

#### `Print` formatting (f-strings)
```python
x=5.5
y=-25
# Old style
print("Point coordinates: x = ", x, "; y = ", y)          # Point coordinates: x =  5.5; y =  -25
print("Point coordinates: x = ", x, "; y = ", y, seg="")  # Point coordinates: x = 5.5; y = -25
# F - string style (python 3.6+)
print(f"Point coordinates: x = {x}; y = {y}")           # Point coordinates: x = 5.5; y = -25
```

### Input
```input()``` allows reading data from standard input stream (console by default).
- Returning data is a **string** by default. This can be changed by [type casting](#type-casting).
    ```python
    a = input()         # writing: -12345
    print(type(a))      # <class 'str'>
    b = abs(a)          #error

    a = int(input())    # writing: -12345
    print(type(a))      # <class 'int'>
    b = abs(a)          #12345

    a = int(input())    # writing: -123.45  --> error
    a = float(input())  # writing: -123.45  --> a = -123.45     --  float
    ```

***Example***:
```python
a = float(input())
b = float(input())
print("Perimeter =", 2 * (a + b))
# console:
# 5.5 44 
# !ERROR!

# console:
# 5.5
# 44
# Perimeter = 99.0

a = float(input("Enter a: "))
b = float(input("Enter b: "))
print("Perimeter =", 2 * (a + b))
# console:
# Enter a: 5.5
# Enter b: 44
# Perimeter = 99.0

a, b = map(float, input("Enter a and b: ").split())
print("Perimeter =", 2 * (a + b))
# console:
# Enter a and b: 5.5 44
# Perimeter = 99.0
```


## Math
### Simple Calculus
```python
a = 2 + 3       #5      --> int
a = 2 + 3.0     #5.0    --> float
a = 2 + 3.5     #5.5    --> float
a = 5 * 6       #30     --> int
a = 6 * 2.5     #15.0   --> float
a = 8 / 2       #4.0    --> float
a = 3 / 6       #0.5    --> float

a = 8 // 2      #4      --> int
a = 7 // 2      #3      --> int     --> floor division
a = -7 // 2     #-4     --> int     --> floor division

a = 7 % 2       #1      --> int
a = 9 % 5       #4      --> int
a = -9 % 5      #1      --> int     --> remainder from negative number rule
a = 9 % -5      #-1     --> int     --> remainder from dividing by negative number rule
a = -9 % -5     #-4     --> int     --> remainder from dividing negative number by negative number rule

a = 2 ** 0      #1      --> int
a = 2 ** 3      #8      --> int
a = 25 ** 0.5   #5.0    --> float
a = 3 ** 3 ** 2 #19683  --> int     --> the only operation that goes from right to left

a = 27 ** 1/3   #9.0    --> float   --> operation priority
a = 27 ** (1/3) #3.0    --> float
a = 2 + 3 * 5   #17     --> int
a = 32 / 4 * 2  #16.0   --> float

a = 5           #5
a += 1          #6
a -= 2          #4
a *= 3          #12
a /= 2          #6.0
```

### Math functions
### Basic math functions
Are included by default:
```python
abs(-5)                     #5
abs(5)                      #5
abs(-5.6)                   #5.6

min(1, 2, 3)                #1
min(-55.5, -4, 0, -25, 100) #-55.5
min(5)                      #error


max(1, 2, 3)                #3
max(-55.5, -4, 0, -25, 100) #100
max(5)                      #error

pow(6,2)                    #36
pow(27, 1/3)                #3.0

round(0.3)                  #0
round(0.7)                  #1
round(0.5)                  #0
round(1.5)                  #2
round(10.5)                 #10
round(10.5000000001)        #11
round(11.5)                 #12
#*

round(7.8766, 2)            #7.88
round(7.8766, 3)            #7.877
round(7.8766, 4)            #7.8766
round(7.8766, 5)            #7.8766
round(7.8766, -1)           #10.0
round(787.66, -2)           #800.0
round(787.66, -1)           #790.0
```
- Python uses banker's rounding (round half to even).

#### Math module functions
Functions imported by "math" module:
```python
import math

math.ceil(5.2)              #6
math.ceil(5.8)              #6
math.ceil(-5.2)             #-5

math.floor(5.2)             #5
math.floor(5.8)             #5
math.floor(-5.2)            #-6

math.trunc(5.2)             #5
math.trunc(5.8)             #5
math.trunc(-5.2)            #-5
#*

math.factorial(5)            #120
math.factorial(0)            #1
math.factorial(1)            #1
math.factorial(-1)           #error

math.log2(8)                 #3.0
math.log10(100)              #2.0
math.log(2.7)                #0.9932517730102834 --> natural logarithm 
math.log(27, 3)              #3.0
math.log(8, 2)               #3.0
math.log(100, 10)            #2.0

math.sqrt(9)                 #3.0

math.sin(0)                  #0.0
math.sin(math.pi/2)          #1.0
math.sin(3.14/2)             #0.9999996829318346
etc.

a = math.pi                  #3.141592653589793
b = math.e                   #2.718281828459045
```
- [Type casting](#type-casting) works the same way and is used way more often.

## Strings
Unchangeable type.
### General
Operators: **+**, **\***.
```python
s1 = "Line"
s2 = 'Line too'

text1 = ''' Many line text is
a text with many lines
because text is longer with longer
lines.'''                               # /n at the ends of the lines are included

s3 = s1 + ' ' + s2                       # Line Line too
s4 = s1 + 5                              # error
s4 = s1 + str(5)                         # Line5
#*

s5 = s1 * 5                             # LineLineLineLineLine
s5 = s1 * 5.5                           # error

st = "path\to\my\file.txt"
print(st)            # path    o\my            ile.txt
st = "path\\to\\my\\file.txt"
print(st)          # path\to\my\file.txt
st = r"path\\to\\my\\file.txt"
print(st)         # path\\to\\my\\file.txt
st = r"path\to\my\file.txt"
print(st)         # path\to\my\file.txt
#*
```
- Use [type casting](#type-casting) to transform any data into string
- ```r``` before string making that string raw (aka special symbols will not be interpreted).

### Indexing
Operator **[]**.
```python
s1 = "Line"
s1[0]                           # L
s1[1]                           # i
s1[4]                           # error
s1[-1]                          # e
s1[-2]                          # n
s1[-6]                          # error
#*
"My Line"[3]                    # L
s1[1:3]                         # in
s1[1:]                          # ine
s1[:3]                          # Lin
s1[:]                           # Line  
s1[1:-2]                        # in
s1[-2:1]                        # ''    #empty string
#*

s2 = "I love python"
s2[2:-3:2]                      # 'lv y'
s2[2::3]                        # 'leyo'
s2[2::2]                        # 'lv yhn'
s2[::4]                         # 'Ivyn'
s2[::-1]                        # 'nohtyp evol I'
s2[-2:-7:-1]                    # 'ohtyp'
s2[-7:-2:-1]                    # ''
s2[::-3]                        # 'nt oI'

s1[0] = 'H'                     # error
s6 = 'l' + s1[1:]               # line
#*
```
- Negative indexes allow counting elements from the end of the string.
- Taking a segment of a string:
  -  ```s[n:m]``` works like **[n, m)** (*m* is not included);
  -  if the edges of the segment are not set, they are set automatically as string edges.
- Strings are **unchangeable** data type (aka. you can only create a new string, not change the old one).


### Comparison
Operators: **==**, **!=**, **>**, **>=**, **<**, **<=**.
```python
print(s1 == 'Line')                     #True
print(s1 == 'line')                     #False
print(s1 != 'Line ')                    #True

print("abc" < "abd")                    #True
print("abc" > "abd")                    #False
print("abc" > "abc")                    #False
print("abc" >= "abc")                   #True
print("abc" > "Abc")                    #True
#*
```
- `>` and `<` use lexicographic (лексикографическое) comparison - compare each latter, the one earlier in the alphabet (ASCII) is smaller.


### Service functions, operators, methods
#### `str()`
Check out [type casting](#type-casting).

#### `len()`
Calculate length of the string.
```python
len('hello')        #5
len('')             #0
```

#### `in`
Check if one string is in another (operator).
```python
print('lab' in 'matlabkomabsamabtolib')     #True
print('aaa' in 'matlabkomabsamabtolib')     #False
print('lab' not in 'matlabkomabsamabtolib') #False
print('aaa' not in 'matlabkomabsamabtolib') #True
```

#### `ord()`
Returns a number representing the decimal Unicode code (ASCII code) of a specified character.
```python
print(ord('A'))     #65
```

#### `upper()` and `lower()`
```python
s = 'python'
print(s.upper())    #PYTHON
print(s)            #python
print(s.upper)      #<built-in method upper of str object at 0x7f51b6bac0f0>
s = 'PYTHON'
print(s.lower())    #python
```

#### `count()`, `find()`, `rfind()` and `index()`
- **count()** - counting amount of substrings in string.
- **find()** - finding the substring in string (if there is none, return ```-1```).
- **rfind()** - same as **find()**, but goes from the end of the string.
- **index()** - same as **find()**, but if there is no substrings found returns ```ValueError```.

```python
s = "I love python! Python that is a programming language. Snake python is nice too though."

print(s.count('python'))            # 2
print(s.count('Python'))            # 1
print(s.count('python',2))          # 2
print(s.count('python',2,14))       # 1
print(s.count('python',2,13))       # 1
print(s.count('python',2,12))       # 0
print(s.count('python',2,100))      # 2

print(s.find('Python'))             # 15
print(s.find('python'))             # 7
print(s.find('python',0,4))         # -1
print(s.find('python',14))          # 60
print(s.find('python',14,1004))     # 60
print(s.find('python',14,65))       # -1
print(s.find('python',14,66))       # 60
print(s.find('pithon'))             # -1

print(s.rfind('Python'))            # 15
print(s.rfind('python'))            # 60
print(s.rfind('python',0,4))        # -1
print(s.rfind('python',0,15))       # 7
print(s.rfind('python',14))         # 60
print(s.rfind('python',14,1004))    # 60
print(s.rfind('python',14,65))      # -1
print(s.rfind('python',14,66))      # 60

print(s.index('python'))            # 7
print(s.index('pithon'))            # ValueError: substring not found
```

#### `replace()`
Replacing substrings.
- Can the amount of replacements be set (```-1``` - unlimited).
```python
s = "Banana Republic"

print(s.replace('a','o'))       # Bonono Republic
print(s)                        # Banana Republic    
print(s.replace('a','o',1))     # Bonana Republic
print(s.replace('a','o',2))     # Bonona Republic
print(s.replace('a','o',3))     # Bonono Republic
print(s.replace('a','o',-1))    # Bonono Republic
print(s.replace('A','o'))       # Banana Republic
print(s.replace('A',''))        # Banana Republic
```

#### `isalpha()`, `isdigit()`, `isalnum()`
```python
s = "Banana"
print(s.isalpha())      # True
print(s.isdigit())      # False
print(s.isalnum())      # True
s = "Banana or not"
print(s.isalpha())      # False
s = '123'
print(s.isalpha())      # False
print(s.isdigit())      # True
print(s.isalnum())      # True
s = '123.5'
print(s.isdigit())      # False
print(s.isalnum())      # False
s = '-123'
print(s.isdigit())      # False
print(s.isalnum())      # False
s = '123 '
print(s.isdigit())      # False
print(s.isalnum())      # False
s = '123a'
print(s.isdigit())      # False
print(s.isalnum())      # True
```
#### `rjust()`, `ljust()`, `center()`
- **rjust()** - add symbols (default:" ") to the beginning of the string, so it will have the set length.
- **ljust()** - add symbols (default:" ") to the end of the string, so it will have the set length.
- **center()** - add symbols (default:" ") to the beginning and end of the string, so it will have the set length.
```python
s1 = "Banana"     
s2 = '123'
print(s1.rjust(2))          # Banana
print(s1.rjust(10))         #     Banana
print(s2.rjust(5, '0'))     # 00123
print(s2.rjust(5, '00'))    # ERROR

print(s1.ljust(10,'*'))     # Banana****

print(s1.center(10,'&'))    # &&Banana&&
print(s1.center(11,'&'))    # &&&Banana&&
```

#### `split()` and `join()`
- **split()** - sprits the string into substrings according to separator (default:" ").
- **join()** - join strings putting separator between them.
```python
s = "He stand up to the crowed, walked to the door, get to the street and drove to his work."

print(s.split(','))
# ['He stand up to the crowed', ' walked to the door', ' get to the street and drove to his work.']
print(s.split('to'))
# ['He stand up ', ' the crowed, walked ', ' the door, get ', ' the street and drove ', ' his work.']

s = "1,  2,3,4   ,5, 6, 7,   8,    9"
d = s.replace(" ","").split(',')
print(d)
# ['1', '2', '3', '4', '5', '6', '7', '8', '9']

print(", ".join(d))             # 1, 2, 3, 4, 5, 6, 7, 8, 9
print("".join(d))               # 123456789

s = "John Johnson Riverside"
print(", ".join(s.split()))     # John, Johnson, Riverside
```

#### `strip()` and `rstrip()` and `lstrip()`
Removes spaces, new lines, tabs etc for strings.
- **strip()** - both sides.
- **rstrip()** - right side.
- **lstrip()** - left side.
```python
s = "\t      \n\n\t\t ME \t\t\n\n      \n\n"

s.strip()           # ME
s.rstrip()          # \t      \n\n\t\t ME
s.lstrip()          # ME \t\t\n\n      \n\n
```

### Formatted strings  
#### `format()`
```python
st = "Uncle {0} is {1} years old. {0} lives in {2}."
a = "Ben"
b = 55
c = "Japan"
print(st.format(a,b,c))
# Uncle Ben is 55 years old. Ben lives in Japan.


sg = "Mayor {Name} is {Age} years old. {Name} Works in {job}."
a = "Samantha"
b = 35
c = "SG"
print(sg.format(Name=a,Age=b,job=c))
# Mayor Samantha is 35 years old. Samantha Works in SG.
```

#### f-strings
- Works with Python 3.6+.
- Read more at [PEP 498](https://peps.python.org/pep-0498/)
```python
name = "Samantha"
age = 5
job = "sg"
sg = f"Mayor {name} is {age*7} years old. {name} Works in {job.upper()}."
print(sg)
# Mayor Samantha is 35 years old. Samantha Works in SG.
```

## Lists
Ordered collection of elements.
- Changeable type.
### General
```python
marks = [5,4,3,2,1]
marks[3]                                # 2
marks[-1]                               # 1
marks[1:3]                              # [4,3]
marks[:3]                               # [5,4,3]
marks[1:-1]                             # [4, 3, 2]
marks[5]                                # error

marks[0] = 10
marks                                   # [10, 4, 3, 2, 1]
marks[3] = "word"
marks[1] = 1.5
marks[4] = [1,2,3]
marks                                   # [10, 1.5, 3, 'word', [1, 2, 3]]

a = []
# *

b_marks=marks[1:3]
b_marks[0]=25
print(marks)                            # [10, 1.5, 3, 'word', [1, 2, 3]]
print(b_marks)                          # [25, 3]

c_marks=marks
d_marks=marks[:]
c_marks[0]=1
print(marks)                            # [1, 1.5, 3, 'word', [1, 2, 3]]
print(c_marks)                          # [1, 1.5, 3, 'word', [1, 2, 3]]
print(d_marks)                          # [10, 1.5, 3, 'word', [1, 2, 3]]
#*

elements = [1,2,3,4,5,6,7,8,9,10]
elements[0:9:2]                         # [1, 3, 5, 7, 9]
elements[0:9:3]                         # [1, 4, 7]
elements[::-1]                          # [10, 9, 8, 7, 6, 5, 4, 3, 2, 1]

elements[2:4] = [101,125]
print(elements)                         # [1, 2, 101, 125, 5, 6, 7, 8, 9, 10]
elements[2:4] = 1010, 1250
print(elements)                         # [1, 2, 1010, 1250, 5, 6, 7, 8, 9, 10]
elements[::2] = [0,0,0,0,0,0,0,0,0,0]   # Error (to many elements)
elements[::2] = [0,0,0]                 # Error (to little elements)
elements[::2] = [0,0,0,0,0]
print(elements)                         # [0, 2, 0, 1250, 0, 6, 0, 8, 0, 10]
```
- ```a``` - empty list.
- While just ```=``` make lists reference the same object, taking a cut creates another object (***copy***).

#### Comparison
Comparison of lists works the same way as for strings - elements are compared one by one.
```python
[1,2,3] == [1,2,3]                  # True
[10,2,3] > [1,20,30]                # True
[10,2,3] > [1,20,30,40]             # True
[10,20,30] < [10,20,30,40]          # True
[1,2,'abc'] == [1,2,'abc']          # True
[1,2,4] == [1,2,'abc']              # Error
#*
```
- Compared elements must be the same type.
 
#### `list()`
Creates lists from any object that can be iterated.
```python
a = list("python")
print(a)            # ['p', 'y', 't', 'h', 'o', 'n']

b = list(['some','list'])
# *
```
- ```b``` - is an independent ***copy*** of the list inside ```list()```.

#### Interesting facts
- While ```=``` just copies the referents (both variables will reference and change the same object), there are 3 ways to create a copy of a list: 
  - Via [cut (```a[:]```)](#general-2)
  - Via [```list()```](#list)
  - Via [```copy()```](#copy-count-index-reverse-sort)
- [```a.sort()```](#copy-count-index-reverse-sort) - sort the current list (returns nothing (```None```)), [```sorted(a)```](#len-min-max-sum-sorted) - returns sorted list (does not change the original one).

### Service functions, operators, methods
#### `len()`, `min()`, `max()`, `sum()`, `sorted()`
```python
a = list("number of letters")
print(len(a))       # 17
b = [1,2,3,4,5,6,7,8,9,0,-1,-2,-3,1,2,3]
print(min(b))       # -3
print(max(b))       # 9
print(sum(b))       # 45
c = sorted(b)       
print(b)            # [1, 2, 3, 4, 5, 6, 7, 8, 9, 0, -1, -2, -3, 1, 2, 3]
print(c)            # [-3, -2, -1, 0, 1, 1, 2, 2, 3, 3, 4, 5, 6, 7, 8, 9]
c=sorted(b, reverse=True)
print(c)            # [9, 8, 7, 6, 5, 4, 3, 3, 2, 2, 1, 1, 0, -1, -2, -3]

print(max(a))       # 'u'
print(min(a))       # ' '
print(sum(a))       # error
print(sorted(a))    # [' ', ' ', 'b', 'e', 'e', 'e', 'f', 'l', 'm', 'n', 'o', 'r', 'r', 's', 't', 't', 'u']
```

#### Operators 
```+```, ```*```, ```in```, ```not in```, ```del```.
```python
a = [1,2,3]
b = [4,5,6]
print(a + b)        # [1, 2, 3, 4, 5, 6]
print(a + 4)        # error
print(a + [4])      # [1, 2, 3, 4]
print(a + [True])   # [1, 2, 3, True]
print(a * 3)        # [1, 2, 3, 1, 2, 3, 1, 2, 3]
print(a * 3.4)      # error

c = ['me', 'you', 'knife', 1986, True, 5.55]
print('you' in c)       # True
print(1986 in c)        # True
print(1986 not in c)    # False

del(c[1])
print(c)                # ['me', 'knife', 1986, True, 5.55]
```

#### `append()`, `insert()`, `extend()`, `remove()`, `pop()`, `clear()`
- ```append()```, ```insert()```, ```extend()```, ```remove()``` return nothing (```None```).
- ```pop()``` returns popped element.
```python
a = [1,2,3]
a.append(4)
print(a)            # [1, 2, 3, 4]
a.append([5,6])
print(a)            # [1, 2, 3, 4, [5, 6]]

a.insert(2,5)
print(a)            # [1, 2, 5, 3, 4, [5, 6]]

a.extend([7,8,5,True])
print(a)            # [1, 2, 5, 3, 4, [5, 6], 7, 8, 5, True]

a.remove(5)
print(a)            # [1, 2, 3, 4, [5, 6], 7, 8, 5, True]
a.remove(5)
print(a)            # [1, 2, 3, 4, [5, 6], 7, 8, True]
a.remove(5)         # Error (can't remove if it is not it the list)
a.remove(True)
print(a)            # [2, 3, 4, [5, 6], 7, 8, True]
a.remove(True) 
print(a)            # [2, 3, 4, [5, 6], 7, 8]

b = a.pop()
print(a)            # [2, 3, 4, [5, 6], 7]
print(b)            # 8
b = a.pop(2)
print(a)            # [2, 3, [5, 6], 7]
print(b)            # 4
#*

a.clear()
print(a)            # []
```
- ```pop()``` can pop any element via index (default - last).

#### copy(), count(), index(), reverse(), sort()
- ```count()``` - counts amount of elements with the set value.
- ```index()``` - return an index of the set element (the first one).
  - As the second argument the element from which to search from can be set.
- ```reverse()``` - reverse elements in the ***same*** list.
- ```sort()``` - sort elements in the ***same*** list.
  - Can't sort if the list has different types in it (the types must have a comparison rules).

```python
a = [1,2,3]
b = a.copy()
# *

a.count(1)              # 1
a.count(2)              # 1
a.count(4)              # 0
a.extend([1,1,1,1])
a.count(1)              # 5

print(a)                #[1, 2, 3, 1, 1, 1, 1]
a.index(1)              # 0
a.index(2)              # 1
a.index(-5)             # Error
a.index(1,2)            # 3

a.reverse()
print(a)                # [1, 1, 1, 1, 3, 2, 1]

a.sort()
print(a)                # [1, 1, 1, 1, 1, 2, 3]
a.sort(reverse=True)
print(a)                # [3, 2, 1, 1, 1, 1, 1]
a.append(True)
a.sort()
print(a)                # [1, 1, 1, 1, 1, True, 2, 3]
a.append('Rock')
a.sort()                # Error
```
- ```copy()``` creates an independent ***copy*** of the list.

### List comprehensions
Or *list generators*. Allows replacing `for` while creating a list (works faster). 

#### Single `for` 
Construction: `[<operator> for <iterator> in <iterative object> if <condition>]`
```python
a = [i for i in range(10)]
print(a)                # [0, 1, 2, 3, 4, 5, 6, 7
a = [x**2 for x in range(10)]
print(a)                # [0, 1, 4, 9, 16, 25, 36, 49, 64, 81]
a = [x%2==0 for x in range(10)]
print(a)                # [False, False, True, False, True, False, True, False, True, False]
b="1 2 3 4 5"           # string
a = [int(x) for x in b.split()]
print(a)                # [1, 2, 3, 4, 5]   # numbers
a = [ord(a) for a in "python"]
print(a)                # [112, 121, 116, 104, 111, 110]
a = [x for x in range(-5,5) if x < 0]
print(a)                # [-5, -4, -3, -2, -1]
a = [x for x in range(-6,7) if x % 2 == 0 and x % 3 ==0]
print(a)                # [-6, 0, 6]
a = ['even' if x%2==0 else 'odd' for x in range(10)]
print(a)                # ['even', 'odd', 'even', 'odd', 'even', 'odd', 'even', 'odd', 'even', 'odd']

# Can be cun into several lines
a = ['even' if x%2==0 else 'odd'
     for x in range(10)
     if x%3==0]
print(a)                # ['even', 'odd', 'even', 'odd']
```

#### Multiple `for` 
Nested `for` loops (one inside other).  
Construction: `[<operator> for <iterator> in <iterative object> if <condition>] for <iterator> in <iterative object> if <condition>]`
```python
a = [(i,j) for i in range(2) for j in range(3)]
print(a)                # [(0, 0), (0, 1), (0, 2), (1, 0), (1, 1), (1, 2)]
a = [(i,j)
     for i in range(4) if i % 3 ==0
     for j in range(3) if j % 2 == 0
     ]
print(a)                # [(0, 0), (0, 2), (3, 0), (3, 2)]
a = [f"{i}*{j}={i*j}"
     for i in range(1,3)
     for j in range(1,2)
     ]
print(a)                # ['1*1=1', '2*1=2']

matrix = [[1,2,3],[4,5,6],[7,8,9]]
a = [x for row in matrix for x in row]  #*
print(a)                # [1, 2, 3, 4, 5, 6, 7, 8, 9]
```
- \* - variables from different `for` loops can be used in another inside list comprehension.

#### List comprehension as an element of list comprehension
List comprehension can be used in `<operator>` part and in `<iterative object>` part.
```python
# List comprehension as operator
N, M = 3, 4
matrix = [[i for i in range(N)] for j in range(M)]
print(matrix)           # [[0, 1, 2], [0, 1, 2], [0, 1, 2], [0, 1, 2]]
A = [[1,2,3],[4,5,6],[7,8,9]]
a2 = [[x**2 for x in row] for row in A]
A2 = [x**2 for row in A for x in row]
print(a2)               # [[1, 4, 9], [16, 25, 36], [49, 64, 81]]
print(A2)               # [1, 4, 9, 16, 25, 36, 49, 64, 81]

A = [[1,2,3,4],[5,6,7,8],[9,10,11,12]]
AT = [[row[i] for row in A] for i in range(len(A[0]))] #*
print(AT)               # [[1, 5, 9], [2, 6, 10], [3, 7, 11], [4, 8, 12]]

# List comprehension as iterative object
a = [i**2 for i in [j+1 for j in range(5)]]
print(a)                # [1, 4, 9, 16, 25]
```
- \* - transposition of a matrix.


### Use examples
#### Nested lists
```python
line = [1,5,15,25,0]
matrix = [line, line, line, line, line]
line[0] = 8
print(matrix)
# [[8, 5, 15, 25, 0], [8, 5, 15, 25, 0], [8, 5, 15, 25, 0], [8, 5, 15, 25, 0], [8, 5, 15, 25, 0]]
line[0] = 1
matrix = [line[:], line[:], line[:], line[:], line[:]]
line[0] = 8
print(matrix)  
# [[1, 5, 15, 25, 0], [1, 5, 15, 25, 0], [1, 5, 15, 25, 0], [1, 5, 15, 25, 0], [1, 5, 15, 25, 0]] 
print(matrix[0])                    # [1, 5, 15, 25, 0]
print(matrix[0][0])                 # 1

matrix[2] = [0,0,0,0,0]             # removes the 3rd line are set the new one instead
matrix[2] = [1] * 5                 # removes the 3rd line are set the new one instead    
matrix[2][:] = [1] * 5              # changes elements of the 3rd line

not_squared = [['two', 'words'], ['here', 'three', 'words'], ['and','here','four','words']]
complex_structure = [[[1,2],True],["words","system"]]
print(complex_structure[0][0][1])   # 2
```


## Dictionaries
*Key* + *value* pair (*key* - unique).
- Changeable type (values).
- Keys can be any UNCHANGEABLE type.
```python
d = {"house":"дом", "car":"машина", 
     "tree":"дерево"}
print(d["house"])       # 'дом'
d["house"]="здание"
print(d["house"])       # 'здание'
a["cat"]="кот"
print(d)                # {'house': 'здание', 'car': 'машина', 'tree': 'дерево', 'cat': 'кот'}
print(d["lawn"])        # ERROR

d = {True:1, False:"Ложь", 'list':[1,2,3], 5:5}

```
### Service functions, operators, methods
#### `dict()`
Creating a dictionary.
```python
lst = [[2,"bad"],[3,"so-so"],[4,"good"]]
d = dict(lst)
print(d)                # {2: 'bad', 3: 'so-so', 4: 'good'}
```

#### `len()`
Length of the dictionary.

#### `del()`
Deleting an element (based on *key*).
```python
d = {"house":"дом", "car":"машина", "tree":"дерево"}
print(d)                # {'house': 'дом', 'car': 'машина', 'tree': 'дерево'}
del(d["house"])
print(d)                # {'car': 'машина', 'tree': 'дерево'}
del d["car"]
print(d)                # {'tree': 'дерево'}
del d["lawn"]           # ERROR
```
#### `in`, `not in`
Operators to determine if the *key* is in the dictionary.
```python
d = {"house":"дом", "car":"машина", "tree":"дерево"}
print("house" in d)     # True
print("cat" in d)      # False
print("cat" not in d)   # True
```


## Functions
### Service functions
- Also checkout:
  - [Basic math functions](#basic-math-functions)
  - [String service functions](#service-functions-operators-methods)
  - [List service functions](#service-functions-operators-methods-1)

#### `bool()`
```python
bool(1)         #True
bool(0)         #False
bool(-1)        #True
bool(10)        #True
bool(0.0)       #False
bool(0.1)       #True
bool("")        #False
bool(" ")       #True
bool("Hello")   #True
```
#### ```range(beg, end, step)```
- *beg* - included, *end* - not included.
```python
range(start, stop, step)
print(range(5))         # [0, 1, 2, 3, 4]
print(range(1,5))       # [1, 2, 3, 4]
print(range(1,10,2))    # [1, 3, 5, 7, 9]

print(range(-5))        # []
print(range(5,0))       # []
print(range(5,0,-1))    # [5, 4, 3, 2, 1]
print(range(-10, -5))   # [-10, -9, -8, -7, -6]

```
#### `enumerate()`
- Returns a pair from an object: index and value.
```python
digs = [4, 16, 25, 64, 125, -23, -42, 0]
for i, d in enumerate(digs):
    if(i % 2 == 0):
        print(d)
        digs[i] = 0
    else:
        print("Not even placed element")
#
```


## Note
list - []
dict, set - {}   -   словарь, сет
tuple - ()

set, map - hash table

list can have difference types in it

map is good for sending data with JSON 
client = {
    "names":["Jack","Jim","John"],
    "id":5,
    "status":"Active"
}


set keeps elements in random order

lists and others can be accumulated (+)



print(*list )  - unpacking operator in print
or can use join

.split() - remove whitespaces

