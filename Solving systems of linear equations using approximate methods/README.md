# PR4 Report: Solving Linear Equations by Iterative Methods

## Part 1: Manual Calculations

**Task 1: System 4x + y = 10; 2x + 5y = 14**
- **Diagonal dominance check:** |4| > |1| and |5| > |2| — satisfied.
- **Convenient form:** x = (10 - y) / 4; y = (14 - 2x) / 5.
- **Iterations from (0; 0):**
  1) x = 2.500, y = 2.800
  2) x = (10 - 2.800)/4 = 1.800; y = (14 - 2*2.500)/5 = 1.800
  3) x = (10 - 1.800)/4 = 2.050; y = (14 - 2*1.800)/5 = 2.080
  4) x = (10 - 2.080)/4 = 1.980; y = (14 - 2*2.050)/5 = 1.980
- **Motion:** The pair moves toward (2; 2) and the movement decays (oscillation with decreasing amplitude).

**Task 2: Working system (18/25/35), iteration 2 from (1.8; 2.5; 3.5)**
- x = (18 - 2.5 - 2*3.5)/10 = 0.850
- y = (25 - 2*1.8 - 3.5)/10 = 1.790
- z = (35 - 1.8 - 2*2.5)/10 = 2.820
- Matches table row 2.

**Task 3: Rearranged system x + 3y = 14; 5x + y = 14**
- **Convenient form:** x = 14 - 3y; y = 14 - 5x.
- **Iterations from (0; 0):**
  1) x = 14, y = 14
  2) x = 14 - 42 = -28; y = 14 - 70 = -56
  3) x = 14 - (-168) = 182; y = 14 - (-140) = 154
- **Conclusion:** Diagonal dominance is not satisfied, so the method diverges.

**Task 4: First iteration with all coordinates within 0.01 of (1; 2; 3)**
- Looking at the table: at iteration 5, x = 1.00477, y = 2.00477, z = 3.00504. All differences are less than 0.01.
- **Answer:** Iteration 5.

## Part 2: Program

**Task 1: Working system run**
- Solution: (1; 2; 3), 14 iterations.
- Rows 1, 2, and 4 match the manual calculation and table.

**Task 2: Cost of accuracy**
- ε = 10⁻²: 6 iterations.
- ε = 10⁻⁴: 10 iterations.
- ε = 10⁻⁶: 14 iterations.
- **Comment:** Each two orders of magnitude increase the number of iterations by about 4. This is consistent with the amplitude decreasing by roughly a factor of 3 per step (log₃(100) ≈ 4.2).

**Task 3: Divergence**
- Rearranged system from Task 3 diverges. The output shows values growing rapidly.
- **Reason:** The diagonal coefficients became small (1 and 1), while off-diagonal coefficients are large (3 and 5). The condition |a_ii| > sum(|a_ij|) is violated.

**Task 4: Custom system**
- **System with integer solution (1; 1; 1):**
  5x + y + z = 7
  x + 6y + z = 8
  x + y + 7z = 9
- **Diagonal dominance:** |5| > |1|+|1|=2, |6| > |1|+|1|=2, |7| > |1|+|1|=2 — satisfied.
- **Program run:** Solution (1; 1; 1) found.
- **Check by substitution:** 5*1+1+1=7, 1+6*1+1=8, 1+1+7*1=9 — correct.