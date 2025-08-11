# Lesson 02: Updating State and Reactivity

**Module:** Mastering useState: State in Functional Components  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Update state based on user input or events
- Understand state immutability

## 📚 Lesson Content

---
# Module: Mastering useState – State in Functional Components  
## Lesson: Updating State and Reactivity  
**Topic:** React Hooks  
**Skill Level:** Beginner  
**Language:** English  

---

## 1. Comprehensive Explanation of the Concepts

### What is State in React?

In React, **state** refers to a special kind of data that determines how your component behaves and what it displays. Think of state as the “memory” of a component: it keeps track of what’s currently happening or changing within the component, such as user input, toggled switches, or fetched data.

### Introducing `useState`

With the introduction of React hooks in version 16.8, functional components can now have their own state using the `useState` hook. This brought powerful new capabilities to functional components, which previously could not manage state without converting to class components.

The `useState` hook allows you to “hook into” React’s state management. It returns a pair of values:
- The **current state value**
- A **function to update the state**

**Example:**
```jsx
const [count, setCount] = useState(0);
```
Here, `count` is your state variable (initially 0), and `setCount` is used to update its value.

### Updating State Based on User Input or Events

State is intended to change over time, usually in response to user actions (like clicking a button or typing in a form) or other events. React ensures that whenever state changes, the component re-renders to reflect that change in the UI.

**Example:**  
Suppose you want to keep track of the number of times a button is clicked. You would:
1. Declare a state variable (e.g., `count`).
2. Update that state variable when the button is clicked using the updater function (`setCount`).

```jsx
function Counter() {
  const [count, setCount] = useState(0);

  function handleClick() {
    setCount(count + 1); // Updates the count
  }

  return (
    <div>
      <p>Button clicked {count} times.</p>
      <button onClick={handleClick}>Click me</button>
    </div>
  );
}
```
Every time the button is clicked, `handleClick` runs, updating `count`, and the component re-renders with the new value.

### Understanding State Immutability

A key principle in React is **state immutability**: you should never directly mutate or change the state variable itself. Instead, always use the updater function (e.g., `setCount`) to produce a *new* state value.

For primitive types like numbers or strings, this is straightforward. But for arrays or objects, you should create a new copy with the desired changes rather than modifying the original.

**Why is immutability important?**
- It enables React to efficiently detect when changes happen, which triggers the correct re-renders.
- Direct mutation can cause bugs and unpredictable behavior.

**Example (Incorrect):**
```jsx
// Don't do this!
state.value = 42;
```
**Example (Correct):**
```jsx
setValue(42); // This tells React to update state properly
```

For arrays:
```jsx
// Adding to an array (correct)
setItems([...items, newItem]);

// Updating an object (correct)
setUser({...user, name: 'Alice'});
```

### Reactivity in React

Reactivity means that whenever state changes, React automatically updates the UI. You don’t have to manually refresh or redraw anything—the component re-renders to reflect new state values.

This is powerful because it keeps your UI in sync with your data, making it easier to build interactive, dynamic applications.

---

## 2. Step-by-Step Examples with Code

### Example 1: Simple Counter

```jsx
import React, { useState } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <h2>Counter: {count}</h2>
      <button onClick={() => setCount(count + 1)}>Increase</button>
    </div>
  );
}
```
**How it works:**
- `useState(0)` initializes `count` to 0.
- Clicking the button calls `setCount(count + 1)`, which updates `count` and triggers a re-render.

---

### Example 2: Input Field Updating State

```jsx
import React, { useState } from 'react';

function NameInput() {
  const [name, setName] = useState('');

  function handleChange(event) {
    setName(event.target.value);
  }

  return (
    <div>
      <input type="text" value={name} onChange={handleChange} />
      <p>Hello, {name || 'stranger'}!</p>
    </div>
  );
}
```
**How it works:**
- The input field is controlled by the `name` state.
- Every keystroke triggers `handleChange`, updating the state and re-rendering the greeting.

---

### Example 3: Updating Arrays Immutably

```jsx
import React, { useState } from 'react';

function TodoList() {
  const [todos, setTodos] = useState(['Learn React']);
  const [task, setTask] = useState('');

  function addTodo() {
    if (task.trim() === '') return;
    setTodos([...todos, task]);
    setTask('');
  }

  return (
    <div>
      <input
        type="text"
        value={task}
        onChange={e => setTask(e.target.value)}
        placeholder="New task"
      />
      <button onClick={addTodo}>Add</button>
      <ul>
        {todos.map((t, idx) => (
          <li key={idx}>{t}</li>
        ))}
      </ul>
    </div>
  );
}
```
**How it works:**
- `setTodos([...todos, task])` creates a new array, preserving immutability.
- The list updates every time a new task is added.

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Build a Click Counter

