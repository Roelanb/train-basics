# Lesson 01: What is React?

**Module:** Introduction to React and Basic Concepts  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Understand the purpose and advantages of using React
- Learn the history and evolution of React

## 📚 Lesson Content

### Module: Introduction to React and Basic Concepts
#### Lesson: What is React?
#### Topic: React Hooks
#### Skill Level: Beginner
#### Language: English

---

### Learning Objectives:
- Understand the purpose and advantages of using React.
- Learn the history and evolution of React.

---

### 1. Comprehensive Explanation of the Concepts

**Introduction to React**

React is a powerful JavaScript library used for building user interfaces, particularly for single-page applications where you need a fast interaction with the user. Developed by Facebook in 2013, React has grown in popularity due to its simplicity, scalability, and speed.

**Core Features of React:**
- **JSX (JavaScript XML):** React uses JSX for templating instead of regular JavaScript. It allows HTML to be written in React.
- **Components:** React is all about components. You build your UI as a collection of components that manage their own state.
- **Virtual DOM:** React creates a virtual DOM. When a component’s state changes, React updates this Virtual DOM, then efficiently updates the real DOM to match the Virtual DOM.

**Evolution of React:**
React's design was influenced by XHP, an HTML component framework for PHP. It was initially released in 2013, and has since undergone several updates:
- **React Fiber (React 16.x):** A complete rewrite of the React core, improving perceived performance for complex applications via virtual DOM.
- **Hooks (React 16.8):** Introduced in 2018, hooks are functions that let developers "hook into" React state and lifecycle features from function components.

**What are React Hooks?**

React Hooks are functions that allow you to hook into React state and lifecycle features from function components. They make it possible to organize the logic inside a component into reusable isolated units:

- **useState:** This hook lets you add React state to function components.
- **useEffect:** Lets you perform side effects in function components.
- **useContext:** Allows you to subscribe to React context without introducing nesting.

**Advantages of Using React Hooks:**
- **Simplification of components by reducing code duplication and huge classes.**
- **Hooks can be reused among different components.**
- **Better code composition leads to improved unit testing.**
- **Enhanced code readability and maintenance.**

### 2. Step-by-Step Examples with Code

**Example 1: Using useState**

```javascript
import React, { useState } from 'react';

function Counter() {
  // Declare a new state variable, which we'll call "count"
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

**Example 2: Using useEffect**

```javascript
import React, { useState, useEffect } from 'react';

function Timer() {
  const [seconds, setSeconds] = useState(0);

  useEffect(() => {
    const interval = setInterval(() => {
      setSeconds(seconds + 1);
    }, 1000);
    return () => clearInterval(interval);
  }, [seconds]);

  return <div>Timer: {seconds} Seconds</div>;
}
```

### 3. Hands-On Exercises

**Exercise 1: Basic Counter**
- Create a React function component using `useState` that increments and decrements a counter.

**Exercise 2: Theme Toggler**
- Implement a component that uses `useState` to toggle between dark and light themes.

**Exercise 3: Fetch and Display Data**
- Use `useEffect` to fetch data from an API (e.g., JSONPlaceholder) and display it.

### 4. Additional Resources for Further Learning

- **Official React Documentation:** [Reactjs.org](https://reactjs.org/)
- **React Tutorial for Beginners:** [freeCodeCamp.org](https://www.freecodecamp.org/)
- **Scrimba - Interactive Coding Screencasts:** [Scrimba.com](https://scrimba.com/)

### 5. Key Takeaways and Summary

**Key Takeaways:**
- React is a powerful library for building user interfaces, notable for its use of JSX, components, and the Virtual DOM.
- React Hooks allow for managing state and lifecycle in function components, leading to cleaner and more reusable code.
- Understanding and applying React Hooks is fundamental for modern React development.

By mastering the basic concepts and Hooks in React, you are well on your way to becoming proficient in building dynamic and responsive web applications.

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Introduction to React**

### Exercise 2

Core Features of React:**

### Exercise 3

Evolution of React:**

### Exercise 4

What are React Hooks?**

### Exercise 5

Advantages of Using React Hooks:**

### Exercise 6

Example 1: Using useState**

### Exercise 7

Example 2: Using useEffect**

### Exercise 8

Exercise 1: Basic Counter**

### Exercise 9

Create a React function component using `useState` that increments and decrements a counter.

### Exercise 10

Exercise 2: Theme Toggler**

### Exercise 11

Implement a component that uses `useState` to toggle between dark and light themes.

### Exercise 12

Exercise 3: Fetch and Display Data**

### Exercise 13

Use `useEffect` to fetch data from an API (e.g., JSONPlaceholder) and display it.

### Exercise 14

Key Takeaways:**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- **Official React Documentation:** [Reactjs.org](https://reactjs.org/)
- **React Tutorial for Beginners:** [freeCodeCamp.org](https://www.freecodecamp.org/)
- **Scrimba - Interactive Coding Screencasts:** [Scrimba.com](https://scrimba.com/)
- React is a powerful library for building user interfaces, notable for its use of JSX, components, and the Virtual DOM.
- React Hooks allow for managing state and lifecycle in function components, leading to cleaner and more reusable code.
- Understanding and applying React Hooks is fundamental for modern React development.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
