# Lesson 03: Event Handling and State Updates

**Module:** Module 2: Using useState for Local State Management  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Respond to user input events
- Update state based on events

## 📚 Lesson Content

---
## Module 2: Using useState for Local State Management  
### Lesson: Event Handling and State Updates  
#### Topic: React hooks  
**Skill Level:** Beginner

---

### 1. Comprehensive Explanation of Concepts

#### Introduction

React is a powerful JavaScript library for building dynamic user interfaces. One of its most important features is the ability to manage state—the data that determines how your app behaves and what it displays. In modern React, state is often managed using hooks, with `useState` being the most fundamental for handling local component state.

**Event handling** is another core aspect of React. Events (such as clicks, form changes, and key presses) are how users interact with your application. To create interactive and responsive apps, you’ll need to understand how to capture these events and update your component’s state accordingly.

In this lesson, we’ll explore how to use `useState` in combination with event handling to build interactive components that respond to user actions.

---

#### What Is `useState`?

`useState` is a React Hook that lets you add state to functional components. Before hooks, only class components could have state, but now any function component can, thanks to hooks.

Here’s a basic example:

```jsx
import React, { useState } from 'react';

function Counter() {
  const [count, setCount] = useState(0); // 0 is the initial state

  return <div>Count: {count}</div>;
}
```

- `count` is the current state value.
- `setCount` is a function to update that value.
- `useState(0)` initializes state with a value of 0.

---

#### What Is Event Handling in React?

**Event handling** in React refers to the process of listening for and responding to user actions, such as clicking a button or typing in a form. In React, you add event listeners directly to your JSX elements using camelCase props like `onClick`, `onChange`, `onSubmit`, etc.

Example:

```jsx
<button onClick={handleClick}>Click me</button>
```

Here, `handleClick` is a function that will be called when the button is clicked.

---

#### Updating State in Response to Events

Combining `useState` and event handling unlocks the power of interactive UIs. When an event occurs, you call the state updater function (like `setCount`) with the new value, which causes React to re-render the component with updated data.

**React’s state updates are asynchronous**—meaning they don’t happen immediately, but are scheduled by React. This helps React optimize rendering and performance.

---

#### Example: A Simple Click Counter

Let’s put it all together:

```jsx
import React, { useState } from 'react';

function ClickCounter() {
  const [count, setCount] = useState(0);

  function handleClick() {
    setCount(count + 1);
  }

  return (
    <div>
      <p>Button clicked {count} times.</p>
      <button onClick={handleClick}>Click Me!</button>
    </div>
  );
}
```

**How it works:**
- The initial state is 0.
- When the button is clicked, `handleClick` runs.
- `setCount(count + 1)` updates the state.
- The component re-renders, displaying the new count.

---

#### Best Practices

- Use the updater function form (`setCount(prev => prev + 1)`) if your new state depends on the previous state, to avoid potential bugs with asynchronous updates.
- Keep event handler functions clearly named and concise.
- Remember to pass the event handler as a reference (`onClick={handleClick}`), not as a function call (`onClick={handleClick()}`).

---

### 2. Step-by-Step Examples

#### Example 1: Text Input State

Let’s build a simple input box that updates and displays the user’s input in real time.

```jsx
import React, { useState } from 'react';

function NameInput() {
  const [name, setName] = useState('');

  function handleChange(event) {
    setName(event.target.value);
  }

  return (
    <div>
      <input type="text" value={name} onChange={handleChange} placeholder="Type your name" />
      <p>Your name is: {name}</p>
    </div>
  );
}
```

**Step-by-step:**
1. Initialize `name` state as an empty string.
2. Set up an `<input>` field whose value is controlled by `name`.
3. On every change (`onChange`), update `name` to the input’s current value.
4. Display the current value below the input.

---

#### Example 2: Toggling State

Let’s create a button that toggles between "ON" and "OFF".

```jsx
import React, { useState } from 'react';

function ToggleButton() {
  const [isOn, setIsOn] = useState(false);

  function handleToggle() {
    setIsOn(prevState => !prevState);
  }

  return (
    <button onClick={handleToggle}>
      {isOn ? 'ON' : 'OFF'}
    </button>
  );
}
```

**Key points:**
- Use the updater function form (`setIsOn(prevState => !prevState)`) for reliability.
- Clicking the button flips the state and updates the button label.

---

#### Example 3: Counting Multiple Events

Suppose you want to track two different events: number of clicks and number of double clicks.

```jsx
import React, { useState } from 'react';

function ClickTracker() {
  const [singleClicks, setSingleClicks] = useState(0);
  const [doubleClicks, setDoubleClicks] = useState(0);

  return (
    <div>
      <button 
        onClick={() => setSingleClicks(count => count + 1)}
        onDoubleClick={() => setDoubleClicks(count => count + 1)}
      >
        Click or Double Click Me!
      </button>
      <p>Single Clicks: {singleClicks}</p>
      <p>Double Clicks: {doubleClicks}</p>
    </div>
  );
}
```

