# Lesson 03: Basic Hooks: useState

**Module:** Introduction to Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Learn to manage state in functional components using useState
- Understand when and how to use state effectively

## 📚 Lesson Content

## Module: Introduction to Hooks
### Lesson: Basic Hooks: useState
#### Topic: React Hooks
#### Skill Level: Beginner
#### Language: English

---

### Learning Objectives:
- Learn to manage state in functional components using `useState`.
- Understand when and how to use state effectively.

---

### 1. Comprehensive Explanation of the Concepts

In React, managing state is crucial for handling data that changes over time in your application. Before the introduction of Hooks in React 16.8, state management was primarily handled by class components. However, with the introduction of Hooks, functional components have become equally powerful for managing state, side effects, context, and more.

**What is `useState`?**
`useState` is a Hook that allows you to add React state to functional components. It is a function that lets you keep local state in a functional component. When you call it, you receive a pair: the current state value and a function that lets you update it.

**Why Use `useState`?**
Using `useState` makes your component more readable and easier to maintain. It encapsulates the state management logic within the component, making it clear when and why your component might re-render.

**How Does `useState` Work?**
The `useState` function takes the initial state as an argument and returns an array containing the current state value and a function to update this value. When the update function is called, the component re-renders with the new state.

### 2. Step-by-Step Examples with Code

#### Example 1: Counter Component
Let's create a simple counter that increments by 1 each time a button is clicked.

```javascript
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

export default Counter;
```

In this example:
- We start by importing `useState` from React.
- `useState(0)` sets the initial count state to zero. `count` is the current state, and `setCount` is the function that updates the state.
- When the button is clicked, `setCount` is called with the new state value, which re-renders the component with the updated count.

### 3. Hands-On Exercises

**Exercise 1: Basic Counter**
- Create a component that uses `useState` to track the number of times a button has been clicked.

**Exercise 2: Temperature Converter**
- Build a component with two inputs for entering temperatures in Celsius and Fahrenheit. Updating one should update the other.

**Exercise 3: To-Do List**
- Create a to-do list where users can add items to a list and remove them. Use `useState` to manage the list items.

### 4. Additional Resources for Further Learning

- React Official Documentation on Hooks: [React Docs - Hooks](https://reactjs.org/docs/hooks-intro.html)
- Video Tutorials: React Hooks on [freeCodeCamp YouTube Channel](https://www.youtube.com/freecodecamp)
- Interactive Learning: [Scrimba - Learn React Hooks](https://scrimba.com/learn/reacthooks)

### 5. Key Takeaways and Summary

- `useState` is a fundamental Hook in React for adding state to functional components.
- It returns an array with the state value and a function to update this value.
- Using `useState` allows for cleaner, more functional component structures.
- Practical understanding through building simple applications like counters and to-do lists can solidify your grasp of state management in React.

By integrating `useState` effectively, you can build dynamic and responsive applications. Practice through various examples and challenges to master this essential React Hook.

--- 

This structured lesson plan should provide beginners with a clear path from understanding the basic concept of `useState` to applying it in practical, real-world component scenarios.

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

What is `useState`?**

### Exercise 2

Why Use `useState`?**

### Exercise 3

How Does `useState` Work?**

### Exercise 4

Exercise 1: Basic Counter**

### Exercise 5

Create a component that uses `useState` to track the number of times a button has been clicked.

### Exercise 6

Exercise 2: Temperature Converter**

### Exercise 7

Build a component with two inputs for entering temperatures in Celsius and Fahrenheit. Updating one should update the other.

### Exercise 8

Exercise 3: To-Do List**

### Exercise 9

Create a to-do list where users can add items to a list and remove them. Use `useState` to manage the list items.

### Exercise 10



## 📖 Additional Resources

Explore these resources for deeper understanding:

- React Official Documentation on Hooks: [React Docs - Hooks](https://reactjs.org/docs/hooks-intro.html)
- Video Tutorials: React Hooks on [freeCodeCamp YouTube Channel](https://www.youtube.com/freecodecamp)
- Interactive Learning: [Scrimba - Learn React Hooks](https://scrimba.com/learn/reacthooks)
- `useState` is a fundamental Hook in React for adding state to functional components.
- It returns an array with the state value and a function to update this value.
- Using `useState` allows for cleaner, more functional component structures.
- Practical understanding through building simple applications like counters and to-do lists can solidify your grasp of state management in React.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
