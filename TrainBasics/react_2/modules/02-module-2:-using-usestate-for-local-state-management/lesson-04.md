# Lesson 04: Practical Exercise: Build a Counter and a Simple Form

**Module:** Module 2: Using useState for Local State Management  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Create a counter component using useState
- Build a form with controlled inputs

## 📚 Lesson Content

---
# Module 2: Using useState for Local State Management  
## Lesson: Practical Exercise — Build a Counter and a Simple Form  
**Topic:** React Hooks  
**Skill Level:** Beginner

---

### 1. Comprehensive Explanation of the Concepts

#### Introduction to React Hooks and `useState`

React is a popular JavaScript library for building user interfaces, especially single-page applications. One of React's strengths is its ability to manage and respond to user interactions through state. In earlier versions of React, managing state in functional components was difficult. React Hooks, introduced in version 16.8, revolutionized this by allowing functional components to have and manage state.

The most fundamental hook is `useState`. It enables you to add and track local state in a functional component. With `useState`, you can store and update data that is specific to a component—such as form values, counters, toggles, or any other interactive data.

**What is Local State?**  
Local state refers to data managed within a single component. For example, a counter’s value or the text a user types into an input field. This state is not shared with other components unless explicitly passed.

**How Does `useState` Work?**  
`useState` is a function provided by the React library. When you call it, you provide an initial value for your piece of state. It returns two things:
- The current state value
- A function to update the state

Here’s the basic syntax:
```jsx
const [state, setState] = useState(initialValue);
```
- `state`: The actual value (e.g., number, string, object, array).
- `setState`: A function you call to update `state`. When you call this, React re-renders the component with the new state value.

#### Building a Counter with `useState`

A counter is a classic example to demonstrate state management. You want to display a number and change it (increase, decrease, or reset) when the user clicks a button.

**Why useState?**  
The counter value changes over time based on user interaction—that’s what state is for. Without state, the UI would not update when the user clicks.

#### Controlled Inputs and Forms

In React, form elements (like `<input>`, `<textarea>`, `<select>`) can be either uncontrolled or controlled.  
- **Uncontrolled:** The DOM handles state, and React does not track input changes.
- **Controlled:** The value of the input is tied to a state variable in React. You manage changes using `useState`.

**Why Controlled Inputs?**  
Controlled components make it easier to:
- Validate input
- Enable/disable the submit button
- Reset the form
- Collect multiple values

**How Does It Work?**  
You store the value of the input in a state variable. On every change (as the user types), you update the state. The input’s `value` attribute is set to this state value, making React the single source of truth.

---

### 2. Step-by-Step Examples with Code

#### Example 1: Building a Counter Component

Let’s build a simple counter with three buttons: increase, decrease, and reset.

```jsx
import React, { useState } from 'react';

function Counter() {
  // Declare a state variable called "count", initialized to 0
  const [count, setCount] = useState(0);

  return (
    <div>
      <h2>Counter: {count}</h2>
      <button onClick={() => setCount(count + 1)}>Increase</button>
      <button onClick={() => setCount(count - 1)}>Decrease</button>
      <button onClick={() => setCount(0)}>Reset</button>
    </div>
  );
}

export default Counter;
```

**How it works:**  
- `useState(0)` creates a `count` variable and a `setCount` function.
- Clicking "Increase" calls `setCount(count + 1)`, updating `count`.
- The component displays the new value automatically.

#### Example 2: Building a Controlled Form

Now, let’s build a simple form with a text input and a submit button.

```jsx
import React, { useState } from 'react';

function SimpleForm() {
  const [inputValue, setInputValue] = useState('');

  const handleSubmit = (e) => {
    e.preventDefault(); // Prevent the page from refreshing
    alert(`You entered: ${inputValue}`);
    setInputValue(''); // Reset the input
  };

  return (
    <form onSubmit={handleSubmit}>
      <label>
        Enter something:
        <input 
          type="text"
          value={inputValue}
          onChange={(e) => setInputValue(e.target.value)}
        />
      </label>
      <button type="submit">Submit</button>
    </form>
  );
}

export default SimpleForm;
```

**How it works:**  
- The `inputValue` state tracks the value of the text input.
- As the user types, `onChange` updates `inputValue`.
- On submit, the form shows an alert with the input value and resets the field.

---

### 3. Hands-On Exercises

#### Exercise 1: Build a Basic Counter (Easy)
- Create a new functional component.
- Use `useState` to store a number.
- Add a button that increases the number by 1 each time you click it.
- Display the current number above the button.

#### Exercise 2: Add Decrease and Reset (Medium)
- Expand your counter to have three buttons: Increase, Decrease, and Reset.
- "Increase" should add 1, "Decrease" subtract 1, and "Reset" should set the number back to 0.

#### Exercise 3: Create a Controlled Form (Medium)
- Build a form with a text input and a submit button.
- Use `useState` to store the input value.
- When the form is submitted, display the entered value below the form (not as an alert).
- Clear the input field after submission.

