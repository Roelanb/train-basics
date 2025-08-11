# Lesson 02: Functional vs. Class Components

**Module:** Module 1: Introduction to React and Functional Components  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Identify differences between functional and class components
- Convert a class component into a functional component

## 📚 Lesson Content

---
# Module 1: Introduction to React and Functional Components

## Lesson: Functional vs. Class Components  
**Topic:** React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What Are React Components?

React is a JavaScript library for building user interfaces. The core building blocks of any React application are **components**. Components let you split the UI into independent, reusable pieces. There are two main types of components in React:

- **Class Components**
- **Functional Components**

---

### Class Components

Class components are the older way to define components in React. They are JavaScript classes that extend `React.Component` and must include a `render()` method. Class components can use additional features such as **state** and **lifecycle methods** (e.g., `componentDidMount`, `componentDidUpdate`).

**Example:**
```jsx
import React, { Component } from 'react';

class Welcome extends Component {
  render() {
    return <h1>Hello, {this.props.name}!</h1>;
  }
}
```

---

### Functional Components

Functional components are simply JavaScript functions that accept `props` as an argument and return JSX. They were originally limited and could not manage state or use lifecycle methods. However, **since React 16.8, functional components can use "hooks"** to add state and other features.

**Example:**
```jsx
function Welcome(props) {
  return <h1>Hello, {props.name}!</h1>;
}
```
Or using arrow function syntax:
```jsx
const Welcome = (props) => <h1>Hello, {props.name}!</h1>;
```

---

### Functional vs. Class Components: The Differences

| Feature           | Class Component                        | Functional Component                  |
|-------------------|---------------------------------------|---------------------------------------|
| Syntax            | ES6 class, `render()` method          | JavaScript function                   |
| State             | `this.state`, `this.setState()`       | `useState` hook                       |
| Lifecycle Methods | Yes                                   | Use `useEffect` and other hooks       |
| `this` keyword    | Required                              | Not required                          |
| Boilerplate       | More                                  | Less                                  |
| Performance       | Similar since Hooks                   | Similar since Hooks                   |

---

### Introduction to React Hooks

**React Hooks** are special functions that let you “hook into” React features from functional components. The most common hooks are:

- `useState`: To add state to functional components.
- `useEffect`: To perform side effects (like fetching data).
- Other hooks: `useContext`, `useReducer`, etc.

Hooks allow you to use all the features of React that were previously only available in class components—**without writing a class**.

---

### Why Prefer Functional Components and Hooks?

- **Simplicity:** Functional components are easier to read and write.
- **Less Boilerplate:** No need for `constructor`, `this`, or `render()` methods.
- **Encouraged by React Team:** The React team recommends using functional components and hooks for new code.
- **More Powerful:** Hooks allow you to share logic between components (custom hooks), and component code is easier to manage.

---

## 2. Step-by-Step Examples

### Example 1: A Simple Class Component with State
```jsx
import React, { Component } from 'react';

class Counter extends Component {
  constructor(props) {
    super(props);
    this.state = { count: 0 };
  }

  increment = () => {
    this.setState({ count: this.state.count + 1 });
  };

  render() {
    return (
      <div>
        <p>You clicked {this.state.count} times</p>
        <button onClick={this.increment}>Click me</button>
      </div>
    );
  }
}

export default Counter;
```

---

### Example 2: The Same Component as a Functional Component Using Hooks

```jsx
import React, { useState } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

  const increment = () => setCount(count + 1);

  return (
    <div>
      <p>You clicked {count} times</p>
      <button onClick={increment}>Click me</button>
    </div>
  );
}

export default Counter;
```

#### Key Points:
- `useState(0)` initializes the state variable `count` to 0.
- `setCount` is used to update `count`.
- No need for `constructor`, `this`, or `render()`.

---

### Example 3: Adding Side Effects with useEffect

Suppose you want to update the document title each time the count changes.

#### Class Component:
```jsx
class Counter extends Component {
  constructor(props) {
    super(props);
    this.state = { count: 0 };
  }

  componentDidUpdate() {
    document.title = `Clicked ${this.state.count} times`;
  }

  increment = () => {
    this.setState({ count: this.state.count + 1 });
  };

  render() {
    return (
      <div>
        <p>You clicked {this.state.count} times</p>
        <button onClick={this.increment}>Click me</button>
      </div>
    );
  }
}
```

