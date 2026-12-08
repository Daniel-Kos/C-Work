# Lagrange Interpolation

## Part 1: Program Run

**1. Basis values at x=3 (nodes 1, 2, 4):**
-0.333333 1.000000 0.333333
Sum of basis: 1.000000
P(3) = 5.6667

**2. Node match check P(xi) - yi:**
Node 1: 0.00E+000
Node 2: 0.00E+000
Node 4: 0.00E+000

**3. Parabola (nodes 2, 3, 5, values 4, 9, 25):**
P(2.5) = 6.250000
P(3.8) = 14.440000
P(4.4) = 19.360000

## Part 2: Experiments

**1. Adding the 4th node (x=6, y=9.8):**
Comparison of 3 nodes (1, 2, 4) vs 4 nodes (1, 2, 4, 6):
- x=1.5: 4.0542 vs 4.0719
- x=2.5: 5.0750 vs 5.0437
- x=3.0: 5.6667 vs 5.6100
- x=3.5: 6.1875 vs 6.1344
- x=5.0: 7.7000 vs 8.0400

*Code comment:* Adding the 4th point changes the estimates between nodes. At x=5, the difference is large because it is outside the 3-node table (extrapolation) but inside the 4-node table (interpolation).

**2 and 3. Error between nodes for sin(x):**
Comparison of 3 nodes (0, 0.5, 1.0) and 4 nodes (0, 0.5, 1.0, 1.5):

|x | 3 nodes | 4 nodes|
|--|---------|---------|
|0.1 | 0.00544 | 0.0011|
|0.2 | 0.00719 | 0.00151|
|0.3 | 0.00622 | 0.00126|
|0.4 | 0.00351 | 0.00068|
|0.6 | 0.00342 | 0.00058|
|0.7 | 0.00589 | 0.00092|
|0.8 | 0.00662 | 0.00094|
|0.9 | 0.00487 | 0.00062|
|1.4 | 0.06100 | 0.00160|

**Conclusion:** Adding the 4th node reduced the maximum error on [0; 1] from 0.00719 to 0.00151 (almost 5 times) and turned the extrapolation zone [1; 1.5] into an interpolation zone, reducing the error at x=1.4 from 0.061 to 0.0016.
