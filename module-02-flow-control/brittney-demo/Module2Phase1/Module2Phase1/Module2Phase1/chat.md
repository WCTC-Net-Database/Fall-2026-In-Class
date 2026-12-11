# Phase 1: Adventure Game
## Step 1

This is a good fit for your assignment. A Zelda: Breath of the Wild inspired adventure game works well because:
- 3 yes/no questions naturally create 8 possible outcomes
- The theme is easy to understand and fun
- The outcomes can feel unique and story-like without being too complicated
 
Suggested questions:
- Do you bring a weapon and shield?•Do you explore the land before heading to your goal?
- Do you take the risky path for a reward?
 
Possible outcomes:
- Champion of the Wilds•Brave Explorer
- Risk-Taker Hero
- Prepared Survivor
- Clever Adventurer
- Resourceful Traveler
- Bold Wanderer
- Lone Scout

## Step 2
My prompt: Generate the code in Program.cs to match the theme we outlined

## Step 3
- Normal case
  - Input: Y, Y, Y
  - Expected result: Champion of the Wilds
  - Reason: fully prepared, explores, and takes risks
  - Actual result: Champion of the Wilds
  - Test Passed: True
- Mixed case
  - Input: Y, N, Y
  - Expected result: Risk-Taker Hero
  - Reason: brings gear and takes dangerous paths, but does not explore first
  - Actual results: Risk-Taker Hero
  - Test Passed: True
- Edge case
  - Input: yes, No, y
  - Expected result: Risk-Taker Hero
  - Reason: tests case-insensitive input and “yes/no” variations
  - Actual results: Risk-Taker Hero
  - Test Passed: True

I updated the code to coalesce the input with an empty string to remove the warnings.

I removed the unneeded using statement for System.