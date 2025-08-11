# Lesson 04: Practical Exercise: Build Your First Functional Component

**Module:** Module 1: Introduction to React and Functional Components  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Develop a simple functional component
- Render and style the component in the browser

## 📚 Lesson Content

---
# Module 1: Introduction to React and Functional Components  
## Lesson: Practical Exercise – Build Your First Functional Component  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What are Functional Components?

React is a popular JavaScript library for building user interfaces, especially single-page applications. In React, the UI is built using reusable pieces of code called **components**. There are two main types: class components and functional components. In modern React development, **functional components** are preferred due to their simplicity and improved features, such as hooks.

A **functional component** is simply a JavaScript function that returns JSX (a syntax extension for JavaScript that looks similar to HTML). Here’s a very basic example:

```jsx
function Welcome() {
  return <h1>Hello, React!</h1>;
}
```

Or using arrow function syntax:

```jsx
const Welcome = () => <h1>Hello, React!</h1>;
```

### Introduction to React Hooks

Before React version 16.8, only class components could manage state and use lifecycle methods. React **hooks** were introduced to allow functional components to have these capabilities. 

**Hooks** are special functions that let you "hook into" React features like state and lifecycle methods from functional components. The two most commonly used hooks are:

- `useState` – allows you to add state to a functional component
- `useEffect` – lets you perform side effects, like fetching data or updating the DOM

For this lesson, we will focus on `useState`, as it's the foundation of managing data in a functional component.

### What is `useState`?

`useState` is a hook that lets you add "state" to your functional component. State is any data that can change over time and affect what your component displays.

**How to use `useState`:**

1. **Import it** from React at the top of your file:
   ```jsx
   import React, { useState } from 'react';
   ```

2. **Call `useState` inside your component**, passing in the initial value (e.g., `0` or `''`). It returns an array with two elements:
   - The current state value
   - A function to update that value

   Example:
   ```jsx
   const [count, setCount] = useState(0);
   ```
   Here, `count` is the current value, and `setCount` is used to change it.

3. **Use the state variable in your JSX** and update it with its setter function, usually in response to user actions.

### Rendering and Styling Functional Components

Once you’ve created a functional component, you can render it inside your main `App` component (or any parent component). React uses a virtual DOM to efficiently update only the parts of the UI that change.

You can style your components using:
- **Inline styles** (using the `style` prop)
- **CSS classes** (using the `className` prop)
- **External CSS files**

**Example of inline styles:**
```jsx
<h1 style={{ color: 'blue', fontSize: '24px' }}>Hello, styled React!</h1>
```

### Why Use Hooks and Functional Components?

- **Simplicity:** Functional components are easier to read and test.
- **Less Code:** Hooks remove the need for verbose class syntax.
- **Reuse Logic:** Hooks make it easy to extract and reuse stateful logic.

---

## 2. Step-by-Step Examples with Code

### Step 1: Create a Simple Functional Component

Let’s create a component that displays a greeting:

```jsx
import React from 'react';

function Greeting() {
  return <h1>Hello, React Learner!</h1>;
}

export default Greeting;
```

### Step 2: Add and Use State with `useState`

Now, let’s make it interactive! We'll create a counter component.

```jsx
import React, { useState } from 'react';

function Counter() {
  // Create a state variable 'count', default value 0
  const [count, setCount] = useState(0);

  // Function to handle button click
  const increment = () => {
    setCount(count + 1);
  };

  return (
    <div>
      <h2>Counter: {count}</h2>
      <button onClick={increment}>Increase</button>
    </div>
  );
}

export default Counter;
```

### Step 3: Render and Style the Component

Let’s style our counter with a CSS class.

**Counter.js:**
```jsx
import React, { useState } from 'react';
import './Counter.css'; // Import CSS

function Counter() {
  const [count, setCount] = useState(0);

  return (
    <div className="counter-container">
      <h2>Counter: {count}</h2>
      <button onClick={() => setCount(count + 1)}>Increase</button>
    </div>
  );
}

export default Counter;
```

**Counter.css:**
```css
.counter-container {
  background-color: #f1f1f1;
  padding: 20px;
  width: 200px;
  border-radius: 8px;
  text-align: center;
}

button {
  background-color: #4caf50;
  color: white;
  padding: 10px 16px;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}
```

### Step 4: Use the Component in Your App

**App.js:**
```jsx
import React from 'react';
import Counter from './Counter';

function App() {
  return (
    <div>
      <h1>Welcome to My React App</h1>
      <Counter />
    </div>
  );
}

export default App;
```

---

## 3. Hands-On Exercises

### Exercise 1: Create a Personalized Greeting (Easy)
- **Task:** Build a functional component called `PersonalGreeting` that displays your name inside an `<h2>` tag.
- **Hint:** No state needed. Just return some JSX.

---