---

### 3. Hands-on Exercises

**Exercise 1: Basic Click Counter**  
_Create a button that displays a number. Each time the button is clicked, increase the number by 1._

**Exercise 2: Controlled Input Field**  
_Build an input field that displays the current value below it as you type. Add a "Clear" button to reset the input._

**Exercise 3: Toggle Visibility (Intermediate)**  
_Create a button labeled "Show/Hide". When clicked, it toggles the visibility of a message below it._

**Exercise 4: Multiple State Updates (Challenging)**  
_Make a form with two input fields: one for "First Name" and one for "Last Name". Show a greeting below that updates as the user types in either field (e.g., “Hello, John Doe!”)._

**Exercise 5: Disable Button After Click (Challenging)**  
_Create a button labeled "Submit". When the button is clicked, disable it and change its label to "Submitted!"._

---

### 4. Additional Resources for Further Learning

- [React Official Docs: Using the State Hook](https://react.dev/reference/react/useState)
- [React Official Docs: Handling Events](https://react.dev/learn/responding-to-events)
- [MDN: Introduction to events](https://developer.mozilla.org/en-US/docs/Learn/JavaScript/Building_blocks/Events)
- [React Tutorial for Beginners](https://react.dev/learn/tutorial-tic-tac-toe)
- [FreeCodeCamp React Hooks Guide](https://www.freecodecamp.org/news/an-intro-to-react-hooks/)

---

### 5. Key Takeaways and Summary

- **`useState`** allows you to add and manage local state within function components.
- **Event handling** in React is done using props like `onClick`, `onChange`, etc.
- **State updates** can be triggered in response to user actions by calling the updater function (like `setCount`).
- Use the **updater function form** if the new state depends on the previous state value.
- React will **re-render** your component whenever you update its state, so your UI always reflects the latest data.
- Combining event handling and state management is foundational to building interactive React applications.

---

**Congratulations!**  
You’ve now learned how to handle events and manage local state in React using `useState`. Practice these skills by completing the exercises, and explore the resources to deepen your understanding.

---

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Skill Level:** Beginner

### Exercise 2

Event handling** is another core aspect of React. Events (such as clicks, form changes, and key presses) are how users interact with your application. To create interactive and responsive apps, you’ll need to understand how to capture these events and update your component’s state accordingly.

### Exercise 3

Event handling** in React refers to the process of listening for and responding to user actions, such as clicking a button or typing in a form. In React, you add event listeners directly to your JSX elements using camelCase props like `onClick`, `onChange`, `onSubmit`, etc.

### Exercise 4

React’s state updates are asynchronous**—meaning they don’t happen immediately, but are scheduled by React. This helps React optimize rendering and performance.

### Exercise 5

How it works:**

### Exercise 6

Use the updater function form (`setCount(prev => prev + 1)`) if your new state depends on the previous state, to avoid potential bugs with asynchronous updates.

### Exercise 7

Keep event handler functions clearly named and concise.

### Exercise 8

Step-by-step:**

### Exercise 9

Key points:**

### Exercise 10

Exercise 1: Basic Click Counter**

### Exercise 11

Exercise 2: Controlled Input Field**

### Exercise 12

Exercise 3: Toggle Visibility (Intermediate)**

### Exercise 13

Exercise 4: Multiple State Updates (Challenging)**

### Exercise 14

Exercise 5: Disable Button After Click (Challenging)**

### Exercise 15



### Exercise 16

Congratulations!**

### Exercise 17



## 📖 Additional Resources

Explore these resources for deeper understanding:

- Remember to pass the event handler as a reference (`onClick={handleClick}`), not as a function call (`onClick={handleClick()}`).
- 
- 
- Use the updater function form (`setIsOn(prevState => !prevState)`) for reliability.
- Clicking the button flips the state and updates the button label.
- 
- 
- [React Official Docs: Using the State Hook](https://react.dev/reference/react/useState)
- [React Official Docs: Handling Events](https://react.dev/learn/responding-to-events)
- [MDN: Introduction to events](https://developer.mozilla.org/en-US/docs/Learn/JavaScript/Building_blocks/Events)
- [React Tutorial for Beginners](https://react.dev/learn/tutorial-tic-tac-toe)
- [FreeCodeCamp React Hooks Guide](https://www.freecodecamp.org/news/an-intro-to-react-hooks/)
- 
- **`useState`** allows you to add and manage local state within function components.
- **Event handling** in React is done using props like `onClick`, `onChange`, etc.
- **State updates** can be triggered in response to user actions by calling the updater function (like `setCount`).
- Use the **updater function form** if the new state depends on the previous state value.
- React will **re-render** your component whenever you update its state, so your UI always reflects the latest data.
- Combining event handling and state management is foundational to building interactive React applications.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
