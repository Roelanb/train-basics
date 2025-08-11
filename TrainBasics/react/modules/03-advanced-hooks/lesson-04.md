# Lesson 04: Performance Optimization with Hooks

**Module:** Advanced Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Understand useMemo and useCallback hooks
- Learn to optimize component performance

## 📚 Lesson Content

## Advanced Hooks Module: Performance Optimization with Hooks

### Topic: React Hooks
**Skill Level:** Beginner
**Language:** English

---

### Learning Objectives:
1. Understand useMemo and useCallback hooks.
2. Learn to optimize component performance.

---

### 1. Comprehensive Explanation of the Concepts

React hooks, introduced in React 16.8, allow you to use state and other React features without writing a class. Among these hooks, `useMemo` and `useCallback` are crucial for optimizing the performance of your components, especially in complex applications.

#### **useMemo Hook**
`useMemo` is a hook used to memoize expensive functions so that you can avoid executing them on every render. It only recalculates the memoized value when one of its dependencies has changed. This is particularly useful for expensive calculations, complex objects, or components that rely on heavy computation.

Syntax:
```javascript
const memoizedValue = useMemo(() => computeExpensiveValue(a, b), [a, b]);
```
Here, `computeExpensiveValue` is only re-evaluated when either `a` or `b` changes.

#### **useCallback Hook**
Similar to `useMemo`, the `useCallback` hook returns a memoized version of the callback function that only changes if one of the dependencies has changed. This is useful when passing callbacks to optimized child components that rely on reference equality to prevent unnecessary renders.

Syntax:
```javascript
const memoizedCallback = useCallback(() => {
    doSomething(a, b);
}, [a, b]);
```
This ensures that `doSomething` is not recreated unless `a` or `b` changes.

#### **Why Performance Optimization?**
In React, components re-render every time their state changes or their parent components render. This can lead to sluggish performance in complex applications. By preventing unnecessary renders or computations, `useMemo` and `useCallback` help in keeping your React applications performant and snappy.

### 2. Step-by-Step Examples with Code

#### **Example 1: Using useMemo**
Imagine you have a component that calculates the sum of an array every time it renders. Here's how you can optimize it with `useMemo`:

```javascript
import React, { useMemo } from 'react';

function SumArray({ numbers }) {
    const sum = useMemo(() => {
        console.log('Calculating sum...');
        return numbers.reduce((total, num) => total + num, 0);
    }, [numbers]);

    return <h1>Sum: {sum}</h1>;
}
```

#### **Example 2: Using useCallback**
Consider a component that needs to pass a click handler to a child component:

```javascript
import React, { useCallback } from 'react';

function ClickCounter({ onCount }) {
    return <button onClick={onCount}>Count</button>;
}

function ParentComponent() {
    const handleCount = useCallback(() => {
        console.log('Button clicked');
    }, []);

    return <ClickCounter onCount={handleCount} />;
}
```

### 3. Hands-on Exercises

**Exercise 1: Basic useMemo Usage**
- Create a React component that accepts an array of numbers and uses `useMemo` to calculate and display the average.

**Exercise 2: Intermediate useCallback Usage**
- Modify an existing component that takes a function as a prop. Use `useCallback` to ensure the function does not cause unnecessary re-renders.

**Exercise 3: Advanced Scenario**
- Combine `useMemo` and `useCallback` in a single component to handle both data processing and functions that interact with that data.

### 4. Additional Resources for Further Learning

- [React Official Documentation on Hooks](https://reactjs.org/docs/hooks-intro.html)
- [useMemo and useCallback Explained](https://blog.logrocket.com/guide-to-react-usememo-hook/)
- [React Optimization Techniques](https://kentcdodds.com/blog/usememo-and-usecallback)

### 5. Key Takeaways and Summary

- `useMemo` and `useCallback` are powerful hooks for optimizing React applications, preventing unnecessary computations and re-renders.
- Use `useMemo` to memoize expensive calculations and `useCallback` to memoize functions, especially when passing them down to child components.
- Remember to specify dependencies correctly to avoid stale closures and ensure your hooks work as expected.
- Practice using these hooks to become familiar with scenarios where they can improve component performance.

By mastering `useMemo` and `useCallback`, you can significantly enhance the responsiveness and performance of your React applications.

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Skill Level:** Beginner

### Exercise 2

Language:** English

### Exercise 3

Exercise 1: Basic useMemo Usage**

### Exercise 4

Create a React component that accepts an array of numbers and uses `useMemo` to calculate and display the average.

### Exercise 5

Exercise 2: Intermediate useCallback Usage**

### Exercise 6

Modify an existing component that takes a function as a prop. Use `useCallback` to ensure the function does not cause unnecessary re-renders.

### Exercise 7

Exercise 3: Advanced Scenario**

### Exercise 8

Combine `useMemo` and `useCallback` in a single component to handle both data processing and functions that interact with that data.

### Exercise 9

Practice using these hooks to become familiar with scenarios where they can improve component performance.

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Official Documentation on Hooks](https://reactjs.org/docs/hooks-intro.html)
- [useMemo and useCallback Explained](https://blog.logrocket.com/guide-to-react-usememo-hook/)
- [React Optimization Techniques](https://kentcdodds.com/blog/usememo-and-usecallback)
- `useMemo` and `useCallback` are powerful hooks for optimizing React applications, preventing unnecessary computations and re-renders.
- Use `useMemo` to memoize expensive calculations and `useCallback` to memoize functions, especially when passing them down to child components.
- Remember to specify dependencies correctly to avoid stale closures and ensure your hooks work as expected.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
