# Lesson 02: Creating and Using a Custom Hook

**Module:** Module 5: Sharing Logic with Custom Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Build a simple custom hook
- Consume a custom hook in a component

## 📚 Lesson Content

---

# Module 5: Sharing Logic with Custom Hooks  
## Lesson: Creating and Using a Custom Hook  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

In React, hooks are special functions that let you “hook into” React features, such as state and lifecycle methods, from function components. The most commonly used built-in hooks are `useState` and `useEffect`. While these built-in hooks are powerful, sometimes you’ll write similar logic in multiple components — like fetching data, handling forms, or subscribing to events. Copying and pasting code is not ideal because it makes your app harder to maintain.

**Custom hooks** solve this problem by allowing you to extract and reuse stateful logic across different components. A *custom hook* is simply a JavaScript function that starts with the word `use` and may call other hooks inside it. By doing this, you can encapsulate commonly used logic in a reusable function and keep your components clean and focused.

### Why Create Custom Hooks?

- **Reusability:** Move repeated logic into a single function, then use it in multiple components.
- **Separation of Concerns:** Keep your components focused on rendering UI, while custom hooks handle logic.
- **Testability:** It’s easier to test logic in isolation when it’s separated into a hook.
- **Readability:** Custom hooks often make your codebase easier to understand.

### How Do Custom Hooks Work?

A custom hook is a regular JavaScript function whose name starts with `use`. Inside, you can call any other hooks. The custom hook can take arguments and return any value, usually state values and functions.

For example, if you often need a counter in your components, you can create a `useCounter` custom hook.

### Basic Structure of a Custom Hook

```jsx
// useCounter.js
import { useState } from 'react';

function useCounter(initialValue = 0) {
  const [count, setCount] = useState(initialValue);

  const increment = () => setCount(count + 1);
  const decrement = () => setCount(count - 1);

  return { count, increment, decrement };
}

export default useCounter;
```

- The function follows the naming convention: `useCounter`.
- It uses `useState` internally.
- It returns an object with the current count and functions to modify it.

### Using a Custom Hook in a Component

You use a custom hook just like a built-in hook, at the top level of your component. The values returned by the custom hook can be used in your component’s JSX or logic.

```jsx
import React from 'react';
import useCounter from './useCounter';

function CounterComponent() {
  const { count, increment, decrement } = useCounter();

  return (
    <div>
      <p>Count: {count}</p>
      <button onClick={increment}>Increase</button>
      <button onClick={decrement}>Decrease</button>
    </div>
  );
}
```

### Rules for Custom Hooks

- **Name must start with `use`** (e.g., `useCounter`, `useFetch`).
- **Call hooks only at the top level of your function** (not inside loops, conditions, or nested functions), to ensure React preserves the correct state.
- **Only call hooks from React function components or other custom hooks**.

### Summary

