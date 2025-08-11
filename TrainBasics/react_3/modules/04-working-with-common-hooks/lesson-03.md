# Lesson 03: Advanced State Management with useReducer

**Module:** Working with Common Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Understand when to use useReducer
- Implement a reducer for complex state logic

## 📚 Lesson Content

# Module: Working with Common Hooks  
## Lesson: Advanced State Management with useReducer  
**Topic:** React hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What is `useReducer`?

React provides several hooks for managing state in functional components. The most commonly used is `useState`, which is excellent for simple, independent pieces of state. However, as your state logic grows in complexity—such as when you have multiple related values, or when state updates depend on previous state or on complex actions—`useReducer` becomes a powerful alternative.

`useReducer` is a hook that lets you manage state using the reducer pattern, similar to how Redux works. It provides a way to centralize and organize state transitions, making your state logic more predictable and easier to maintain, especially in more complex components.

### When to Use `useReducer`

- **Complex State Logic:** When state updates depend on previous state or involve multiple sub-values (e.g., handling forms with multiple fields, toggling UI elements, or managing counters that depend on each other).
- **Multiple State Transitions:** When you have various actions that can change the state in different ways.
- **Readability and Maintenance:** When you want to keep state logic together and separate it from the component’s rendering logic.

For simple cases, such as toggling a boolean or updating a single value, `useState` is perfect. But as the logic grows, `useReducer` brings structure and clarity.

### How `useReducer` Works

The `useReducer` hook accepts two main arguments:
1. **reducer function:** A function that receives the current state and an action object, and returns the new state.
2. **initial state:** The starting value of your state.

It returns two elements:
- **state:** The current state value.
- **dispatch:** A function to send actions to the reducer.

**Reducer Function Structure:**
```js
function reducer(state, action) {
  switch (action.type) {
    case 'ACTION_TYPE':
      return {
        ...state,
        // updated values
      };
    default:
      return state;
  }
}
```

**Hook Usage:**
```js
const [state, dispatch] = useReducer(reducer, initialState);
```

You update state by calling `dispatch({ type: 'ACTION_TYPE', payload: ... })`.

### Example Use Cases

- **Form Handling:** Managing multiple form fields where validation and dependencies exist between fields.
- **Toggling UI Components:** e.g., opening/closing modals, menus, or tabs.
- **Counters with Dependencies:** When several counters affect each other or have complex increment/decrement logic.

### Benefits of `useReducer`

- **Predictability:** All state transitions are handled in one place.
- **Testability:** Reducers are pure functions, making them easy to test.
- **Scalability:** As your state logic grows, it stays organized and manageable.

### Comparison with useState

| useState                    | useReducer                       |
|-----------------------------|----------------------------------|
| Perfect for simple state    | Best for complex state logic     |
| Multiple `useState` calls   | Single reducer handles all logic |
| Directly sets new value     | Uses actions to update state     |

---

## 2. Step-by-Step Examples with Code

Let’s build a simple counter with `useReducer`, then extend it for more complexity.

### Simple Counter Example

**Step 1: Setup**

```jsx
import React, { useReducer } from 'react';

function reducer(state, action) {
  switch (action.type) {
    case 'increment':
      return { count: state.count + 1 };
    case 'decrement':
      return { count: state.count - 1 };
    default:
      return state;
  }
}

function Counter() {
  const [state, dispatch] = useReducer(reducer, { count: 0 });

  return (
    <div>
      <p>Count: {state.count}</p>
      <button onClick={() => dispatch({ type: 'decrement' })}>-</button>
      <button onClick={() => dispatch({ type: 'increment' })}>+</button>
    </div>
  );
}
```

**How it works:**
- Initial state: `{ count: 0 }`
- Reducer handles `'increment'` and `'decrement'` actions
- `dispatch` sends actions to the reducer

### More Complex State: Form Management Example

Suppose you have a form with two fields: name and email.

```jsx
function formReducer(state, action) {
  switch (action.type) {
    case 'SET_FIELD':
      return {
        ...state,
        [action.field]: action.value
      };
    case 'RESET':
      return { name: '', email: '' };
    default:
      return state;
  }
}

function UserForm() {
  const [state, dispatch] = useReducer(formReducer, { name: '', email: '' });

  const handleChange = (e) => {
    dispatch({
      type: 'SET_FIELD',
      field: e.target.name,
      value: e.target.value
    });
  };

  return (
    <form>
      <input
        name="name"
        value={state.name}
        onChange={handleChange}
        placeholder="Name"
      />
      <input
        name="email"
        value={state.email}
        onChange={handleChange}
        placeholder="Email"
      />
      <button type="button" onClick={() => dispatch({ type: 'RESET' })}>
        Reset
      </button>
      <pre>{JSON.stringify(state, null, 2)}</pre>
    </form>
  );
}
```