#### Exercise 4: Multiple Controlled Inputs (Challenge)
- Modify your form to include two inputs: "First Name" and "Last Name".
- Store both values in state.
- When the form is submitted, display "Hello, [First Name] [Last Name]!" below the form.

---

### 4. Additional Resources for Further Learning

- [React Official Documentation: useState Hook](https://react.dev/reference/react/useState)
- [React Official Tutorial: Introducing Hooks](https://react.dev/learn/state-a-components-memory)
- [Scrimba: Learn React for Free](https://scrimba.com/learn/learnreact)
- [Egghead.io: The Beginner’s Guide to React](https://egghead.io/courses/the-beginner-s-guide-to-react)
- [MDN Web Docs: Controlled Forms in React](https://developer.mozilla.org/en-US/docs/Learn/Tools_and_testing/Client-side_JavaScript_frameworks/React_forms)

---

### 5. Key Takeaways and Summary

- **React Hooks** allow you to use state in functional components; `useState` is the most basic and essential hook.
- **Local state** is data managed within a single component, such as a counter value or input field text.
- **`useState` provides** a way to declare state variables and update them in response to user actions.
- **Controlled components** store form input values in state, making it easy to manage, validate, and reset forms.
- Building interactive UI elements like counters and forms is simple and predictable with `useState`.

**Remember:**  
Understanding and practicing with `useState` is the foundation for managing more complex state and interactions in React. Mastering these basics will prepare you for advanced hooks and application-wide state management in the future.

---

**Keep experimenting, and don’t hesitate to revisit the documentation or these examples as you build your confidence with React state management!**

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Topic:** React Hooks

### Exercise 2

Skill Level:** Beginner

### Exercise 3



### Exercise 4

What is Local State?**

### Exercise 5

How Does `useState` Work?**

### Exercise 6

The current state value

### Exercise 7

A function to update the state

### Exercise 8

`state`: The actual value (e.g., number, string, object, array).

### Exercise 9

`setState`: A function you call to update `state`. When you call this, React re-renders the component with the new state value.

### Exercise 10

Why useState?**

### Exercise 11

**Uncontrolled:** The DOM handles state, and React does not track input changes.

### Exercise 12

**Controlled:** The value of the input is tied to a state variable in React. You manage changes using `useState`.

### Exercise 13

Why Controlled Inputs?**

### Exercise 14

Validate input

### Exercise 15

Enable/disable the submit button

### Exercise 16

Reset the form

### Exercise 17

Collect multiple values

### Exercise 18

How Does It Work?**

### Exercise 19



### Exercise 20

How it works:**

### Exercise 21

`useState(0)` creates a `count` variable and a `setCount` function.

### Exercise 22

Clicking "Increase" calls `setCount(count + 1)`, updating `count`.

### Exercise 23

The component displays the new value automatically.

### Exercise 24

How it works:**

### Exercise 25

The `inputValue` state tracks the value of the text input.

### Exercise 26

As the user types, `onChange` updates `inputValue`.

### Exercise 27

On submit, the form shows an alert with the input value and resets the field.

### Exercise 28



### Exercise 29

Create a new functional component.

### Exercise 30

Use `useState` to store a number.

### Exercise 31

Add a button that increases the number by 1 each time you click it.

### Exercise 32

Display the current number above the button.

### Exercise 33

Expand your counter to have three buttons: Increase, Decrease, and Reset.

### Exercise 34

"Increase" should add 1, "Decrease" subtract 1, and "Reset" should set the number back to 0.

### Exercise 35

Build a form with a text input and a submit button.

### Exercise 36

Use `useState` to store the input value.

### Exercise 37

When the form is submitted, display the entered value below the form (not as an alert).

### Exercise 38

Clear the input field after submission.

### Exercise 39

Modify your form to include two inputs: "First Name" and "Last Name".

### Exercise 40

Store both values in state.

### Exercise 41

When the form is submitted, display "Hello, [First Name] [Last Name]!" below the form.

### Exercise 42



### Exercise 43

Remember:**

### Exercise 44

Keep experimenting, and don’t hesitate to revisit the documentation or these examples as you build your confidence with React state management!**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Official Documentation: useState Hook](https://react.dev/reference/react/useState)
- [React Official Tutorial: Introducing Hooks](https://react.dev/learn/state-a-components-memory)
- [Scrimba: Learn React for Free](https://scrimba.com/learn/learnreact)
- [Egghead.io: The Beginner’s Guide to React](https://egghead.io/courses/the-beginner-s-guide-to-react)
- [MDN Web Docs: Controlled Forms in React](https://developer.mozilla.org/en-US/docs/Learn/Tools_and_testing/Client-side_JavaScript_frameworks/React_forms)
- 
- **React Hooks** allow you to use state in functional components; `useState` is the most basic and essential hook.
- **Local state** is data managed within a single component, such as a counter value or input field text.
- **`useState` provides** a way to declare state variables and update them in response to user actions.
- **Controlled components** store form input values in state, making it easy to manage, validate, and reset forms.
- Building interactive UI elements like counters and forms is simple and predictable with `useState`.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
