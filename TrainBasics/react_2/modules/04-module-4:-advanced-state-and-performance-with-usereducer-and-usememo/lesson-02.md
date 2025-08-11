# Lesson 02: Optimizing Performance with useMemo

**Module:** Module 4: Advanced State and Performance with useReducer and useMemo  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Explain when to use useMemo
- Use useMemo to optimize expensive computations

## 📚 Lesson Content

**Module 4: Advanced State and Performance with useReducer and useMemo**  
**Lesson: Optimizing Performance with useMemo**  
**Topic: React Hooks**  
**Skill Level: Beginner**

---

## 1. Comprehensive Explanation of the Concepts

### What is `useMemo` in React?

React is a popular JavaScript library for building user interfaces. As applications grow, they often become more complex, and performance can become an issue. Sometimes, your components perform expensive calculations or operations every time they render—even if the inputs to those calculations haven’t changed. This can make your app feel slow or sluggish.

React provides a special Hook called `useMemo` to help optimize performance by "memoizing" (remembering) the results of expensive calculations. Memoization means that React will save the result of a computation and only recompute it when its dependencies change.

---

### Why Does Performance Matter?

- **Expensive Calculations:** Some functions take a lot of time to execute, such as filtering large lists, complex math, or data processing.
- **Unnecessary Renders:** React components re-render when state or props change. If an expensive calculation is called on every render, it can slow down your app.

---

### How Does `useMemo` Work?

`useMemo` is a React Hook that lets you cache the result of a function. Its syntax is:

```javascript
const memoizedValue = useMemo(() => computeExpensiveValue(a, b), [a, b]);
```

- The first argument is a function that returns the value you want to memoize.
- The second argument is an array of dependencies. The memoized function will only re-run if any dependency changes.
- If dependencies don't change, React returns the previously cached value.

---

### When Should You Use `useMemo`?

**Use `useMemo` when:**
- You have a function that does an expensive calculation.
- The calculation result is needed during rendering.
- The inputs to the calculation don’t change every time.

**Avoid `useMemo` when:**
- The calculation is cheap (fast and simple).
- The dependencies change often, making memoization useless.

Remember: Overusing `useMemo` can make code harder to read and doesn’t always improve performance. Use it only when you notice performance issues.

---

### Practical Use Cases

- Filtering or sorting large arrays.
- Performing complex mathematical computations.
- Calculating derived data from props or state.

---

## 2. Step-by-Step Examples with Code

### Example 1: Without `useMemo`

Suppose you have a component that filters a large list based on user input:

```javascript
import React, { useState } from 'react';

function ExpensiveFilterComponent({ items }) {
  const [query, setQuery] = useState('');

  // Expensive filtering operation
  const filteredItems = items.filter(item => {
    // Imagine this is a complex, slow filter
    for (let i = 0; i < 100000000; i++) {} // Simulate heavy work
    return item.includes(query);
  });

  return (
    <div>
      <input
        value={query}
        onChange={e => setQuery(e.target.value)}
        placeholder="Search"
      />
      <ul>
        {filteredItems.map((item, idx) => <li key={idx}>{item}</li>)}
      </ul>
    </div>
  );
}
```

Every time you type in the input, the expensive filter runs—even if the item list hasn’t changed.

---

### Example 2: Optimizing with `useMemo`

Let’s use `useMemo` to avoid unnecessary recalculations:

```javascript
import React, { useState, useMemo } from 'react';

function ExpensiveFilterComponent({ items }) {
  const [query, setQuery] = useState('');

  // Memoize the filtered items
  const filteredItems = useMemo(() => {
    return items.filter(item => {
      // Simulate expensive work
      for (let i = 0; i < 100000000; i++) {}
      return item.includes(query);
    });
  }, [items, query]); // Only recompute if items or query change

  return (
    <div>
      <input
        value={query}
        onChange={e => setQuery(e.target.value)}
        placeholder="Search"
      />
      <ul>
        {filteredItems.map((item, idx) => <li key={idx}>{item}</li>)}
      </ul>
    </div>
  );
}
```

Now, the expensive calculation only runs when either `items` or `query` changes.

---

### Example 3: Simple Computation (Do NOT use `useMemo`)

```javascript
const sum = a + b; // No need to use useMemo for simple calculations!
```

---

## 3. Hands-On Exercises

### Exercise 1 (Easy):  
**Modify the following code to use `useMemo` to optimize the calculation of the double of a number only when the number changes.**

