# Lesson 03: Multiple State Variables and Complex State

**Module:** Mastering useState: State in Functional Components  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Manage multiple pieces of state
- Handle arrays and objects in state

## 📚 Lesson Content

# Module: Mastering useState: State in Functional Components  
## Lesson: Multiple State Variables and Complex State  
**Topic:** React hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

React’s `useState` hook is a fundamental tool for adding state to functional components. State refers to data or values that can change over time in your application—such as user inputs, toggles, or dynamic lists. In this lesson, we’ll explore managing **multiple state variables** and **complex state structures** (arrays and objects) in functional components using `useState`.

### Managing Multiple Pieces of State

In class-based React components, state is always an object, and you typically manage several pieces of state inside a single `this.state` object. In functional components, however, you can call `useState` as many times as you need, each time for a different piece of state. This allows for fine-grained control and keeps related state together.

```jsx
const [count, setCount] = useState(0);
const [name, setName] = useState('');
const [isVisible, setIsVisible] = useState(true);
```

Each call to `useState` returns a pair: the current value of state and a function to update it. You can manage each variable independently, which makes your code easier to read and maintain.

### Handling Arrays and Objects in State

Often, you need to track more complex data, such as lists (arrays) or structured data (objects).

#### Arrays in State

Suppose you have a list of items, such as a to-do list. You can initialize state with an array:

```jsx
const [todos, setTodos] = useState([]);
```

When updating arrays, you **never mutate state directly**. Instead, you create a new array based on the old one:

```jsx
setTodos([...todos, newTodo]);
```

This syntax copies all items in `todos` and adds `newTodo` at the end. Similarly, to remove or update items, use array methods like `filter` or `map` to create a new array.

#### Objects in State

For state that holds multiple related properties, use an object:

```jsx
const [user, setUser] = useState({ name: '', age: 0 });
```

To update a property, use the spread operator to maintain other properties:

```jsx
setUser({ ...user, name: 'Alice' });
```

This copies all properties from the existing `user` object, and then overwrites the `name` property.

### Why It Matters

Managing multiple state variables allows you to keep your components simple by focusing each variable on a single responsibility. Handling complex state with arrays and objects is crucial for real-world applications, where lists and structured data are common. React’s rule that state must be immutable (not directly changed) ensures that components update correctly and efficiently.

### Practical Considerations

- **Independence:** Separate state variables lead to less coupling and easier debugging.
- **Performance:** React optimizes state updates, but always updating the whole object or array can sometimes be inefficient. Think about how you structure state for clarity and performance.
- **Readability:** For small, related data, grouping properties in an object may be best. For independent values, separate state variables are preferable.

---

## 2. Step-by-Step Examples with Code

### Example 1: Multiple State Variables

```jsx
import React, { useState } from 'react';

function Profile() {
  const [name, setName] = useState('');
  const [age, setAge] = useState(18);

  return (
    <div>
      <input
        value={name}
        onChange={e => setName(e.target.value)}
        placeholder="Enter your name"
      />
      <input
        type="number"
        value={age}
        onChange={e => setAge(Number(e.target.value))}
        placeholder="Enter your age"
      />
      <p>
        Hello, {name}! You are {age} years old.
      </p>
    </div>
  );
}
```
**Explanation:**  
Here, `name` and `age` are managed independently; changing one doesn’t affect the other.

---

### Example 2: Array State (To-Do List)

```jsx
import React, { useState } from 'react';

function TodoList() {
  const [todos, setTodos] = useState([]);
  const [input, setInput] = useState('');

  function addTodo() {
    if (input.trim() === '') return;
    setTodos([...todos, input]);
    setInput('');
  }

  return (
    <div>
      <input
        value={input}
        onChange={e => setInput(e.target.value)}
        placeholder="Add a todo"
      />
      <button onClick={addTodo}>Add</button>
      <ul>
        {todos.map((todo, idx) => (
          <li key={idx}>{todo}</li>
        ))}
      </ul>
    </div>
  );
}
```
**Explanation:**  
We use two pieces of state: one for the list (`todos`), one for the current input (`input`). When adding a new todo, we create a new array using the spread operator.

---

### Example 3: Object State (Form Data)

```jsx
import React, { useState } from 'react';

function SignupForm() {
  const [form, setForm] = useState({ email: '', password: '' });

  function handleChange(e) {
    const { name, value } = e.target;
    setForm({ ...form, [name]: value });
  }

  return (
    <form>
      <input
        name="email"
        value={form.email}
        onChange={handleChange}
        placeholder="Email"
      />
      <input
        name="password"
        type="password"
        value={form.password}
        onChange={handleChange}
        placeholder="Password"
      />
      <button type="submit">Sign up</button>
    </form>
  );
}
```
**Explanation:**  
Here, both email and password are stored in a single object. `handleChange` updates only the changed property, leaving the rest intact.

