"""
Introductory Python demo

Covers: comments, variables, types, input/output, conditionals,
loops, functions, lists, and dictionaries.
"""


def get_number(value_name: str) -> int:
	"""Return the sum of two integers."""
	return int(input(f"Enter a value for {value_name}: "))


def main():
	# basic input/output and types
	print("--- Intro to Python Demo ---")
	student_name = input("Enter your name: ").strip() or "Student"
	print(f"Hello, {student_name}! Welcome to Python.", end="\n\n")

	# numbers and conditionals
	x = get_number("X")
	y = get_number("Y")
	print(f"x = {x}, y = {y}, x + y = {x + y}")
	if x % y == 0:
		print(f"{x} is divisible by {y}")
	else:
		print(f"{x} is not divisible by {y}")

	# loop example
	print("\nCounting from 1 to 5:")
	for i in range(1, 6):
		print(i, end=" ")
	print()


if __name__ == "__main__":
	main()