#### Functional Component with useEffect:
```jsx
import React, { useState, useEffect } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

  useEffect(() => {
    document.title = `Clicked ${count} times`;
  }, [count]); // Only runs when count changes

  return (
    <div>
      <p>You clicked {count} times</p>
      <button onClick={() => setCount(count + 1)}>Click me</button>
    </div>
  );
}
```

---

## 3. Hands-On Exercises

### Exercise 1: Identify the Component Type (Beginner)
Given the following code snippet, identify whether it is a class component or a functional component.

```jsx
function Greeting(props) {
  return <h2>Welcome, {props.name}!</h2>;
}
```

**Task:**  
- Is this a class or a functional component?

---

### Exercise 2: Convert a Class Component to Functional (Intermediate)

Given the following class component, convert it to a functional component using hooks:

```jsx
import React, { Component } from 'react';

class Message extends Component {
  constructor(props) {
    super(props);
    this.state = { message: "Hello, World!" };
  }

  updateMessage = () => {
    this.setState({ message: "You clicked the button!" });
  };

  render() {
    return (
      <div>
        <p>{this.state.message}</p>
        <button onClick={this.updateMessage}>Click me</button>
      </div>
    );
  }
}

export default Message;
```

---

### Exercise 3: Add State to a Functional Component (Beginner)

Write a functional component named `ClickCounter` that displays a button and a counter. Each time the button is clicked, the counter should increase by one.

---

### Exercise 4: Use useEffect for Side Effects (Challenging)

Enhance your `ClickCounter` component to update the document title with the current counter value every time it changes.

---

## 4. Additional Resources

- [React Official Documentation – Components and Props](https://react.dev/learn/your-first-component)
- [React Official Documentation – Introducing Hooks](https://react.dev/learn/state-a-components-memory)
- [React Hooks API Reference](https://react.dev/reference/react)
- [Codecademy: Learn React](https://www.codecademy.com/learn/react-101)
- [FreeCodeCamp: React Hooks Guide](https://www.freecodecamp.org/news/an-intro-to-hooks-in-react-3e273dfd0e9b/)

---

## 5. Key Takeaways and Summary

- React components can be written as **class components** or **functional components**.
- Class components use ES6 classes and have access to state and lifecycle methods.
- Functional components are simpler and, with the introduction of **hooks**, can now use state and side effects.
- **Hooks** like `useState` and `useEffect` allow functional components to be as powerful as class components.
- **Converting class components to functional components** usually results in cleaner, more concise, and more readable code.
- The React team recommends using functional components and hooks for new projects.

**Next Steps:**  
Practice converting class components to functional components and using hooks to manage state and side effects. Explore the additional resources to deepen your understanding!

---

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Topic:** React Hooks

### Exercise 2

Skill Level:** Beginner

### Exercise 3

Example:**

### Exercise 4

Example:**

### Exercise 5

React Hooks** are special functions that let you “hook into” React features from functional components. The most common hooks are:

### Exercise 6

Task:**

### Exercise 7

Is this a class or a functional component?

### Exercise 8



### Exercise 9



### Exercise 10



### Exercise 11



### Exercise 12

Next Steps:**

### Exercise 13



## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Official Documentation – Components and Props](https://react.dev/learn/your-first-component)
- [React Official Documentation – Introducing Hooks](https://react.dev/learn/state-a-components-memory)
- [React Hooks API Reference](https://react.dev/reference/react)
- [Codecademy: Learn React](https://www.codecademy.com/learn/react-101)
- [FreeCodeCamp: React Hooks Guide](https://www.freecodecamp.org/news/an-intro-to-hooks-in-react-3e273dfd0e9b/)
- 
- React components can be written as **class components** or **functional components**.
- Class components use ES6 classes and have access to state and lifecycle methods.
- Functional components are simpler and, with the introduction of **hooks**, can now use state and side effects.
- **Hooks** like `useState` and `useEffect` allow functional components to be as powerful as class components.
- **Converting class components to functional components** usually results in cleaner, more concise, and more readable code.
- The React team recommends using functional components and hooks for new projects.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
