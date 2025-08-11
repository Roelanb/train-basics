# Lesson 01: Creating Your First Custom Hook

**Module:** Custom Hooks and Best Practices  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Understand the concept and benefits of custom hooks
- Create and use a simple custom hook

## 📚 Lesson Content

# Module: Custom Hooks and Best Practices  
## Lesson: Creating Your First Custom Hook  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What are React Hooks?

React hooks are special functions introduced in React 16.8 that let you “hook into” React state and lifecycle features from function components. Before hooks, only class components could manage state and lifecycle methods. With hooks, functional components can do more, leading to simpler and more reusable code.

The most commonly used built-in hooks are:
- `useState`: for adding local state to a component.
- `useEffect`: for side effects (data fetching, subscriptions, etc.).
- `useContext`, `useReducer`, and others.

### What are Custom Hooks?

A **custom hook** is simply a JavaScript function whose name starts with “use” and that may call other hooks inside it. Custom hooks allow you to extract and reuse logic across multiple components. This makes your code more modular, readable, and maintainable.

**Custom hooks do not add new features to React.** Instead, they help you encapsulate logic that uses hooks, so that you can share it across different components, just like you’d do with utility functions.

#### Why Use Custom Hooks?

- **Reuse Code:** Extract component logic into reusable functions.
- **Separation of Concerns:** Keep components focused on UI and delegate logic elsewhere.
- **Cleaner Code:** Avoid repetition and make your components easier to maintain.
- **Encapsulation:** Encapsulate behavior like fetching data, handling forms, or managing timers.

#### Anatomy of a Custom Hook

A custom hook:
- Is a function whose name starts with `use` (by convention and by the React rules of hooks).
- Can use other hooks like `useState`, `useEffect`, etc.
- Returns whatever data or functions are needed.
- Does **not** render any UI components directly.

**Example Use Case:**  
Suppose you have two components (e.g., a search bar and a filter panel) that both need to keep track of the current window width to adjust their layout. Instead of duplicating the logic in each component, you can write a custom hook called `useWindowWidth` and use it in both places.

### Key Rules When Creating Custom Hooks

- **Always start the function name with `use`** so React can enforce the rules of hooks.
- **Only call hooks at the top level** of your custom hook (do not call hooks inside loops, conditions, or nested functions).
- **Only call hooks from React function components or other custom hooks.**

### Benefits of Custom Hooks

1. **Avoid Code Duplication**
   - Instead of copying the same logic in multiple places, extract it into a hook.

2. **Better Readability**
   - Components become smaller and easier to understand, as they focus only on rendering.

3. **Easier Testing**
   - You can test the logic in isolation.

4. **Composability**
   - Combine multiple hooks together to create more complex behaviors.

---

## 2. Step-by-Step Examples with Code

### Example: Creating a Simple Custom Hook (`useCounter`)

Let's create a custom hook that manages a counter.

#### Step 1: Create the Custom Hook

Create a new file called `useCounter.js`:

```javascript
import { useState } from 'react';

function useCounter(initialValue = 0) {
  const [count, setCount] = useState(initialValue);

  const increment = () => setCount(c => c + 1);
  const decrement = () => setCount(c => c - 1);
  const reset = () => setCount(initialValue);

  return { count, increment, decrement, reset };
}

export default useCounter;
```

#### Step 2: Use the Custom Hook in a Component

Now, use this hook in any functional component:

```javascript
import React from 'react';
import useCounter from './useCounter';

function CounterComponent() {
  const { count, increment, decrement, reset } = useCounter(5);

  return (
    <div>
      <h2>Counter: {count}</h2>
      <button onClick={increment}>+1</button>
      <button onClick={decrement}>-1</button>
      <button onClick={reset}>Reset</button>
    </div>
  );
}

export default CounterComponent;
```

#### How it Works

- The `useCounter` hook manages the state (`count`) and provides methods to update it.
- Any component can use `useCounter` to get this logic without repeating code.

### Example: Custom Hook for Window Width (`useWindowWidth`)

```javascript
import { useState, useEffect } from 'react';

function useWindowWidth() {
  const [width, setWidth] = useState(window.innerWidth);

  useEffect(() => {
    function handleResize() {
      setWidth(window.innerWidth);
    }

    window.addEventListener('resize', handleResize);

    // Clean up the event listener when the component unmounts
    return () => window.removeEventListener('resize', handleResize);
  }, []);

  return width;
}

export default useWindowWidth;
```