**Difficulty:** Beginner  
**Estimated Time:** 10 minutes  
**Objective:** Update and display state in response to a button click.

**Description:**
You will build a simple click counter component. Each time the user clicks the button, the displayed count should increase by one. This exercise teaches you how to initialize state, update it using the updater function, and display it in the UI.

**Instructions:**
1. Create a new functional component called `ClickCounter`.
2. Use the `useState` hook to declare a state variable called `count`, initialized to 0.
3. Render a button labeled “Click me!” and a paragraph showing the current count.
4. When the button is clicked, increase `count` by 1 using the `setCount` function.

**Expected Outcome:**
Clicking the button should increase the count displayed on the screen.

**Hints:**
- Remember to import `useState` from React.
- Use the current value of `count` to update it.

**Sample Solution/Approach:**
```jsx
import React, { useState } from 'react';

function ClickCounter() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <button onClick={() => setCount(count + 1)}>Click me!</button>
      <p>You have clicked {count} times.</p>
    </div>
  );
}
```

**Real-World Application:**
Click counters are useful for tracking user interactions, such as “likes” or “votes” in social media apps.

**Extension Challenge:**
Add a “Reset” button that sets the count back to 0.

---

### Exercise 2: Controlled Input Field

**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Update state based on user input and render it dynamically.

**Description:**
You will create a text input field that updates a greeting message as the user types. This exercise reinforces the concept of controlled components and real-time state updates.

**Instructions:**
1. Create a functional component called `GreetingInput`.
2. Use `useState` to manage a `name` variable (initially an empty string).
3. Render an input field with its `value` set to `name`.
4. On every keystroke, update `name` using `setName`.
5. Display a message: “Hello, [name]!” below the input. If the input is empty, show “Hello, stranger!”

**Expected Outcome:**
Typing in the input updates the greeting in real time.

**Hints:**
- Use the `onChange` event on the input.
- Access the new value via `event.target.value`.

**Sample Solution/Approach:**
```jsx
import React, { useState } from 'react';

function GreetingInput() {
  const [name, setName] = useState('');

  function handleChange(event) {
    setName(event.target.value);
  }

  return (
    <div>
      <input
        type="text"
        value={name}
        onChange={handleChange}
        placeholder="Enter your name"
      />
      <p>Hello, {name || 'stranger'}!</p>
    </div>
  );
}
```

**Real-World Application:**
Most forms and search bars use controlled inputs to keep UI and state in sync.

**Extension Challenge:**
Automatically focus the input field when the component mounts (tip: use the `useRef` and `useEffect` hooks).

---

### Exercise 3: Add Tasks to a List (Immutable Updates)

**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Update an array state immutably and render list items.

**Description:**
Create a simple task list where users can add new tasks. This exercise reinforces updating array state immutably and rendering lists from state.

**Instructions:**
1. Set up a functional component called `TaskList`.
2. Use `useState` to manage an array `tasks` (start with an empty array) and a string `newTask` for the input.
3. Render an input field bound to `newTask` and an “Add Task” button.
4. When the button is clicked, add the new task to the `tasks` array immutably (do not modify the original array).
5. Render the `tasks` array as a list of `<li>` items.
6. Clear the input field after adding a task.

**Expected Outcome:**
Users can add tasks, which appear in a growing list below the input.

**Hints:**
- Use the spread operator (`...`) to create a new array when updating state.
- Reset `newTask` to an empty string after adding a task.

**Sample Solution/Approach:**
```jsx
import React, { useState } from 'react';

function TaskList() {
  const [tasks, setTasks] = useState([]);
  const [newTask, setNewTask] = useState('');

  function handleAddTask() {
    if (newTask.trim() === '') return;
    setTasks([...tasks, newTask]);
    setNewTask('');
  }

  return (
    <div>
      <input
        type="text"
        value={newTask}
        onChange={e => setNewTask(e.target.value)}
        placeholder="Add a task"
      />
      <button onClick={handleAddTask}>Add Task</button>
      <ul>
        {tasks.map((task, idx) => (
          <li key={idx}>{task}</li>
        ))}
      </ul>
    </div>
  );
}
```