---

## 3. Detailed Exercises Section

---

### Exercise 1: Simple Counter and Name State

**Difficulty:** Beginner  
**Estimated Time:** 10-15 minutes  
**Objective:** Practice managing multiple independent state variables.

**Description:**  
Create a component that displays a greeting with a user’s name and a counter with increment and decrement buttons. This exercise helps you practice using `useState` multiple times in a component and ensures you understand how to update each variable separately.

**Instructions:**
1. Create a functional component called `GreetingCounter`.
2. Add two pieces of state: `name` (string) and `count` (number).
3. Render an input field for the name and display a greeting using the entered value.
4. Render the count and two buttons to increment and decrement it.
5. Ensure the name and count states update independently.

**Expected Outcome:**  
Typing in the input updates the greeting immediately. Clicking the buttons changes the count, and neither affects the other.

**Hints:**
- Use `useState` twice, once for `name` and once for `count`.
- Remember to use the setter functions returned by `useState`.

**Sample Solution/Approach:**
```jsx
import React, { useState } from 'react';

function GreetingCounter() {
  const [name, setName] = useState('');
  const [count, setCount] = useState(0);

  return (
    <div>
      <input
        value={name}
        onChange={e => setName(e.target.value)}
        placeholder="Enter your name"
      />
      <p>Hello, {name || 'Guest'}!</p>
      <p>Count: {count}</p>
      <button onClick={() => setCount(count + 1)}>+</button>
      <button onClick={() => setCount(count - 1)}>-</button>
    </div>
  );
}
```

**Real-World Application:**  
Many apps require users to input their name and interact with counters or scores, such as games or quizzes.

**Extension Challenge:**  
Add a reset button to set the count back to zero.

---

### Exercise 2: Managing a Dynamic List (Shopping List)

**Difficulty:** Beginner/Intermediate  
**Estimated Time:** 15-20 minutes  
**Objective:** Learn to manage an array in state and update it immutably.

**Description:**  
Build a simple shopping list where users can add new items. This reinforces how to use arrays as state, append new items, and render lists dynamically.

**Instructions:**
1. Create a component called `ShoppingList`.
2. Use `useState` to maintain an array called `items`.
3. Add another state variable for the current input (`itemInput`).
4. Render an input and a button to add the input as a new item in the list.
5. Display all items in an unordered list.

**Expected Outcome:**  
Users can type an item and click “Add” to see it appear in the list. The input should clear after adding.

**Hints:**
- Use the spread operator (`...items`) to add new items.
- Remember to reset the input after adding.

**Sample Solution/Approach:**
```jsx
import React, { useState } from 'react';

function ShoppingList() {
  const [items, setItems] = useState([]);
  const [itemInput, setItemInput] = useState('');

  function addItem() {
    if (itemInput.trim() === '') return;
    setItems([...items, itemInput]);
    setItemInput('');
  }

  return (
    <div>
      <input
        value={itemInput}
        onChange={e => setItemInput(e.target.value)}
        placeholder="Add item"
      />
      <button onClick={addItem}>Add</button>
      <ul>
        {items.map((item, idx) => <li key={idx}>{item}</li>)}
      </ul>
    </div>
  );
}
```

**Real-World Application:**  
Shopping lists, to-do apps, and any feature requiring users to add dynamic items to a list.

**Extension Challenge:**  
Add a “Remove” button next to each item to delete it from the list.

---

### Exercise 3: Managing Form State with an Object

**Difficulty:** Intermediate  
**Estimated Time:** 20-25 minutes  
**Objective:** Practice using a single object as state for a form and updating its fields.

**Description:**  
Create a user registration form with fields for username, email, and password. Use an object to store all fields as state, and update each property as the user types. Display the entered values below the form as a summary.

**Instructions:**
1. Create a component called `RegistrationForm`.
2. Use `useState` with an object containing `username`, `email`, and `password`.
3. Render input fields for each property.
4. Write a generic `handleChange` function that updates the corresponding property in state.
5. Display a summary of the entered information below the form.

**Expected Outcome:**  
As the user types, the summary updates immediately to reflect the current form values.

**Hints:**
- Use the spread operator to preserve other fields when updating one.
- Use the input’s `name` attribute to identify which property to update.

**Sample Solution/Approach:**
```jsx
import React, { useState } from 'react';

function RegistrationForm() {
  const [form, setForm] = useState({
    username: '',
    email: '',
    password: ''
  });

  function handleChange(e) {
    const { name, value } = e.target;
    setForm({ ...form, [name]: value });
  }

  return (
    <div>
      <input
        name="username"
        value={form.username}
        onChange={handleChange}
        placeholder="Username"
      />
      <input
        name="email"
        value={form.email}
        onChange={handleChange}
        placeholder="Email"
      />
      <input
        name="password"
        type="password"
        value={form.password}
        onChange={handleChange}
        placeholder="Password"
      />
      <h3>Summary</h3>
      <p>Username: {form.username}</p>
      <p>Email: {form.email}</p>
      <p>Password: {form.password ? '******' : ''}</p>
    </div>
  );
}
```