**Usage:**

```javascript
import React from 'react';
import useWindowWidth from './useWindowWidth';

function ResponsiveComponent() {
  const width = useWindowWidth();

  return (
    <div>
      <p>The window width is {width}px</p>
    </div>
  );
}
```

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Build a `useToggle` Hook

**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Learn to create and use a custom hook for toggling boolean state.

**Description:**

Many UI elements (like modals, dropdowns, checkboxes) use a simple on/off (true/false) state. Creating a `useToggle` custom hook will save time and make your code more readable when implementing such features.

**Instructions:**

1. Create a new file called `useToggle.js` in your project.
2. Write a custom hook named `useToggle` that:
    - Accepts an optional initial value (default is `false`).
    - Returns the current boolean state and a function to toggle it.
3. Create a component (e.g., `ToggleDemo`) that uses `useToggle` to:
    - Show a button labeled “Show/Hide Content.”
    - When clicked, toggles a piece of content (e.g., "Hello World!") on and off.
4. Test the component to verify toggling behavior.

**Expected Outcome:**

- When you click the button, the content appears/disappears.
- The hook manages the toggle state internally.

**Hints:**

- Use `useState` inside your custom hook.
- The toggle function should flip the current value using `setState(prev => !prev)`.

**Sample Solution/Approach:**

`useToggle.js`:
```javascript
import { useState } from 'react';

function useToggle(initialValue = false) {
  const [value, setValue] = useState(initialValue);
  const toggle = () => setValue(v => !v);
  return [value, toggle];
}

export default useToggle;
```

`ToggleDemo.js`:
```javascript
import React from 'react';
import useToggle from './useToggle';

function ToggleDemo() {
  const [isVisible, toggle] = useToggle();

  return (
    <div>
      <button onClick={toggle}>
        {isVisible ? 'Hide Content' : 'Show Content'}
      </button>
      {isVisible && <div>Hello World!</div>}
    </div>
  );
}
```

**Real-World Application:**

This pattern is used for toggling modals, dropdown menus, sidebars, and more in real applications.

**Extension Challenge:**  
Modify the hook to accept a function as an optional argument (e.g., to perform a side effect every time the state toggles).

---

### Exercise 2: Create a `useInput` Hook for Managing Form Fields

**Difficulty:** Beginner/Intermediate  
**Estimated Time:** 25 minutes  
**Objective:** Build a custom hook to manage form input state and simplify event handling.

**Description:**

Managing form input state and change events can get repetitive. Let’s create a `useInput` hook that manages the value and change handler for an input field, making your form components cleaner and more reusable.

**Instructions:**

1. Create a file `useInput.js`.
2. Implement `useInput`:
    - Accepts an initial value.
    - Returns an object containing:
        - `value`: The current input value.
        - `onChange`: A handler to update the value when the input changes.
        - `reset`: A function to reset the value to the initial value.
3. Create a component called `InputDemo` that:
    - Uses `useInput` to manage a text input.
    - Displays the current value below the input box.
    - Has a button to reset the input field.

**Expected Outcome:**

- Typing in the input updates the displayed value.
- Clicking reset clears the input.

**Hints:**

- Your `onChange` handler should use `event.target.value`.
- Return an object for ease of destructuring in the component.

**Sample Solution/Approach:**

`useInput.js`:
```javascript
import { useState } from 'react';

function useInput(initialValue = '') {
  const [value, setValue] = useState(initialValue);

  const onChange = e => setValue(e.target.value);
  const reset = () => setValue(initialValue);

  return { value, onChange, reset };
}

export default useInput;
```

`InputDemo.js`:
```javascript
import React from 'react';
import useInput from './useInput';

function InputDemo() {
  const { value, onChange, reset } = useInput();

  return (
    <div>
      <input type="text" value={value} onChange={onChange} placeholder="Type something..." />
      <p>Current Value: {value}</p>
      <button onClick={reset}>Reset</button>
    </div>
  );
}
```

**Real-World Application:**

Reusing this hook in large forms saves time and makes code DRY (Don’t Repeat Yourself).

**Extension Challenge:**  
Add validation: return an `isValid` property based on a supplied validation function.

---