**Real-World Application:**
Task lists, shopping carts, and dynamic forms all rely on updating array state immutably.

**Extension Challenge:**
Add a “Remove” button next to each task to delete it from the list.

---

### Exercise 4: Toggle Visibility

**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Practice toggling boolean state and conditional rendering.

**Description:**
Build a component where clicking a button shows or hides a message. This teaches you how to manage boolean state and conditionally render elements.

**Instructions:**
1. Create a component called `ToggleMessage`.
2. Use `useState` to manage a boolean `isVisible` (default to `false`).
3. Render a button labeled “Show Message” or “Hide Message” depending on `isVisible`.
4. When the button is clicked, toggle the value of `isVisible`.
5. Conditionally render a message, e.g., “Now you see me!”, only when `isVisible` is true.

**Expected Outcome:**
Clicking the button toggles the message’s visibility.

**Hints:**
- Use the `!` (not) operator to toggle boolean state.
- Use a ternary operator to change button text.

**Sample Solution/Approach:**
```jsx
import React, { useState } from 'react';

function ToggleMessage() {
  const [isVisible, setIsVisible] = useState(false);

  function handleToggle() {
    setIsVisible(!isVisible);
  }

  return (
    <div>
      <button onClick={handleToggle}>
        {isVisible ? 'Hide Message' : 'Show Message'}
      </button>
      {isVisible && <p>Now you see me!</p>}
    </div>
  );
}
```

**Real-World Application:**
Toggling modals, dropdowns, or detailed views in user interfaces.

**Extension Challenge:**
Animate the appearance/disappearance of the message using CSS transitions.

---

### Exercise 5: Increment and Decrement Counter (Challenge)

**Difficulty:** Challenge  
**Estimated Time:** 20 minutes  
**Objective:** Manage multiple event-driven state updates and prevent invalid state.

**Description:**
Create a counter component that allows users to both increment and decrement a value. Prevent the counter from going below zero. This combines event handling, conditional logic, and state updates.

**Instructions:**
1. Create a functional component called `AdvancedCounter`.
2. Use `useState` to manage a `count` variable, initialized to 0.
3. Render two buttons: “+” (increment) and “–” (decrement).
4. Clicking “+” should increase `count` by 1. Clicking “–” should decrease it by 1, but not below zero.
5. Display the current count.

**Expected Outcome:**
Counter increases or decreases in response to button clicks, but never goes below zero.

**Hints:**
- Use a conditional inside your decrement function to prevent negative values.

**Sample Solution/Approach:**
```jsx
import React, { useState } from 'react';

function AdvancedCounter() {
  const [count, setCount] = useState(0);

  function increment() {
    setCount(count + 1);
  }

  function decrement() {
    setCount(prevCount => (prevCount > 0 ? prevCount - 1 : 0));
  }

  return (
    <div>
      <button onClick={decrement}>–</button>
      <span style={{ margin: '0 1em' }}>{count}</span>
      <button onClick={increment}>+</button>
    </div>
  );
}
```

**Real-World Application:**
Similar logic is used for quantity selectors in ecommerce sites or voting mechanisms.

**Extension Challenge:**
Disable the decrement button when the count is zero.

---

## 4. Additional Resources for Further Learning