**Real-World Application:**  
This pattern is common in registration, login, and settings forms on websites.

**Extension Challenge:**  
Add a “Clear” button to reset all fields back to empty strings.

---

### Exercise 4: Updating Complex Array State (To-Do List with Complete Toggle)

**Difficulty:** Challenge  
**Estimated Time:** 25-30 minutes  
**Objective:** Manipulate arrays of objects in state, updating nested fields immutably.

**Description:**  
Enhance a to-do list so each item is an object with `text` and `completed` properties. Allow users to toggle the completion status of each item.

**Instructions:**
1. Create a component called `AdvancedTodoList`.
2. Use `useState` for an array of objects: each with `{ text: string, completed: boolean }`.
3. Render input and button to add new todos (as before, but as objects).
4. Display each todo with a checkbox to toggle its `completed` property.
5. Display completed todos with a line-through style.

**Expected Outcome:**  
Users can add todos, mark them as complete/incomplete, and see their status reflected in the UI.

**Hints:**
- Use `map` to update the correct item in the array.
- Avoid mutating state directly; always return new arrays/objects.

**Sample Solution/Approach:**
```jsx
import React, { useState } from 'react';

function AdvancedTodoList() {
  const [todos, setTodos] = useState([]);
  const [input, setInput] = useState('');

  function addTodo() {
    if (input.trim() === '') return;
    setTodos([...todos, { text: input, completed: false }]);
    setInput('');
  }

  function toggleCompleted(idx) {
    setTodos(
      todos.map((todo, i) =>
        i === idx ? { ...todo, completed: !todo.completed } : todo
      )
    );
  }

  return (
    <div>
      <input
        value={input}
        onChange={e => setInput(e.target.value)}
        placeholder="Add todo"
      />
      <button onClick={addTodo}>Add</button>
      <ul>
        {todos.map((todo, idx) => (
          <li key={idx} style={{ textDecoration: todo.completed ? 'line-through' : 'none' }}>
            <input
              type="checkbox"
              checked={todo.completed}
              onChange={() => toggleCompleted(idx)}
            />
            {todo.text}
          </li>
        ))}
      </ul>
    </div>
  );
}
```

**Real-World Application:**  
Toggling status or properties in lists is common in productivity apps, project management tools, and more.

**Extension Challenge:**  
Add a button to remove completed todos from the list.

---

## 4. Additional Resources for Further Learning