### Exercise 3: Build a `useDocumentTitle` Hook

**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Use a custom hook to update the browser’s document title from a component.

**Description:**

Many apps need to dynamically set the browser tab’s title (e.g., to show the current page or notifications). Create a custom hook that sets the document title whenever the value changes.

**Instructions:**

1. Create `useDocumentTitle.js`.
2. Write a custom hook `useDocumentTitle` that:
    - Accepts a string parameter representing the new title.
    - Uses `useEffect` to update `document.title` whenever the parameter changes.
3. Create `TitleDemo.js` that:
    - Uses `useInput` from the previous exercise to manage a text input.
    - Calls `useDocumentTitle` with the current input value.
    - Shows the current input value on the page.

**Expected Outcome:**

- Typing in the input updates the browser’s tab title in real time.

**Hints:**

- Remember to include the value in the dependency array of `useEffect`.

**Sample Solution/Approach:**

`useDocumentTitle.js`:
```javascript
import { useEffect } from 'react';

function useDocumentTitle(title) {
  useEffect(() => {
    document.title = title;
  }, [title]);
}

export default useDocumentTitle;
```

`TitleDemo.js`:
```javascript
import React from 'react';
import useInput from './useInput';
import useDocumentTitle from './useDocumentTitle';

function TitleDemo() {
  const { value, onChange } = useInput('Hello!');

  useDocumentTitle(value);

  return (
    <div>
      <input type="text" value={value} onChange={onChange} placeholder="Set document title" />
      <p>Current Title: {value}</p>
    </div>
  );
}
```

**Real-World Application:**

This pattern is used in dashboards, email clients, and apps to reflect the current state in the browser tab.

**Extension Challenge:**  
Save and restore the previous document title when the component unmounts.

---

### Exercise 4: Compose Hooks — Build a Counter with Document Title

**Difficulty:** Challenge  
**Estimated Time:** 25 minutes  
**Objective:** Combine two custom hooks (`useCounter` and `useDocumentTitle`) to build a more powerful, composed behavior.

**Description:**

You’ve created a counter and a document title hook. Now, use both to build a component that increments/decrements a counter and updates the document title to reflect the current count (e.g., “Count: 3”).

**Instructions:**

1. Reuse `useCounter` and `useDocumentTitle` from earlier exercises.
2. Create a new component `CounterTitleDemo`.
3. Inside `CounterTitleDemo`, use `useCounter` to manage the count.
4. Pass a title like `Count: [count]` to `useDocumentTitle` so the browser title updates.
5. Render buttons to increment and decrement, and show the count in the component.

**Expected Outcome:**

- The count is displayed in the UI and browser tab updates as the count changes.

**Hints:**

- Call `useDocumentTitle` after getting the value from `useCounter`.

**Sample Solution/Approach:**

```javascript
import React from 'react';
import useCounter from './useCounter';
import useDocumentTitle from './useDocumentTitle';

function CounterTitleDemo() {
  const { count, increment, decrement } = useCounter(0);

  useDocumentTitle(`Count: ${count}`);

  return (
    <div>
      <h2>Count: {count}</h2>
      <button onClick={increment}>+1</button>
      <button onClick={decrement}>-1</button>
    </div>
  );
}
```

**Real-World Application:**

Composing hooks lets you build complex features from simple, reusable logic — a major benefit in large React applications.

**Extension Challenge:**  
Add a reset button and visually indicate when the count is zero.

---

### Exercise 5: Extract and Refactor Logic into a Custom Hook

**Difficulty:** Intermediate  
**Estimated Time:** 30 minutes  
**Objective:** Practice refactoring by extracting repeated logic into a custom hook.

**Description:**

Suppose you have two components, each with their own toggling behavior and local state. Refactor these components to use a shared `useToggle` custom hook, reducing duplication and improving maintainability.

**Instructions:**

1. Start with two components, each managing their own `useState` for toggling visibility of some content.
2. Identify the duplicated logic.
3. Create `useToggle.js` (if not already done).
4. Refactor both components to use `useToggle` instead of `useState`.
5. Ensure both components still function as before.

**Expected Outcome:**

- Both components now use the same hook for toggle logic.
- Code is DRY and more maintainable.

**Hints:**

- Custom hooks can be imported and used in multiple components.

**Sample Solution/Approach:**

*Before:*