### Exercise 2: Make a Clickable Button (Easy-Medium)
- **Task:** Build a component called `ClickTracker`.
  - Use `useState` to track the number of times a button is clicked.
  - Display the count and update it each time the button is pressed.

---

### Exercise 3: Toggle Message (Medium)
- **Task:** Build a component called `ToggleMessage` that shows or hides a message when a button is clicked.
  - Use `useState` to keep track of whether the message is visible.
  - Button text should change based on the state ("Show" or "Hide").

---

### Exercise 4: Styled Counter (Medium)
- **Task:** Create a counter component with buttons to increase and decrease the count. Style it using inline styles or a CSS file.
  - Prevent the count from going below zero.

---

### Exercise 5: Input and State (Challenging)
- **Task:** Create a component called `NameInput`.
  - Add a text input field.
  - Display a live-updating greeting as the user types their name.

---

## 4. Additional Resources for Further Learning

- [Official React Documentation](https://react.dev/)
- [Introducing Hooks – React Docs](https://react.dev/reference/react/hooks)
- [React Tutorial for Beginners – freeCodeCamp](https://www.freecodecamp.org/news/learn-react-js-in-5-minutes-526472d292f4/)
- [React: useState Hook Explained](https://react.dev/reference/react/useState)
- [React Styling and CSS](https://react.dev/learn/adding-styles)

---

## 5. Key Takeaways and Summary

- **Functional components** are the standard way to build UI in modern React.
- **Hooks** like `useState` allow functional components to have state and respond to user input.
- Rendering and styling components is straightforward and can be done using inline styles or CSS files.
- Practicing with simple interactive components strengthens your understanding of React's core concepts.
- React’s component-based architecture makes it easy to build and maintain complex user interfaces by breaking them into manageable pieces.

---

**You’ve now taken your first steps in React! Continue experimenting with hooks and functional components to build more dynamic and interactive web apps.**

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Skill Level:** Beginner

### Exercise 2



### Exercise 3

Hooks** are special functions that let you "hook into" React features like state and lifecycle methods from functional components. The two most commonly used hooks are:

### Exercise 4

`useState` – allows you to add state to a functional component

### Exercise 5

`useEffect` – lets you perform side effects, like fetching data or updating the DOM

### Exercise 6

How to use `useState`:**

### Exercise 7

The current state value

### Exercise 8

A function to update that value

### Exercise 9

**Inline styles** (using the `style` prop)

### Exercise 10

**CSS classes** (using the `className` prop)

### Exercise 11

**External CSS files**

### Exercise 12

Example of inline styles:**

### Exercise 13

**Simplicity:** Functional components are easier to read and test.

### Exercise 14

**Less Code:** Hooks remove the need for verbose class syntax.

### Exercise 15

**Reuse Logic:** Hooks make it easy to extract and reuse stateful logic.

### Exercise 16



### Exercise 17

Counter.js:**

### Exercise 18

Counter.css:**

### Exercise 19

App.js:**

### Exercise 20



### Exercise 21

**Task:** Build a functional component called `PersonalGreeting` that displays your name inside an `<h2>` tag.

### Exercise 22

**Hint:** No state needed. Just return some JSX.

### Exercise 23



### Exercise 24

**Task:** Build a component called `ClickTracker`.

### Exercise 25

Use `useState` to track the number of times a button is clicked.

### Exercise 26

Display the count and update it each time the button is pressed.

### Exercise 27



### Exercise 28

**Task:** Build a component called `ToggleMessage` that shows or hides a message when a button is clicked.

### Exercise 29

Use `useState` to keep track of whether the message is visible.

### Exercise 30

Button text should change based on the state ("Show" or "Hide").

### Exercise 31



### Exercise 32

**Task:** Create a counter component with buttons to increase and decrease the count. Style it using inline styles or a CSS file.

### Exercise 33

Prevent the count from going below zero.

### Exercise 34



### Exercise 35

**Task:** Create a component called `NameInput`.

### Exercise 36

Add a text input field.

### Exercise 37

Display a live-updating greeting as the user types their name.

### Exercise 38



### Exercise 39

You’ve now taken your first steps in React! Continue experimenting with hooks and functional components to build more dynamic and interactive web apps.**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [Official React Documentation](https://react.dev/)
- [Introducing Hooks – React Docs](https://react.dev/reference/react/hooks)
- [React Tutorial for Beginners – freeCodeCamp](https://www.freecodecamp.org/news/learn-react-js-in-5-minutes-526472d292f4/)
- [React: useState Hook Explained](https://react.dev/reference/react/useState)
- [React Styling and CSS](https://react.dev/learn/adding-styles)
- 
- **Functional components** are the standard way to build UI in modern React.
- **Hooks** like `useState` allow functional components to have state and respond to user input.
- Rendering and styling components is straightforward and can be done using inline styles or CSS files.
- Practicing with simple interactive components strengthens your understanding of React's core concepts.
- React’s component-based architecture makes it easy to build and maintain complex user interfaces by breaking them into manageable pieces.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