- [React official documentation: Using the State Hook](https://react.dev/reference/react/useState)
- [React Docs: Managing State](https://react.dev/learn/managing-state)
- [React Docs: Lists and Keys](https://react.dev/learn/rendering-lists)
- [Codecademy: React Hooks (free course)](https://www.codecademy.com/learn/react-101/modules/react-hooks)
- [Kent C. Dodds: Blog on useState for objects and arrays](https://kentcdodds.com/blog/how-to-use-react-context-effectively)
- [FreeCodeCamp: How to Manage State in React](https://www.freecodecamp.org/news/how-to-use-react-usestate-hook/)

---

## 5. Key Takeaways and Summary

- **Multiple state variables**: Use `useState` multiple times to manage independent pieces of state in a functional component.
- **Arrays and objects in state**: Store complex data in state using arrays or objects, but remember to **never mutate state directly**. Always create new arrays/objects when updating state.
- **Updating arrays**: Use spread operator, `map`, or `filter` to add, update, or remove items while keeping state immutable.
- **Updating objects**: Use the spread operator to copy existing properties and override only what’s changed.
- **Best practice**: Structure your state for clarity, maintainability, and performance. Use separate state variables for independent data; use objects/arrays for related or structured data.
- **Real-world skills**: These patterns are essential for implementing forms, dynamic lists, toggles, and interactive UIs in React apps.

Mastering these foundational state management techniques will prepare you for more advanced React features—such as reducers, context, and custom hooks—and make your components robust and maintainable.

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Topic:** React hooks

---

### Exercise 2

📝 **Task:** Skill Level:** Beginner

---

### Exercise 3

📝 **Task:** Explanation:**

---

### Exercise 4

📝 **Task:** Explanation:**

---

### Exercise 5

📝 **Task:** Explanation:**

---

### Exercise 6

📝 **Task:** 

---

### Exercise 7

📝 **Task:** Difficulty:** Beginner

---

### Exercise 8

📝 **Task:** Estimated Time:** 10-15 minutes

---

### Exercise 9

📝 **Task:** Objective:** Practice managing multiple independent state variables.

---

### Exercise 10

📝 **Task:** Description:**

---

### Exercise 11

📝 **Task:** Instructions:**

---

### Exercise 12

📝 **Task:** Expected Outcome:**

---

### Exercise 13

📝 **Task:** Hints:**

---

### Exercise 14

📝 **Task:** Use `useState` twice, once for `name` and once for `count`.

---

### Exercise 15

📝 **Task:** Remember to use the setter functions returned by `useState`.

---

### Exercise 16

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 17

📝 **Task:** Real-World Application:**

---

### Exercise 18

📝 **Task:** Extension Challenge:**

---

### Exercise 19

📝 **Task:** 

---

### Exercise 20

📝 **Task:** Difficulty:** Beginner/Intermediate

---

### Exercise 21

📝 **Task:** Estimated Time:** 15-20 minutes

---

### Exercise 22

📝 **Task:** Objective:** Learn to manage an array in state and update it immutably.

---

### Exercise 23

📝 **Task:** Description:**

---

### Exercise 24

📝 **Task:** Instructions:**

---

### Exercise 25

📝 **Task:** Expected Outcome:**

---

### Exercise 26

📝 **Task:** Hints:**

---

### Exercise 27

📝 **Task:** Use the spread operator (`...items`) to add new items.

---

### Exercise 28

📝 **Task:** Remember to reset the input after adding.

---

### Exercise 29

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 30

📝 **Task:** Real-World Application:**

---

### Exercise 31

📝 **Task:** Extension Challenge:**

---

### Exercise 32

📝 **Task:** 

---

### Exercise 33

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 34

📝 **Task:** Estimated Time:** 20-25 minutes

---

### Exercise 35

📝 **Task:** Objective:** Practice using a single object as state for a form and updating its fields.

---

### Exercise 36

📝 **Task:** Description:**

---

### Exercise 37

📝 **Task:** Instructions:**

---

### Exercise 38

📝 **Task:** Expected Outcome:**

---

### Exercise 39

📝 **Task:** Hints:**

---

### Exercise 40

📝 **Task:** Use the spread operator to preserve other fields when updating one.

---

### Exercise 41

📝 **Task:** Use the input’s `name` attribute to identify which property to update.

---

### Exercise 42

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 43

📝 **Task:** Real-World Application:**

---

### Exercise 44

📝 **Task:** Extension Challenge:**

---

### Exercise 45

📝 **Task:** 

---

### Exercise 46

📝 **Task:** Difficulty:** Challenge

---

### Exercise 47

📝 **Task:** Estimated Time:** 25-30 minutes

---

### Exercise 48

📝 **Task:** Objective:** Manipulate arrays of objects in state, updating nested fields immutably.

---

### Exercise 49

📝 **Task:** Description:**

---

### Exercise 50

📝 **Task:** Instructions:**

---

### Exercise 51

📝 **Task:** Expected Outcome:**

---

### Exercise 52

📝 **Task:** Hints:**

---

### Exercise 53

📝 **Task:** Use `map` to update the correct item in the array.

---

### Exercise 54

📝 **Task:** Avoid mutating state directly; always return new arrays/objects.

---

### Exercise 55

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 56

📝 **Task:** Real-World Application:**

---

### Exercise 57

📝 **Task:** Extension Challenge:**

---

### Exercise 58

📝 **Task:** 

---

### Exercise 59

📝 **Task:** **Best practice**: Structure your state for clarity, maintainability, and performance. Use separate state variables for independent data; use objects/arrays for related or structured data.

---

### Exercise 60

📝 **Task:** **Real-world skills**: These patterns are essential for implementing forms, dynamic lists, toggles, and interactive UIs in React apps.

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React official documentation: Using the State Hook](https://react.dev/reference/react/useState)
- [React Docs: Managing State](https://react.dev/learn/managing-state)
- [React Docs: Lists and Keys](https://react.dev/learn/rendering-lists)
- [Codecademy: React Hooks (free course)](https://www.codecademy.com/learn/react-101/modules/react-hooks)
- [Kent C. Dodds: Blog on useState for objects and arrays](https://kentcdodds.com/blog/how-to-use-react-context-effectively)
- [FreeCodeCamp: How to Manage State in React](https://www.freecodecamp.org/news/how-to-use-react-usestate-hook/)
- 
- **Multiple state variables**: Use `useState` multiple times to manage independent pieces of state in a functional component.
- **Arrays and objects in state**: Store complex data in state using arrays or objects, but remember to **never mutate state directly**. Always create new arrays/objects when updating state.
- **Updating arrays**: Use spread operator, `map`, or `filter` to add, update, or remove items while keeping state immutable.
- **Updating objects**: Use the spread operator to copy existing properties and override only what’s changed.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
