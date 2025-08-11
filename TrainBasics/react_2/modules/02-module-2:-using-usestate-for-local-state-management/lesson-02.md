# Lesson 02: Working with Different Data Types

**Module:** Module 2: Using useState for Local State Management  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Manage state for strings, numbers, arrays, and objects
- Update complex state objects immutably

## 📚 Lesson Content

---
# Module 2: Using useState for Local State Management

## Lesson: Working with Different Data Types

**Topic:** React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### Introduction to useState

In React, **state** allows components to store and manage dynamic data. The `useState` hook is the most fundamental way to manage local state in functional components. It enables your component to "remember" information and respond to changes—such as user input, API responses, or UI events.

While you might start by managing simple values, real-world applications often require you to handle different types of data, such as strings, numbers, arrays, and objects. Understanding how to manage and update each type is essential for building interactive and robust React applications.

### State for Different Data Types

#### 1. Strings and Numbers

**Strings** and **numbers** are *primitive* data types. Managing them with `useState` is straightforward because they are updated by simple reassignment.

Example:
```jsx
const [name, setName] = useState('Alice'); // String state
const [count, setCount] = useState(0);     // Number state
```

Updating state for primitives is as simple as calling the setter function with the new value:
```jsx
setName('Bob');
setCount(count + 1);
```

#### 2. Arrays

Arrays are *reference* data types, meaning their values are not copied, but referenced. Updating an array must be done **immutably**; you should not modify the existing array directly, but instead create a new one.

Example:
```jsx
const [items, setItems] = useState([]); // Array state
```

Appending an item:
```jsx
setItems([...items, 'New Item']);
```

Removing an item:
```jsx
setItems(items.filter(item => item !== 'Item to remove'));
```

#### 3. Objects

Objects are also reference types. Like arrays, you must update objects immutably. Never change the properties of the current object directly. Instead, create a new object with the updated properties.

Example:
```jsx
const [user, setUser] = useState({ name: 'Alice', age: 25 });
```

Updating an object property:
```jsx
setUser({ ...user, age: 26 });
```

Adding a new property:
```jsx
setUser({ ...user, email: 'alice@example.com' });
```

#### Immutability and Why It Matters

Updating state immutably means creating a new copy of the data structure with the necessary changes. This practice is crucial in React because it ensures:
- Predictable updates (React can see when and what to re-render)
- Avoiding unexpected bugs from shared references
- Easier debugging and state tracking

### Recap

- `useState` can manage any data type.
- Updating arrays/objects immutably is essential to avoid bugs.
- Use the spread operator (`...`) and array methods like `filter`, `map`, or `concat` for immutability.

---

## 2. Step-by-Step Examples with Code

### Example 1: Managing String State

```jsx
import React, { useState } from 'react';

function Greeting() {
  const [name, setName] = useState('Alice');

  return (
    <div>
      <p>Hello, {name}!</p>
      <input
        value={name}
        onChange={e => setName(e.target.value)}
        placeholder="Type your name"
      />
    </div>
  );
}
```

---

### Example 2: Managing Number State

```jsx
import React, { useState } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <p>Count: {count}</p>
      <button onClick={() => setCount(count + 1)}>Increase</button>
      <button onClick={() => setCount(count - 1)}>Decrease</button>
    </div>
  );
}
```

---

### Example 3: Managing Array State

```jsx
import React, { useState } from 'react';

function TodoList() {
  const [todos, setTodos] = useState(['Learn React']);

  function addTodo() {
    setTodos([...todos, `New Task ${todos.length + 1}`]);
  }

  return (
    <div>
      <ul>
        {todos.map((todo, i) => <li key={i}>{todo}</li>)}
      </ul>
      <button onClick={addTodo}>Add Todo</button>
    </div>
  );
}
```

---

### Example 4: Managing Object State

```jsx
import React, { useState } from 'react';

function Profile() {
  const [profile, setProfile] = useState({ name: 'Alice', age: 25 });

  function updateAge() {
    setProfile({ ...profile, age: profile.age + 1 });
  }

  return (
    <div>
      <p>Name: {profile.name}</p>
      <p>Age: {profile.age}</p>
      <button onClick={updateAge}>Increase Age</button>
    </div>
  );
}
```