**Key points:**
- State is managed as an object with multiple fields
- One handler updates any field
- The reducer centralizes all state logic, making it easier to expand

---

## 3. Detailed Exercises Section

---

### Exercise 1: Basic Counter with useReducer  
**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Implement a simple counter using `useReducer` to practice the basic hook structure and action dispatching.

**Description:**  
You’ll build a counter component that can increment and decrement a number. This will help you understand the structure of a reducer, dispatching actions, and updating state based on those actions.

**Instructions:**
1. Create a new functional component named `SimpleCounter`.
2. Set up an initial state object `{ count: 0 }`.
3. Write a reducer function that handles `'increment'` and `'decrement'` actions.
4. Use the `useReducer` hook to connect your reducer and initial state.
5. Render the current count and two buttons: one for increment and one for decrement.
6. Ensure clicking each button updates the count as expected.

**Expected Outcome:**  
A component that displays the current count and provides two buttons. Clicking “+” increases the count, and “-” decreases it.

**Hints:**  
- Each action object should have a `type` property.
- Use `dispatch({ type: 'increment' })` to increase the count.

**Sample Solution/Approach:**
```jsx
import React, { useReducer } from 'react';

function reducer(state, action) {
  switch (action.type) {
    case 'increment':
      return { count: state.count + 1 };
    case 'decrement':
      return { count: state.count - 1 };
    default:
      return state;
  }
}

function SimpleCounter() {
  const [state, dispatch] = useReducer(reducer, { count: 0 });

  return (
    <div>
      <p>Count: {state.count}</p>
      <button onClick={() => dispatch({ type: 'decrement' })}>-</button>
      <button onClick={() => dispatch({ type: 'increment' })}>+</button>
    </div>
  );
}
```

**Real-World Application:**  
This pattern is common in voting systems, product quantity selectors in shopping carts, and anywhere a simple numeric state needs to be controlled.

**Extension Challenge:**  
Add a “Reset” button that sets the count back to zero.

---

### Exercise 2: Managing Multiple Related States (Form Handling)  
**Difficulty:** Intermediate  
**Estimated Time:** 20-25 minutes  
**Objective:** Use `useReducer` to manage a form with multiple fields and a reset action, practicing more complex state management.

**Description:**  
You’ll build a login form with two fields, username and password. You’ll use a reducer to manage the state of both fields, as well as an action to reset the form. This exercise will help you handle state objects with multiple properties and understand how to generalize state updates.

**Instructions:**
1. Create a functional component named `LoginForm`.
2. The initial state should be `{ username: '', password: '' }`.
3. Write a reducer that:
    - Updates a single field when the action type is `'SET_FIELD'`.
    - Resets both fields when the action type is `'RESET'`.
4. Implement input fields for username and password, each updating the correct field in state.
5. Add a “Reset” button to clear the form.
6. Display the current state as JSON below the form (for debugging).

**Expected Outcome:**  
A form that lets you enter and update both fields, and reset them to blank.

**Hints:**  
- The `'SET_FIELD'` action should include the field name and value.
- Use `[action.field]` to dynamically update the field.

**Sample Solution/Approach:**
```jsx
function reducer(state, action) {
  switch (action.type) {
    case 'SET_FIELD':
      return {
        ...state,
        [action.field]: action.value
      };
    case 'RESET':
      return { username: '', password: '' };
    default:
      return state;
  }
}

function LoginForm() {
  const [state, dispatch] = useReducer(reducer, { username: '', password: '' });

  const handleChange = (e) => {
    dispatch({
      type: 'SET_FIELD',
      field: e.target.name,
      value: e.target.value
    });
  };

  return (
    <form>
      <input
        name="username"
        value={state.username}
        onChange={handleChange}
        placeholder="Username"
      />
      <input
        name="password"
        value={state.password}
        onChange={handleChange}
        placeholder="Password"
        type="password"
      />
      <button type="button" onClick={() => dispatch({ type: 'RESET' })}>Reset</button>
      <pre>{JSON.stringify(state, null, 2)}</pre>
    </form>
  );
}
```

**Real-World Application:**  
This pattern is essential for managing complex forms, such as registration or checkout forms, where fields are interdependent.

**Extension Challenge:**  
Add form validation to disable the submit button if either field is empty.

---

### Exercise 3: Todo List with useReducer  
**Difficulty:** Challenge  
**Estimated Time:** 30-40 minutes  
**Objective:** Build a simple todo list app using `useReducer` to manage a list of todos—adding, toggling completion, and removing todos.