```javascript
// ComponentA.js
const [showA, setShowA] = useState(false);

// ComponentB.js
const [showB, setShowB] = useState(false);
```

*After:*

```javascript
// useToggle.js
import { useState } from 'react';

function useToggle(initial = false) {
  const [value, setValue] = useState(initial);
  const toggle = () => setValue(v => !v);
  return [value, toggle];
}

export default useToggle;

// ComponentA.js
import useToggle from './useToggle';
// ...
const [showA, toggleA] = useToggle();

// ComponentB.js
import useToggle from './useToggle';
// ...
const [showB, toggleB] = useToggle();
```

**Real-World Application:**

This is how teams maintain large codebases — by refactoring repeated logic into custom hooks, improving code quality and collaboration.

**Extension Challenge:**  
Modify the `useToggle` hook to accept an optional callback to be called every time the value toggles.

---

## 4. Additional Resources for Further Learning

- [React Official Hooks Documentation](https://react.dev/reference/react)
- [Introducing Hooks – React Blog](https://react.dev/learn/introducing-react-hooks)
- [Custom Hooks – React Docs](https://react.dev/learn/reusing-logic-with-custom-hooks)
- [Kent C. Dodds: Custom React Hooks – Building your own hooks](https://kentcdodds.com/blog/how-to-write-a-custom-react-hook)
- [Egghead.io: Create Custom React Hooks](https://egghead.io/courses/create-custom-react-hooks-8c4d32fc)
- [React Patterns: Custom Hooks](https://reactpatterns.com/#custom-hooks)

---

## 5. Key Takeaways and Summary

- **Custom hooks** are functions that let you reuse stateful logic across multiple components in React.
- They **start with `use`** and can call other hooks inside them.
- Custom hooks improve code **modularity**, **reusability**, and **readability**.
- They do **not** render UI directly, but return data and functions for components to use.
- Use custom hooks to **avoid duplication** and keep your code DRY.
- You can **compose multiple hooks** to build more complex behaviors.
- Custom hooks are essential for building scalable, maintainable React applications.

**In this lesson, you learned:**
- What custom hooks are and why they matter.
- How to create a simple custom hook from scratch.
- How to use your custom hook in a functional component.
- Practical exercises to reinforce your learning.
- Where to find more information and deepen your understanding.

**Next Steps:**  
Continue experimenting with custom hooks and try building more advanced ones as you grow comfortable with React’s hooks system!

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Skill Level:** Beginner

---

### Exercise 2

📝 **Task:** 

---

### Exercise 3

📝 **Task:** `useState`: for adding local state to a component.

---

### Exercise 4

📝 **Task:** `useEffect`: for side effects (data fetching, subscriptions, etc.).

---

### Exercise 5

📝 **Task:** `useContext`, `useReducer`, and others.

---

### 🎯 Exercise 6

<details>
<summary><strong>Click to view exercise details</strong></summary>

Custom hooks do not add new features to React.** Instead, they help you encapsulate logic that uses hooks, so that you can share it across different components, just like you’d do with utility functions.

</details>

---

### Exercise 7

📝 **Task:** **Reuse Code:** Extract component logic into reusable functions.

---

### Exercise 8

📝 **Task:** **Separation of Concerns:** Keep components focused on UI and delegate logic elsewhere.

---

### Exercise 9

📝 **Task:** **Cleaner Code:** Avoid repetition and make your components easier to maintain.

---

### Exercise 10

📝 **Task:** **Encapsulation:** Encapsulate behavior like fetching data, handling forms, or managing timers.

---

### Exercise 11

📝 **Task:** Is a function whose name starts with `use` (by convention and by the React rules of hooks).

---

### Exercise 12

📝 **Task:** Can use other hooks like `useState`, `useEffect`, etc.

---

### Exercise 13

📝 **Task:** Returns whatever data or functions are needed.

---

### Exercise 14

📝 **Task:** Does **not** render any UI components directly.

---

### Exercise 15

📝 **Task:** Example Use Case:**

---

### Exercise 16

📝 **Task:** **Always start the function name with `use`** so React can enforce the rules of hooks.

---

### Exercise 17

📝 **Task:** **Only call hooks at the top level** of your custom hook (do not call hooks inside loops, conditions, or nested functions).

---

### Exercise 18

📝 **Task:** **Only call hooks from React function components or other custom hooks.**

---

### Exercise 19

📝 **Task:** Instead of copying the same logic in multiple places, extract it into a hook.

---

### Exercise 20

📝 **Task:** Components become smaller and easier to understand, as they focus only on rendering.

---

### Exercise 21

📝 **Task:** You can test the logic in isolation.

---

### Exercise 22

📝 **Task:** Combine multiple hooks together to create more complex behaviors.

---

### Exercise 23

📝 **Task:** 

---

### Exercise 24

📝 **Task:** The `useCounter` hook manages the state (`count`) and provides methods to update it.

---

### Exercise 25

📝 **Task:** Any component can use `useCounter` to get this logic without repeating code.

---

### Exercise 26

📝 **Task:** Usage:**

---

### Exercise 27

📝 **Task:** 

---

### Exercise 28

📝 **Task:** 

---

### Exercise 29

📝 **Task:** Difficulty:** Beginner

---

### Exercise 30

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 31

📝 **Task:** Objective:** Learn to create and use a custom hook for toggling boolean state.

---

### Exercise 32

📝 **Task:** Description:**

---

### Exercise 33

📝 **Task:** Instructions:**

---

### Exercise 34

📝 **Task:** Accepts an optional initial value (default is `false`).

---

### Exercise 35

📝 **Task:** Returns the current boolean state and a function to toggle it.

---

### Exercise 36

📝 **Task:** Show a button labeled “Show/Hide Content.”

---

### Exercise 37

📝 **Task:** When clicked, toggles a piece of content (e.g., "Hello World!") on and off.

---

### Exercise 38

📝 **Task:** Expected Outcome:**

---

### Exercise 39

📝 **Task:** When you click the button, the content appears/disappears.

---

### Exercise 40

📝 **Task:** The hook manages the toggle state internally.

---

### Exercise 41

📝 **Task:** Hints:**

---

### Exercise 42

📝 **Task:** Use `useState` inside your custom hook.

---

### Exercise 43

📝 **Task:** The toggle function should flip the current value using `setState(prev => !prev)`.

---

### Exercise 44

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 45

📝 **Task:** Real-World Application:**

---

### Exercise 46

📝 **Task:** Extension Challenge:**

---

### Exercise 47

📝 **Task:** 

---

### Exercise 48

📝 **Task:** Difficulty:** Beginner/Intermediate

---

### Exercise 49

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 50

📝 **Task:** Objective:** Build a custom hook to manage form input state and simplify event handling.

---

### Exercise 51

📝 **Task:** Description:**

---

### Exercise 52

📝 **Task:** Instructions:**

---

### Exercise 53

📝 **Task:** Accepts an initial value.

---

### Exercise 54

📝 **Task:** Returns an object containing:

---

### Exercise 55

📝 **Task:** `value`: The current input value.

---

### Exercise 56

📝 **Task:** `onChange`: A handler to update the value when the input changes.

---

### Exercise 57

📝 **Task:** `reset`: A function to reset the value to the initial value.

---

### Exercise 58

📝 **Task:** Uses `useInput` to manage a text input.

---

### Exercise 59

📝 **Task:** Displays the current value below the input box.

---

### Exercise 60

📝 **Task:** Has a button to reset the input field.

---

### Exercise 61

📝 **Task:** Expected Outcome:**

---

### Exercise 62

📝 **Task:** Typing in the input updates the displayed value.

---

### Exercise 63

📝 **Task:** Clicking reset clears the input.

---

### Exercise 64

📝 **Task:** Hints:**

---

### Exercise 65

📝 **Task:** Your `onChange` handler should use `event.target.value`.

---

### Exercise 66

📝 **Task:** Return an object for ease of destructuring in the component.

---

### Exercise 67

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 68

📝 **Task:** Real-World Application:**

---

### Exercise 69

📝 **Task:** Extension Challenge:**

---

### Exercise 70

📝 **Task:** 

---

### Exercise 71

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 72

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 73

📝 **Task:** Objective:** Use a custom hook to update the browser’s document title from a component.

---

### Exercise 74

📝 **Task:** Description:**

---

### Exercise 75

📝 **Task:** Instructions:**

---

### Exercise 76

📝 **Task:** Accepts a string parameter representing the new title.

---

### Exercise 77

📝 **Task:** Uses `useEffect` to update `document.title` whenever the parameter changes.

---

### Exercise 78

📝 **Task:** Uses `useInput` from the previous exercise to manage a text input.

---

### Exercise 79

📝 **Task:** Calls `useDocumentTitle` with the current input value.

---

### Exercise 80

📝 **Task:** Shows the current input value on the page.

---

### Exercise 81

📝 **Task:** Expected Outcome:**

---

### Exercise 82

📝 **Task:** Typing in the input updates the browser’s tab title in real time.

---

### Exercise 83

📝 **Task:** Hints:**

---

### Exercise 84

📝 **Task:** Remember to include the value in the dependency array of `useEffect`.

---

### Exercise 85

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 86

📝 **Task:** Real-World Application:**

---

### Exercise 87

📝 **Task:** Extension Challenge:**

---

### Exercise 88

📝 **Task:** 

---

### Exercise 89

📝 **Task:** Difficulty:** Challenge

---

### Exercise 90

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 91

📝 **Task:** Objective:** Combine two custom hooks (`useCounter` and `useDocumentTitle`) to build a more powerful, composed behavior.

---

### Exercise 92

📝 **Task:** Description:**

---

### Exercise 93

📝 **Task:** Instructions:**

---

### Exercise 94

📝 **Task:** Expected Outcome:**

---

### Exercise 95

📝 **Task:** The count is displayed in the UI and browser tab updates as the count changes.

---

### Exercise 96

📝 **Task:** Hints:**

---

### Exercise 97

📝 **Task:** Call `useDocumentTitle` after getting the value from `useCounter`.

---

### Exercise 98

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 99

📝 **Task:** Real-World Application:**

---

### Exercise 100

📝 **Task:** Extension Challenge:**

---

### Exercise 101

📝 **Task:** 

---

### Exercise 102

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 103

📝 **Task:** Estimated Time:** 30 minutes

---

### Exercise 104

📝 **Task:** Objective:** Practice refactoring by extracting repeated logic into a custom hook.

---

### Exercise 105

📝 **Task:** Description:**

---

### Exercise 106

📝 **Task:** Instructions:**

---

### Exercise 107

📝 **Task:** Expected Outcome:**

---

### Exercise 108

📝 **Task:** Both components now use the same hook for toggle logic.

---

### Exercise 109

📝 **Task:** Code is DRY and more maintainable.

---

### Exercise 110

📝 **Task:** Hints:**

---

### Exercise 111

📝 **Task:** Custom hooks can be imported and used in multiple components.

---

### Exercise 112

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 113

📝 **Task:** Before:*

---

### Exercise 114

📝 **Task:** After:*

---

### Exercise 115

📝 **Task:** Real-World Application:**

---

### Exercise 116

📝 **Task:** Extension Challenge:**

---

### Exercise 117

📝 **Task:** 

---

### Exercise 118

📝 **Task:** In this lesson, you learned:**

---

### Exercise 119

📝 **Task:** Practical exercises to reinforce your learning.

---

### Exercise 120

📝 **Task:** Where to find more information and deepen your understanding.

---

### Exercise 121

📝 **Task:** Next Steps:**

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Official Hooks Documentation](https://react.dev/reference/react)
- [Introducing Hooks – React Blog](https://react.dev/learn/introducing-react-hooks)
- [Custom Hooks – React Docs](https://react.dev/learn/reusing-logic-with-custom-hooks)
- [Kent C. Dodds: Custom React Hooks – Building your own hooks](https://kentcdodds.com/blog/how-to-write-a-custom-react-hook)
- [Egghead.io: Create Custom React Hooks](https://egghead.io/courses/create-custom-react-hooks-8c4d32fc)
- [React Patterns: Custom Hooks](https://reactpatterns.com/#custom-hooks)
- 
- **Custom hooks** are functions that let you reuse stateful logic across multiple components in React.
- They **start with `use`** and can call other hooks inside them.
- Custom hooks improve code **modularity**, **reusability**, and **readability**.
- They do **not** render UI directly, but return data and functions for components to use.
- Use custom hooks to **avoid duplication** and keep your code DRY.
- You can **compose multiple hooks** to build more complex behaviors.
- Custom hooks are essential for building scalable, maintainable React applications.
- What custom hooks are and why they matter.
- How to create a simple custom hook from scratch.
- How to use your custom hook in a functional component.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
