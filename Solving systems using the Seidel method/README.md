# PR5 Report: Solving Systems by Seidel Method

## Part 1: Manual Calculations

**Task 1: System 3x + y = 5; x + 4y = 9**
- **Diagonal dominance check:** |3| > |1| and |4| > |1| — satisfied.
- **Convenient form:** x = (5 - y) / 3; y = (9 - x) / 4.
- **Iterations from (0; 0):**
  1) x = 5/3 = 1.667; y = (9 - 1.667)/4 = 1.833
  2) x = (5 - 1.833)/3 = 1.056; y = (9 - 1.056)/4 = 1.986
  3) x = (5 - 1.986)/3 = 1.005; y = (9 - 1.005)/4 = 1.999
- **Exact solution:** (1; 2). Deviation decreased from 1.667 to 0.005 over three iterations.

**Task 2: Working system (18/25/35), iteration 2 from (1.8; 2.14; 2.892)**
- x = (18 - 2.14 - 2*2.892)/10 = 1.0076
- y = (25 - 2*1.0076 - 2.892)/10 = 2.00928
- z = (35 - 1.0076 - 2*2.00928)/10 = 2.99738
- Matches table row 2.

**Task 3: Why Seidel step is not more expensive**
- The number of arithmetic operations is the same (n² multiplications per step).
- Memory usage is the same: both methods need an array of size n.
- Only one thing changes: in the program, we do not allocate a separate `next` array. We update `x[i]` in place.

**Task 4: Row order trap**
- **Rearranged system:** 2x + 10y + z = 25; 10x + y + 2z = 18; x + 2y + 10z = 35.
- **Diagonal coefficients:** 2, 1, 10.
- **Dominance check:** |2| > |10| + |1|? No, 2 < 11. |1| > |10| + |2|? No, 1 < 12. |10| > |1| + |2|? Yes, 10 > 3.
- **Prediction:** The method will diverge because diagonal dominance is not satisfied for the first two rows.

## Part 2: Program

**Task 1: Working system run**
- Solution: (1; 2; 3), 7 iterations.
- Rows 1-3 match the manual calculation and table.

**Task 2: Comparison of two methods**
| System | Jacobi iterations | Seidel iterations |
|---|---|---|
| Working system (10/10/10) | 14 | 7 |
| System with 3/3/3 | 39 | 11 |
| System with 3/4 | 13 | 8 |

**Task 3: Divergence**
- Rearranged system from Task 4 diverges. The output shows values growing rapidly.
- **Reason:** The diagonal coefficients became small (2 and 1), while off-diagonal coefficients are large (10). The condition |a_ii| > sum(|a_ij|) is violated.

**Task 4: Cost of accuracy**
- ε = 10⁻²: 3 iterations.
- ε = 10⁻⁴: 5 iterations.
- ε = 10⁻⁶: 7 iterations.
- **Comparison with Jacobi:** Jacobi took 6, 10, 14 iterations for the same accuracy. Seidel is faster because it uses fresh values within each step, effectively halving the number of iterations.