**Description:**  
You’ll create a todo list where each todo has a unique id, text, and completed status. The reducer will handle actions for adding a todo, toggling its completion, and removing it. This will give you hands-on experience with array state, immutability, and more advanced reducer logic.

**Instructions:**
1. Create a functional component named `TodoList`.
2. The initial state should be an empty array `[]`.
3. Write a reducer with the following cases:
    - `'ADD_TODO'`: Adds a new todo object `{ id, text, completed: false }`.
    - `'TOGGLE_TODO'`: Toggles the `completed` status of a todo by id.
    - `'REMOVE_TODO'`: Removes a todo by id.
4. Implement an input field and button to add a todo.
5. Render the list of todos, each with:
    - The todo text
    - A button to toggle completion (e.g., strikethrough when completed)
    - A button to remove the todo
6. Ensure all actions update the state correctly.

**Expected Outcome:**  
A todo list where you can add, toggle, and remove todos, with UI reflecting each state.

**Hints:**  
- Use `Date.now()` or a counter for unique ids.
- Use `.map()` to render todos and `.filter()` to remove.

**Sample Solution/Approach:**
```jsx
import React, { useReducer, useState } from 'react';

function reducer(state, action) {
  switch (action.type) {
    case 'ADD_TODO':
      return [
        ...state,
        { id: Date.now(), text: action.text, completed: false }
      ];
    case 'TOGGLE_TODO':
      return state.map(todo =>
        todo.id === action.id
          ? { ...todo, completed: !todo.completed }
          : todo
      );
    case 'REMOVE_TODO':
      return state.filter(todo => todo.id !== action.id);
    default:
      return state;
  }
}

function TodoList() {
  const [state, dispatch] = useReducer(reducer, []);
  const [input, setInput] = useState('');

  const addTodo = () => {
    if (input.trim() === '') return;
    dispatch({ type: 'ADD_TODO', text: input });
    setInput('');
  };

  return (
    <div>
      <input
        value={input}
        onChange={e => setInput(e.target.value)}
        placeholder="Add todo"
      />
      <button onClick={addTodo}>Add</button>
      <ul>
        {state.map(todo => (
          <li key={todo.id} style={{
            textDecoration: todo.completed ? 'line-through' : 'none'
          }}>
            {todo.text}
            <button onClick={() => dispatch({ type: 'TOGGLE_TODO', id: todo.id })}>
              {todo.completed ? 'Undo' : 'Complete'}
            </button>
            <button onClick={() => dispatch({ type: 'REMOVE_TODO', id: todo.id })}>
              Remove
            </button>
          </li>
        ))}
      </ul>
    </div>
  );
}
```

**Real-World Application:**  
Managing lists (shopping, tasks, notifications) is common in apps. This pattern is foundational for scalable, maintainable code when handling arrays of complex objects.

**Extension Challenge:**  
Add an “Edit” feature to change the text of an existing todo.

---

## 4. Additional Resources for Further Learning