---

## 3. Hands-On Exercises

### Exercise 1: Manage a String State

**Task:**  
Create a component with a text input and a heading. The heading should update in real time as the user types.

---

### Exercise 2: Simple Counter

**Task:**  
Set up a counter with two buttons: “+” to increment and “–” to decrement the count. Display the current count.

---

### Exercise 3: Add Items to a List (Array State) *(Intermediate)*

**Task:**  
Make a list of favorite colors. Allow the user to type a color and add it to the list when clicking “Add.” Render all colors as a list.

---

### Exercise 4: Update an Object State *(Intermediate)*

**Task:**  
Build a simple user profile form with inputs for name and age. Update the profile state as the user types, and display the current profile below the inputs.

---

### Exercise 5: Remove an Item from an Array *(Challenge)*

**Task:**  
Expand the color list (from Exercise 3) to allow users to remove a color from the list by clicking a “Remove” button next to each color.

---

## 4. Additional Resources for Further Learning

- [React Official Documentation: useState](https://react.dev/reference/react/useState)
- [React Docs: State: A Component’s Memory](https://react.dev/learn/state-a-components-memory)
- [MDN Web Docs: Working with objects](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Working_with_Objects)
- [MDN Web Docs: Working with arrays](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array)
- [Egghead.io: Update Arrays and Objects in State](https://egghead.io/lessons/react-update-arrays-and-objects-in-state)

---

## 5. Key Takeaways and Summary

- **useState** can manage all data types: strings, numbers, arrays, and objects.
- **Primitive types** (strings, numbers) are easy to update: just call the setter with a new value.
- **Arrays and objects** must be updated **immutably**—never change them in place. Always create a new copy with the desired changes.
- Use the **spread operator** (`...`), and array methods like `map`, `filter`, and `concat` to manage complex state updates.
- Immutability ensures React can track changes and update the UI reliably.
- Practice with hands-on examples to build your confidence and skills.

**Remember:** Immutability is key for predictable, bug-free React apps. Master it, and you’re well on your way to becoming a React pro!

---

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Topic:** React Hooks

### Exercise 2

Skill Level:** Beginner

### Exercise 3

Strings** and **numbers** are *primitive* data types. Managing them with `useState` is straightforward because they are updated by simple reassignment.

### Exercise 4

Predictable updates (React can see when and what to re-render)

### Exercise 5

Task:**

### Exercise 6



### Exercise 7

Task:**

### Exercise 8



### Exercise 9

Task:**

### Exercise 10



### Exercise 11

Task:**

### Exercise 12



### Exercise 13

Task:**

### Exercise 14



### Exercise 15

Practice with hands-on examples to build your confidence and skills.

### Exercise 16

Remember:** Immutability is key for predictable, bug-free React apps. Master it, and you’re well on your way to becoming a React pro!

### Exercise 17



## 📖 Additional Resources

Explore these resources for deeper understanding:

- Avoiding unexpected bugs from shared references
- Easier debugging and state tracking
- `useState` can manage any data type.
- Updating arrays/objects immutably is essential to avoid bugs.
- Use the spread operator (`...`) and array methods like `filter`, `map`, or `concat` for immutability.
- 
- 
- 
- 
- 
- [React Official Documentation: useState](https://react.dev/reference/react/useState)
- [React Docs: State: A Component’s Memory](https://react.dev/learn/state-a-components-memory)
- [MDN Web Docs: Working with objects](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Working_with_Objects)
- [MDN Web Docs: Working with arrays](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array)
- [Egghead.io: Update Arrays and Objects in State](https://egghead.io/lessons/react-update-arrays-and-objects-in-state)
- 
- **useState** can manage all data types: strings, numbers, arrays, and objects.
- **Primitive types** (strings, numbers) are easy to update: just call the setter with a new value.
- **Arrays and objects** must be updated **immutably**—never change them in place. Always create a new copy with the desired changes.
- Use the **spread operator** (`...`), and array methods like `map`, `filter`, and `concat` to manage complex state updates.
- Immutability ensures React can track changes and update the UI reliably.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
