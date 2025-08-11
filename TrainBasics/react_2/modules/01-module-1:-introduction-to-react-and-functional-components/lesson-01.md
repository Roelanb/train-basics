# Lesson 01: What is React? Why Hooks?

**Module:** Module 1: Introduction to React and Functional Components  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Describe the core concepts of React
- Explain the motivation for React Hooks

## 📚 Lesson Content

---
# Module 1: Introduction to React and Functional Components  
## Lesson: What is React? Why Hooks?  
### Topic: React Hooks

---

## 1. Comprehensive Explanation

### What is React?

**React** is a popular open-source JavaScript library for building user interfaces, particularly single-page applications where you need a fast, interactive experience. Developed by Facebook, React allows developers to create large web applications that can update and render efficiently in response to changing data.

**Core Concepts of React:**

- **Components:** The building blocks of any React app. Components are reusable, independent pieces of UI, written as JavaScript functions or classes.
- **JSX:** A syntax extension for JavaScript that looks similar to HTML. It allows you to describe what the UI should look like.
- **State:** An object that determines how a component renders and behaves. State is mutable and managed within the component.
- **Props (Properties):** Inputs to components that allow data to be passed from parent to child components.
- **Virtual DOM:** React uses a virtual (in-memory) DOM to optimize updates and rendering, leading to better performance.

### Why React Hooks?

React originally introduced **class components**, where features like state management, lifecycle methods, and side effects were handled inside classes. However, class components can become complex and harder to manage as your application grows.

**Hooks** were introduced in React 16.8 to address these issues and bring powerful features to functional components:

#### Motivation for React Hooks:

1. **Simplify Components**  
   Hooks let you use state and other React features without writing a class. This makes components easier to read, test, and maintain.

2. **Code Reusability**  
   Before hooks, sharing logic between components meant using patterns like higher-order components or render props, which could make the code complex and harder to follow. Hooks allow for extracting reusable logic into custom hooks.

3. **Avoid "this" Keyword Issues**  
   Class components use `this` to refer to the component instance, which can be confusing (especially for beginners). Hooks eliminate the need for `this`, making code easier to understand.

4. **Better Organization of Logic**  
   In class components, related code (such as fetching data and cleaning up resources) is often split across different lifecycle methods. Hooks let you organize logic by functionality, not by lifecycle events.

#### What are React Hooks?

**Hooks** are special functions that let you "hook into" React features in functional components. The most commonly used hooks include:

- `useState`: Adds state to a functional component.
- `useEffect`: Performs side effects (like data fetching, subscriptions, etc.) in function components.
- `useContext`: Accesses context data without wrapping components.

**Example: Without Hooks (Class Component)**
```jsx
class Counter extends React.Component {
  constructor(props) {
    super(props);
    this.state = { count: 0 };
  }
  render() {
    return (
      <div>
        <p>You clicked {this.state.count} times</p>
        <button onClick={() => this.setState({ count: this.state.count + 1 })}>
          Click me
        </button>
      </div>
    );
  }
}
```

**Example: With Hooks (Functional Component)**
```jsx
import React, { useState } from 'react';

function Counter() {
  const [count, setCount] = useState(0);
  return (
    <div>
      <p>You clicked {count} times</p>
      <button onClick={() => setCount(count + 1)}>
        Click me
      </button>
    </div>
  );
}
```

As you can see, hooks make the code cleaner, shorter, and easier to follow!

---

## 2. Step-by-Step Examples

### Example 1: Adding State with `useState`

**Step 1:** Import `useState` from React.
```jsx
import React, { useState } from 'react';
```

**Step 2:** Create a functional component and declare a state variable.
```jsx
function Counter() {
  // Declare a state variable "count", initialized to 0
  const [count, setCount] = useState(0);

  // Render the UI
  return (
    <div>
      <p>You clicked {count} times</p>
      <button onClick={() => setCount(count + 1)}>
        Click me
      </button>
    </div>
  );
}
```

**Explanation:**  
- `useState(0)` sets the initial value of `count` to 0.
- `setCount` is a function to update the value of `count`.
- Every time you click the button, `setCount(count + 1)` updates the count and the UI re-renders.

### Example 2: Using `useEffect` for Side Effects

Let's fetch data from an API when the component mounts.

```jsx
import React, { useState, useEffect } from 'react';

function DataFetcher() {
  const [data, setData] = useState(null);

  useEffect(() => {
    // This code runs after the component mounts
    fetch('https://jsonplaceholder.typicode.com/posts/1')
      .then(response => response.json())
      .then(json => setData(json));
  }, []); // The empty array means this runs only once

  return (
    <div>
      <h3>Post Data</h3>
      {data ? (
        <pre>{JSON.stringify(data, null, 2)}</pre>
      ) : (
        <p>Loading...</p>
      )}
    </div>
  );
}
```