- [React documentation: useReducer](https://react.dev/reference/react/useReducer)
- [Blog: “You Might Not Need Redux”](https://react.dev/learn/you-might-not-need-an-external-state-management-library)
- [useReducer vs useState](https://kentcdodds.com/blog/use-state-to-manage-state)
- [Egghead video: Use the useReducer Hook](https://egghead.io/lessons/react-use-the-usereducer-hook)
- [FreeCodeCamp Guide: React useReducer Hook](https://www.freecodecamp.org/news/a-guide-to-useReducer-in-react-ecb9952e406c/)

---

## 5. Key Takeaways and Summary

- **`useReducer`** is a React hook for managing complex state logic in functional components, especially when state transitions depend on previous state or involve multiple sub-values.
- It uses a reducer function to centralize all state transitions, improving readability and maintainability.
- State updates are triggered by dispatching actions, making your code structure more predictable.
- `useReducer` is ideal for forms, lists, and any scenario where state logic is intricate.
- Understanding how and when to use `useReducer` will help you write scalable, organized, and maintainable React code.

**In summary:**  
For simple, independent state, use `useState`. As your state grows in complexity or you want to group related logic, reach for `useReducer` to keep your components clean and your state predictable.

---

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Topic:** React hooks

---

### Exercise 2

📝 **Task:** Skill Level:** Beginner

---

### Exercise 3

📝 **Task:** Reducer Function Structure:**

---

### Exercise 4

📝 **Task:** Hook Usage:**

---

### Exercise 5

📝 **Task:** Step 1: Setup**

---

### Exercise 6

📝 **Task:** How it works:**

---

### Exercise 7

📝 **Task:** Key points:**

---

### Exercise 8

📝 **Task:** 

---

### Exercise 9

📝 **Task:** Difficulty:** Beginner

---

### Exercise 10

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 11

📝 **Task:** Objective:** Implement a simple counter using `useReducer` to practice the basic hook structure and action dispatching.

---

### Exercise 12

📝 **Task:** Description:**

---

### Exercise 13

📝 **Task:** Instructions:**

---

### Exercise 14

📝 **Task:** Expected Outcome:**

---

### Exercise 15

📝 **Task:** Hints:**

---

### Exercise 16

📝 **Task:** Each action object should have a `type` property.

---

### Exercise 17

📝 **Task:** Use `dispatch({ type: 'increment' })` to increase the count.

---

### Exercise 18

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 19

📝 **Task:** Real-World Application:**

---

### Exercise 20

📝 **Task:** Extension Challenge:**

---

### Exercise 21

📝 **Task:** 

---

### Exercise 22

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 23

📝 **Task:** Estimated Time:** 20-25 minutes

---

### Exercise 24

📝 **Task:** Objective:** Use `useReducer` to manage a form with multiple fields and a reset action, practicing more complex state management.

---

### Exercise 25

📝 **Task:** Description:**

---

### Exercise 26

📝 **Task:** Instructions:**

---

### Exercise 27

📝 **Task:** Updates a single field when the action type is `'SET_FIELD'`.

---

### Exercise 28

📝 **Task:** Resets both fields when the action type is `'RESET'`.

---

### Exercise 29

📝 **Task:** Expected Outcome:**

---

### Exercise 30

📝 **Task:** Hints:**

---

### Exercise 31

📝 **Task:** The `'SET_FIELD'` action should include the field name and value.

---

### Exercise 32

📝 **Task:** Use `[action.field]` to dynamically update the field.

---

### Exercise 33

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 34

📝 **Task:** Real-World Application:**

---

### Exercise 35

📝 **Task:** Extension Challenge:**

---

### Exercise 36

📝 **Task:** 

---

### Exercise 37

📝 **Task:** Difficulty:** Challenge

---

### Exercise 38

📝 **Task:** Estimated Time:** 30-40 minutes

---

### Exercise 39

📝 **Task:** Objective:** Build a simple todo list app using `useReducer` to manage a list of todos—adding, toggling completion, and removing todos.

---

### Exercise 40

📝 **Task:** Description:**

---

### Exercise 41

📝 **Task:** Instructions:**

---

### Exercise 42

📝 **Task:** `'ADD_TODO'`: Adds a new todo object `{ id, text, completed: false }`.

---

### Exercise 43

📝 **Task:** `'TOGGLE_TODO'`: Toggles the `completed` status of a todo by id.

---

### Exercise 44

📝 **Task:** `'REMOVE_TODO'`: Removes a todo by id.

---

### Exercise 45

📝 **Task:** The todo text

---

### Exercise 46

📝 **Task:** A button to toggle completion (e.g., strikethrough when completed)

---

### Exercise 47

📝 **Task:** A button to remove the todo

---

### Exercise 48

📝 **Task:** Expected Outcome:**

---

### Exercise 49

📝 **Task:** Hints:**

---

### Exercise 50

📝 **Task:** Use `Date.now()` or a counter for unique ids.

---

### Exercise 51

📝 **Task:** Use `.map()` to render todos and `.filter()` to remove.

---

### Exercise 52

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 53

📝 **Task:** Real-World Application:**

---

### Exercise 54

📝 **Task:** Extension Challenge:**

---

### Exercise 55

📝 **Task:** 

---

### Exercise 56

📝 **Task:** In summary:**

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React documentation: useReducer](https://react.dev/reference/react/useReducer)
- [Blog: “You Might Not Need Redux”](https://react.dev/learn/you-might-not-need-an-external-state-management-library)
- [useReducer vs useState](https://kentcdodds.com/blog/use-state-to-manage-state)
- [Egghead video: Use the useReducer Hook](https://egghead.io/lessons/react-use-the-usereducer-hook)
- [FreeCodeCamp Guide: React useReducer Hook](https://www.freecodecamp.org/news/a-guide-to-useReducer-in-react-ecb9952e406c/)
- 
- **`useReducer`** is a React hook for managing complex state logic in functional components, especially when state transitions depend on previous state or involve multiple sub-values.
- It uses a reducer function to centralize all state transitions, improving readability and maintainability.
- State updates are triggered by dispatching actions, making your code structure more predictable.
- `useReducer` is ideal for forms, lists, and any scenario where state logic is intricate.
- Understanding how and when to use `useReducer` will help you write scalable, organized, and maintainable React code.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