Custom hooks are a powerful feature that helps you write DRY (Don't Repeat Yourself), maintainable, and readable React code. By extracting logic into custom hooks, you make it reusable and your components simpler.

---

## 2. Step-by-Step Examples with Code

Let’s walk through building and using a simple custom hook called `useCounter`.

### Step 1: Create the Custom Hook

**File: `useCounter.js`**

```jsx
import { useState } from 'react';

function useCounter(initialValue = 0) {
  const [count, setCount] = useState(initialValue);

  const increment = () => setCount(count => count + 1);
  const decrement = () => setCount(count => count - 1);
  const reset = () => setCount(initialValue);

  return { count, increment, decrement, reset };
}

export default useCounter;
```

**Explanation:**
- `useCounter` manages a `count` state.
- It provides three actions: `increment`, `decrement`, and `reset`.
- The initial value can be set when calling the hook.

### Step 2: Use the Custom Hook in a Component

**File: `Counter.js`**

```jsx
import React from 'react';
import useCounter from './useCounter';

function Counter() {
  const { count, increment, decrement, reset } = useCounter(5); // Initial value is 5

  return (
    <div>
      <h2>Counter Example</h2>
      <p>Value: {count}</p>
      <button onClick={increment}>+1</button>
      <button onClick={decrement}>-1</button>
      <button onClick={reset}>Reset</button>
    </div>
  );
}

export default Counter;
```

**How it works:**
- `useCounter` is called in the `Counter` component, providing the current count and action functions.
- The component renders buttons to interact with the counter.

### Step 3: Use the Component in Your App

**File: `App.js`**

```jsx
import React from 'react';
import Counter from './Counter';

function App() {
  return (
    <div>
      <h1>Custom Hook Demo</h1>
      <Counter />
    </div>
  );
}

export default App;
```

### Step 4: Custom Hook in Multiple Components

You can use `useCounter` in any component where you need counter logic:

```jsx
import useCounter from './useCounter';

function AnotherCounter() {
  const { count, increment } = useCounter();

  return (
    <div>
      <p>Another counter: {count}</p>
      <button onClick={increment}>Add</button>
    </div>
  );
}
```

---

## 3. Hands-on Exercises

### Exercise 1: Build and Use `useCounter` (Easy)

- Create a custom hook called `useCounter` that provides a `count` state and `increment`/`decrement` functions.
- Use it in a component to display and update the count.

### Exercise 2: Create `useToggle` Hook (Medium)

- Write a custom hook called `useToggle` to manage a boolean state (e.g., show/hide, on/off).
- Use it in a component to toggle visibility of a message.

**Example:**
```jsx
const { value, toggle } = useToggle(false);
```

### Exercise 3: Pass Arguments to Custom Hooks (Medium)

- Modify your `useCounter` so it accepts an initial value as a parameter.
- Use it in two components, each with a different starting count.

### Exercise 4: Create `useInput` Hook (Challenging)

- Write a custom hook called `useInput` that manages an input’s value and provides an `onChange` handler.
- Use it in a form to manage input state easily.

**Example:**
```jsx
const { value, onChange } = useInput('');
<input value={value} onChange={onChange} />
```

---

## 4. Additional Resources for Further Learning

- [React Docs: Building Your Own Hooks](https://react.dev/learn/reusing-logic-with-custom-hooks)
- [React Docs: Rules of Hooks](https://react.dev/reference/react/hooks#rules-of-hooks)
- [Kent C. Dodds: Custom React Hooks – What, Why, and How](https://kentcdodds.com/blog/how-to-write-a-custom-react-hook)
- [useHooks.com - Collection of Useful Custom Hooks](https://usehooks.com/)
- [Egghead.io: Build Custom React Hooks](https://egghead.io/lessons/react-build-a-custom-react-hook)

---

## 5. Key Takeaways and Summary

- **Custom hooks** are functions that let you extract and reuse stateful logic across components.
- They are regular functions that start with `use` and may call other hooks internally.
- Custom hooks improve code reusability, readability, and testability.
- To use a custom hook, call it at the top level of your component and use the returned values/functions.
- You can pass parameters to custom hooks to make them more flexible.
- Always follow the [Rules of Hooks](https://react.dev/reference/react/hooks#rules-of-hooks).

**Summary:**  
Custom hooks are an essential tool for writing clean, reusable code in modern React applications. By moving common logic into custom hooks, you keep your components focused on rendering UI and make your codebase easier to manage and scale. Practice building and using custom hooks to get comfortable sharing logic the React way!

---

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Skill Level:** Beginner

### Exercise 2

Custom hooks** solve this problem by allowing you to extract and reuse stateful logic across different components. A *custom hook* is simply a JavaScript function that starts with the word `use` and may call other hooks inside it. By doing this, you can encapsulate commonly used logic in a reusable function and keep your components clean and focused.

### Exercise 3

File: `useCounter.js`**

### Exercise 4

Explanation:**

### Exercise 5

File: `Counter.js`**

### Exercise 6

How it works:**

### Exercise 7

File: `App.js`**

### Exercise 8

Create a custom hook called `useCounter` that provides a `count` state and `increment`/`decrement` functions.

### Exercise 9

Use it in a component to display and update the count.

### Exercise 10

Write a custom hook called `useToggle` to manage a boolean state (e.g., show/hide, on/off).

### Exercise 11

Use it in a component to toggle visibility of a message.

### Exercise 12

Example:**

### Exercise 13

Modify your `useCounter` so it accepts an initial value as a parameter.

### Exercise 14

Use it in two components, each with a different starting count.

### Exercise 15

Write a custom hook called `useInput` that manages an input’s value and provides an `onChange` handler.

### Exercise 16

Use it in a form to manage input state easily.

### Exercise 17

Example:**

### Exercise 18



### Exercise 19

Summary:**

### Exercise 20



## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Docs: Building Your Own Hooks](https://react.dev/learn/reusing-logic-with-custom-hooks)
- [React Docs: Rules of Hooks](https://react.dev/reference/react/hooks#rules-of-hooks)
- [Kent C. Dodds: Custom React Hooks – What, Why, and How](https://kentcdodds.com/blog/how-to-write-a-custom-react-hook)
- [useHooks.com - Collection of Useful Custom Hooks](https://usehooks.com/)
- [Egghead.io: Build Custom React Hooks](https://egghead.io/lessons/react-build-a-custom-react-hook)
- 
- **Custom hooks** are functions that let you extract and reuse stateful logic across components.
- They are regular functions that start with `use` and may call other hooks internally.
- Custom hooks improve code reusability, readability, and testability.
- To use a custom hook, call it at the top level of your component and use the returned values/functions.
- You can pass parameters to custom hooks to make them more flexible.
- Always follow the [Rules of Hooks](https://react.dev/reference/react/hooks#rules-of-hooks).

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