```javascript
import React, { useState } from 'react';

function DoubleNumber() {
  const [number, setNumber] = useState(1);

  function double(num) {
    // Simulate expensive calculation
    for (let i = 0; i < 100000000; i++) {}
    return num * 2;
  }

  const doubled = double(number);

  return (
    <div>
      <input
        type="number"
        value={number}
        onChange={e => setNumber(Number(e.target.value))}
      />
      <p>Double: {doubled}</p>
    </div>
  );
}
```
*Hint: Use `useMemo` to memoize the result of the `double` function.*

---

### Exercise 2 (Moderate):  
**Given a list of names, use `useMemo` to filter names by a search term and optimize the filter so it only runs when the list or the search term changes.**

---

### Exercise 3 (Challenging):  
**Imagine you have a large array of numbers and a function that calculates the sum of all even numbers (an expensive operation). Use `useMemo` to ensure this sum is only recalculated when the array changes, not on every render.**

---

### Exercise 4 (Bonus):  
**Explore what happens if you remove the dependencies array from `useMemo`. What effect does this have on performance? Try it out and note your observations.**

---

## 4. Additional Resources for Further Learning

- [React Docs: useMemo](https://react.dev/reference/react/useMemo)
- [Kent C. Dodds: When to useMemo and useCallback](https://kentcdodds.com/blog/usememo-and-usecallback)
- [React Performance Optimization Techniques](https://www.smashingmagazine.com/2020/07/optimizing-react-performance/)
- [React Hooks at a Glance](https://react.dev/reference/react)

---

## 5. Key Takeaways and Summary

- **React’s `useMemo` Hook** helps optimize performance by memoizing the result of expensive calculations.
- **Use `useMemo`** when you have a slow calculation that only needs to re-run if its inputs change.
- **Don’t overuse `useMemo`**—for simple or fast calculations, it’s unnecessary.
- **Always provide the correct dependencies array** to ensure `useMemo` works as expected.
- **Performance matters** most when you notice lag or slow renders, especially in large or complex applications.
- With these tools, you can keep your React apps fast and responsive, even as they grow in complexity.

---

**Congratulations!** You’ve learned how and when to use `useMemo` to optimize performance in React apps. Practice the exercises and explore the additional resources to deepen your understanding. Happy coding!

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Module 4: Advanced State and Performance with useReducer and useMemo**

### Exercise 2

Lesson: Optimizing Performance with useMemo**

### Exercise 3

Topic: React Hooks**

### Exercise 4

Skill Level: Beginner**

### Exercise 5

Use `useMemo` when:**

### Exercise 6

Avoid `useMemo` when:**

### Exercise 7

Modify the following code to use `useMemo` to optimize the calculation of the double of a number only when the number changes.**

### Exercise 8

Hint: Use `useMemo` to memoize the result of the `double` function.*

### Exercise 9



### Exercise 10

Given a list of names, use `useMemo` to filter names by a search term and optimize the filter so it only runs when the list or the search term changes.**

### Exercise 11



### Exercise 12

Imagine you have a large array of numbers and a function that calculates the sum of all even numbers (an expensive operation). Use `useMemo` to ensure this sum is only recalculated when the array changes, not on every render.**

### Exercise 13



### Exercise 14

Explore what happens if you remove the dependencies array from `useMemo`. What effect does this have on performance? Try it out and note your observations.**

### Exercise 15



### Exercise 16

Congratulations!** You’ve learned how and when to use `useMemo` to optimize performance in React apps. Practice the exercises and explore the additional resources to deepen your understanding. Happy coding!

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Docs: useMemo](https://react.dev/reference/react/useMemo)
- [Kent C. Dodds: When to useMemo and useCallback](https://kentcdodds.com/blog/usememo-and-usecallback)
- [React Performance Optimization Techniques](https://www.smashingmagazine.com/2020/07/optimizing-react-performance/)
- [React Hooks at a Glance](https://react.dev/reference/react)
- 
- **React’s `useMemo` Hook** helps optimize performance by memoizing the result of expensive calculations.
- **Use `useMemo`** when you have a slow calculation that only needs to re-run if its inputs change.
- **Don’t overuse `useMemo`**—for simple or fast calculations, it’s unnecessary.
- **Always provide the correct dependencies array** to ensure `useMemo` works as expected.
- **Performance matters** most when you notice lag or slow renders, especially in large or complex applications.
- With these tools, you can keep your React apps fast and responsive, even as they grow in complexity.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