- [React Official Documentation – State: A Component’s Memory](https://react.dev/learn/state-a-components-memory)
- [React Official Documentation – useState Hook](https://react.dev/reference/react/useState)
- [MDN Web Docs – Immutability](https://developer.mozilla.org/en-US/docs/Glossary/Immutable)
- [FreeCodeCamp: React useState Hook – Beginner's Guide](https://www.freecodecamp.org/news/react-usestate-hook-examples/)
- [Codecademy: React State Management](https://www.codecademy.com/learn/react-101/modules/react-102-state)

---

## 5. Key Takeaways and Summary

- **useState** is a React hook that allows functional components to have and manage state.
- State should **never be mutated directly**; always use the updater function (e.g., `setCount`) to update state immutably.
- When state changes, React automatically re-renders your component to reflect the new values (**reactivity**).
- Updating state based on user input or events is fundamental to building interactive applications.
- Immutability is crucial for reliable state updates, especially when working with arrays or objects.
- Practicing these concepts helps you build real-world features like counters, forms, dynamic lists, and more.

---

By mastering `useState`, state immutability, and event-driven updates, you lay the foundation for building robust, interactive React applications. Keep experimenting with the exercises and explore the additional resources for deeper understanding!

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### 🎯 Exercise 1

<details>
<summary><strong>Click to view exercise details</strong></summary>

Exercise 1: Building a Click Counter

**Skill/Concept:**  
Using useState to update state in response to user events.

**Instructions:**

1. Create a new functional component called `ClickCounter`.
2. Inside the component, use the `useState` hook to create a state variable called `count` initialized to 0.
3. Render a `<button>` that displays the current count (e.g., “Clicked 0 times”).
4. Add an `onClick` handler to the button that increases `count` by 1 each time it’s clicked.
5. Test the component in your React app by clicking the button multiple times.
6. Observe how the displayed count updates immediately with each click.
7. Try resetting the counter to zero by adding a "Reset" button.

**What You Should Observe/Produce:**
- The button should display the current count and update instantly on clicks.
- State persists and changes re-render the component.

**Common Pitfalls:**
- Modifying state directly (e.g., `count++` instead of using the setter function).
- Forgetting to use the setter returned by `useState`.

**Real-World Application:**
- Click counters form the basis for features like upvotes, likes, or tracking user interactions dynamically.

**Solution with Explanation:**
```jsx
import React, { useState } from 'react';

function ClickCounter() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <button onClick={() => setCount(count + 1)}>
        Clicked {count} times
      </button>
      <button onClick={() => setCount(0)} style={{ marginLeft: '10px' }}>
        Reset
      </button>
    </div>
  );
}
```
*Explanation:*  
We use `useState(0)` to initialize the `count`. On button click, `setCount(count + 1)` updates the state. The Reset button demonstrates resetting state.

---

</details>

---

### 🎯 Exercise 2

<details>
<summary><strong>Click to view exercise details</strong></summary>

Exercise 2: Handling User Input with State

**Skill/Concept:**  
Updating state based on user input and understanding controlled components.

**Instructions:**

1. Create a new functional component named `NameForm`.
2. Use `useState` to keep track of a `name` string, initially empty.
3. Render an `<input>` field whose value is bound to the `name` state.
4. Add an `onChange` handler to update `name` whenever the user types.
5. Display a live greeting (e.g., “Hello, [Name]!”) below the input.
6. Ensure the greeting updates immediately as you type.
7. Add a “Clear” button to reset the input field.

**What You Should Observe/Produce:**
- The input field should reflect the state at all times.
- The live greeting updates as you type.
- Clearing resets both the input and greeting.

**Common Pitfalls:**
- Not setting the input’s `value` to state, causing uncontrolled input.
- Forgetting to update state on every change.

**Real-World Application:**
- This pattern is essential for forms, search bars, or any real-time user input handling in React.

**Solution with Explanation:**
```jsx
import React, { useState } from 'react';

function NameForm() {
  const [name, setName] = useState('');

  return (
    <div>
      <input
        value={name}
        onChange={e => setName(e.target.value)}
        placeholder="Enter your name"
      />
      <button onClick={() => setName('')} style={{ marginLeft: '10px' }}>
        Clear
      </button>
      <p>Hello, {name || 'stranger'}!</p>
    </div>
  );
}
```
*Explanation:*  
The input’s value is always synced with the `name` state, making it a controlled component. The greeting updates as state changes.

---

</details>

---

### 🎯 Exercise 3

<details>
<summary><strong>Click to view exercise details</strong></summary>

Exercise 3: State Immutability – Managing an Array of Items

**Skill/Concept:**  
Updating state immutably, particularly with complex data like arrays.

**Instructions:**

1. Create a functional component called `TodoList`.
2. Use `useState` to track an array of todo items, starting with `['Learn React', 'Build a project']`.
3. Render the list of items using `.map()`.
4. Add an input and a button to add new todo items.
5. When the button is clicked, append the new item to the array **without mutating** the original state.
6. Add a button beside each todo item to remove it from the list, again updating state immutably.
7. Test adding and removing items to ensure the list updates correctly.

**What You Should Observe/Produce:**
- The list displays all items.
- Adding/removing items updates the list without issues.
- No direct mutation (e.g., avoid `.push()`).

**Common Pitfalls:**
- Mutating state directly (e.g., using `.push()` or `.splice()`).
- Forgetting to use the spread operator or array methods that return a new array.

**Real-World Application:**
- Managing lists (tasks, messages, shopping carts) is a core React skill. Immutability prevents rendering bugs and unpredictable state.

**Solution with Explanation:**
```jsx
import React, { useState } from 'react';

function TodoList() {
  const [todos, setTodos] = useState(['Learn React', 'Build a project']);
  const [input, setInput] = useState('');

  const addTodo = () => {
    if (input.trim()) {
      setTodos([...todos, input]);
      setInput('');
    }
  };

  const removeTodo = index => {
    setTodos(todos.filter((_, i) => i !== index));
  };

  return (
    <div>
      <ul>
        {todos.map((todo, idx) => (
          <li key={idx}>
            {todo}
            <button onClick={() => removeTodo(idx)} style={{ marginLeft: '10px' }}>
              Remove
            </button>
          </li>
        ))}
      </ul>
      <input
        value={input}
        onChange={e => setInput(e.target.value)}
        placeholder="New todo"
      />
      <button onClick={addTodo}>Add</button>
    </div>
  );
}
```
*Explanation:*  
We use `[...todos, input]` to add items immutably, and `.filter()` to remove items by index, always returning new arrays.

---

</details>

---

### 🎯 Exercise 4

<details>
<summary><strong>Click to view exercise details</strong></summary>

Exercise 4: Reactivity in Derived State – Calculating Totals

**Skill/Concept:**  
Reactively updating derived values based on state changes.

**Instructions:**

1. Create a component named `ShoppingCart`.
2. Initialize state with an array of products, each an object with `name` and `price`.
3. Render each product with a quantity input (default 1, min 1).
4. Use useState to track quantities as an array or object.
5. Display the total cost, which updates **reactively** as quantities change.
6. Allow users to change quantities and watch the total update immediately.
7. Add a button to reset all quantities to 1.

**What You Should Observe/Produce:**
- Changing any quantity instantly updates the total.
- Resetting restores all quantities to 1.

**Common Pitfalls:**
- Calculating totals outside of render (won’t update).
- Not keeping quantity state in sync with products.
- Mutating quantities directly.

**Real-World Application:**
- This is foundational for e-commerce carts, budgeting, and any scenario where totals depend on user-adjustable values.

**Partial Solution with Explanation:**
```jsx
import React, { useState } from 'react';

function ShoppingCart() {
  const products = [
    { name: 'Apple', price: 2 },
    { name: 'Banana', price: 1.5 },
    { name: 'Orange', price: 2.5 }
  ];

  const [quantities, setQuantities] = useState(products.map(() => 1));

  const handleQuantityChange = (index, value) => {
    const newQuantities = quantities.map((q, i) =>
      i === index ? Math.max(1, Number(value)) : q
    );
    setQuantities(newQuantities);
  };

  const total = products.reduce(
    (sum, product, idx) => sum + product.price * quantities[idx],
    0
  );

  const resetQuantities = () => setQuantities(products.map(() => 1));

  return (
    <div>
      <ul>
        {products.map((product, idx) => (
          <li key={product.name}>
            {product.name} - ${product.price} x
            <input
              type="number"
              min="1"
              value={quantities[idx]}
              onChange={e => handleQuantityChange(idx, e.target.value)}
              style={{ width: 40, marginLeft: 5 }}
            />
          </li>
        ))}
      </ul>
      <p><strong>Total:</strong> ${total.toFixed(2)}</p>
      <button onClick={resetQuantities}>Reset Quantities</button>
    </div>
  );
}
```
*Explanation:*  
Quantities are stored in state and mapped to inputs. The total is recalculated on every render, keeping the UI reactive and consistent.

---

These exercises guide learners from basic state updates to complex, real-world scenarios involving immutability and reactivity, reinforcing core React hooks concepts at each step.

</details>

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Official Documentation – State: A Component’s Memory](https://react.dev/learn/state-a-components-memory)
- [React Official Documentation – useState Hook](https://react.dev/reference/react/useState)
- [MDN Web Docs – Immutability](https://developer.mozilla.org/en-US/docs/Glossary/Immutable)
- [FreeCodeCamp: React useState Hook – Beginner's Guide](https://www.freecodecamp.org/news/react-usestate-hook-examples/)
- [Codecademy: React State Management](https://www.codecademy.com/learn/react-101/modules/react-102-state)
- 
- **useState** is a React hook that allows functional components to have and manage state.
- State should **never be mutated directly**; always use the updater function (e.g., `setCount`) to update state immutably.
- When state changes, React automatically re-renders your component to reflect the new values (**reactivity**).
- Updating state based on user input or events is fundamental to building interactive applications.
- Immutability is crucial for reliable state updates, especially when working with arrays or objects.
- Practicing these concepts helps you build real-world features like counters, forms, dynamic lists, and more.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
