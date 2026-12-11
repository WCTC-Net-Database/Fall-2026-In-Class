# Module 3 Phase 1 Project

## Step 1: Theme

Daily Mood Tracker: record a numeric mood rating from 1 to 5 for each day of the week, display the ratings, calculate the weekly average, and give the user a message based on the average.

## Step 2: Program Update Prompts

- "Update the program to not ask for days to track but instead just ask for Monday through Sunday"
- "Update the program to not allow values below 1 or over 5"
- "Use the average mood rating at the end of the program to give the user a message about their score"
- I also removed the unneeded System `using` statements

## Step 3: Test Cases

| Case | Ratings entered (Monday–Sunday) | Expected result |
|---|---|---|
| Normal | `3, 3, 3, 3, 3, 3, 3` | Displays each rating; average is `3.0`; displays “Your week was somewhere in the middle.” |
| Mixed | `1, 2, 3, 4, 5, 2, 4` | Displays each rating; average is `3.0`; displays “Your week was somewhere in the middle.” |
| Edge | Enter `0` for Monday, then `1`; enter `6` for Tuesday, then `5`; enter `1, 5, 1, 5, 1` for the remaining days. | Rejects `0` and `6` and prompts again. Displays ratings `1, 5, 1, 5, 1, 5, 1`; average is `2.7`; displays “It sounds like you had a difficult week.” |

- Normal
  - Average 3.0, "Your week was somewhere in the middle"
  - Test passed
- Mixed
  - Average 3.0, "Your week was somewhere in middle"
  - Test passed
- Edge
  - Average 2.7, "It sounds like you had a difficult week"
  - Rejected invalid input of 0 and 6
  - Test passed

## Step 4: Summary
**Yes.** Your program meets the requirements you’ve described: it collects one rating for each day from Monday through Sunday, stores the ratings in a `List<int>`, displays them in a loop, calculates their average, and uses that average to show a message. It also rejects numeric ratings outside the 1–5 range.

The code is clear and readable for a beginner-level program. The weekday names and ratings use matching indexes, so each rating is displayed beside the correct day. One limitation: `int.Parse` will stop the program if the user enters something that isn’t a whole number. That’s separate from the 1–5 range check, and you could handle it later if you’re expected to validate non-numeric input too.

**Main takeaways:**
- A `List<int>` stores multiple ratings, and an array stores the weekdays.
- `for` loops can collect input and process each item in a collection.
- A `while` loop repeats a prompt until a value meets a condition. The `||` means the rating is invalid if it’s *either* below 1 *or* above 5.
- Adding each rating to a running `total` lets you calculate the average.
- Casting `total` to `double` before dividing allows a decimal average instead of integer division.
- `if` / `else if` / `else` choose a message based on the average.