**Explanation:**  
- `useEffect` runs after the component renders.
- By passing an empty array (`[]`), the effect runs only once, similar to `componentDidMount` in class components.

---

## 3. Hands-on Exercises

**Exercise 1 (Easy):**  
Create a functional component called `ClickTracker` that displays a button and shows how many times it has been clicked. Use the `useState` hook.

**Exercise 2 (Medium):**  
Create a functional component called `NameInput` with an input field. Display the name as the user types, using `useState` to keep track of the input value.

**Exercise 3 (Medium):**  
Modify the `ClickTracker` component so that whenever the count changes, the page title updates to show the current count. Use the `useEffect` hook.

**Exercise 4 (Challenging):**  
Create a simple timer component that increments a counter every second using `useState` and `useEffect`. Add a button to start and stop the timer.

---

## 4. Additional Resources

- [Official React Documentation: Introducing Hooks](https://react.dev/learn/using-state-with-hooks)
- [React Hooks API Reference](https://react.dev/reference/react)
- [React Tutorial for Beginners](https://react.dev/learn/tutorial-tic-tac-toe)
- [useEffect Guide](https://www.smashingmagazine.com/2020/06/understanding-react-useeffect-hook/)
- [freeCodeCamp: Introduction to React Hooks](https://www.freecodecamp.org/news/an-introduction-to-react-hooks/)

---

## 5. Key Takeaways and Summary

- **React** is a powerful library for building dynamic user interfaces using components.
- **Hooks** like `useState` and `useEffect` allow functional components to have state and side effects, making code simpler and more reusable.
- Hooks were introduced to solve issues with class components, such as complexity, code duplication, and confusing lifecycle methods.
- Using hooks, you can write cleaner, easier-to-understand components, and share logic easily between them.
- Practice is essential! Try the exercises above to get comfortable with hooks.

**In the next lessons, you’ll dive deeper into using hooks and building more complex applications with React!**

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

React** is a popular open-source JavaScript library for building user interfaces, particularly single-page applications where you need a fast, interactive experience. Developed by Facebook, React allows developers to create large web applications that can update and render efficiently in response to changing data.

### Exercise 2

Core Concepts of React:**

### Exercise 3

Hooks** were introduced in React 16.8 to address these issues and bring powerful features to functional components:

### Exercise 4

Hooks** are special functions that let you "hook into" React features in functional components. The most commonly used hooks include:

### Exercise 5

Example: Without Hooks (Class Component)**

### Exercise 6

Example: With Hooks (Functional Component)**

### Exercise 7

Step 1:** Import `useState` from React.

### Exercise 8

Step 2:** Create a functional component and declare a state variable.

### Exercise 9

Explanation:**

### Exercise 10

Explanation:**

### Exercise 11

Exercise 1 (Easy):**

### Exercise 12

Exercise 2 (Medium):**

### Exercise 13

Exercise 3 (Medium):**

### Exercise 14

Exercise 4 (Challenging):**

### Exercise 15



### Exercise 16

Practice is essential! Try the exercises above to get comfortable with hooks.

### Exercise 17

In the next lessons, you’ll dive deeper into using hooks and building more complex applications with React!**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- `useState`: Adds state to a functional component.
- `useEffect`: Performs side effects (like data fetching, subscriptions, etc.) in function components.
- `useContext`: Accesses context data without wrapping components.
- 
- `useState(0)` sets the initial value of `count` to 0.
- `setCount` is a function to update the value of `count`.
- Every time you click the button, `setCount(count + 1)` updates the count and the UI re-renders.
- `useEffect` runs after the component renders.
- By passing an empty array (`[]`), the effect runs only once, similar to `componentDidMount` in class components.
- 
- [Official React Documentation: Introducing Hooks](https://react.dev/learn/using-state-with-hooks)
- [React Hooks API Reference](https://react.dev/reference/react)
- [React Tutorial for Beginners](https://react.dev/learn/tutorial-tic-tac-toe)
- [useEffect Guide](https://www.smashingmagazine.com/2020/06/understanding-react-useeffect-hook/)
- [freeCodeCamp: Introduction to React Hooks](https://www.freecodecamp.org/news/an-introduction-to-react-hooks/)
- 
- **React** is a powerful library for building dynamic user interfaces using components.
- **Hooks** like `useState` and `useEffect` allow functional components to have state and side effects, making code simpler and more reusable.
- Hooks were introduced to solve issues with class components, such as complexity, code duplication, and confusing lifecycle methods.
- Using hooks, you can write cleaner, easier-to-understand components, and share logic easily between them.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
