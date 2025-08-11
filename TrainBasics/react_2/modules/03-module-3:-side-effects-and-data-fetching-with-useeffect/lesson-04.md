# Lesson 04: Cleanup and Avoiding Memory Leaks

**Module:** Module 3: Side Effects and Data Fetching with useEffect  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Implement cleanup functions in useEffect
- Prevent memory leaks in subscriptions and timers

## 📚 Lesson Content

## Module 3: Side Effects and Data Fetching with useEffect  
### Lesson: Cleanup and Avoiding Memory Leaks  
#### Topic: React Hooks  
**Skill Level:** Beginner  

---

### 1. Comprehensive Explanation of the Concepts

React applications often interact with the outside world through effects—operations that go beyond rendering UI, such as fetching data, subscribing to events, or starting timers. The `useEffect` Hook is React's way to perform these side effects in function components.

#### Why Cleanup Matters

Not all effects are "fire-and-forget." Some effects set up ongoing processes, like:

- **Event listeners** (e.g., window resize or scrolling)
- **Subscriptions** (e.g., WebSockets or data streams)
- **Timers** (e.g., `setInterval` or `setTimeout`)

If these aren't properly "cleaned up" when a component unmounts or before the effect runs again, they can cause **memory leaks**. A memory leak happens when your app holds onto resources it no longer needs—event listeners that never get removed, timers that keep running, or subscriptions that stay active. Over time, this can slow down your app or even crash the browser.

#### The Cleanup Function in useEffect

React’s `useEffect` Hook optionally allows you to return a function from your effect. This return value is known as the **cleanup function**. React will call this cleanup function:

- **Before the component unmounts**
- **Before running the effect again due to changed dependencies**

**Syntax:**
```javascript
useEffect(() => {
  // side effect code

  return () => {
    // cleanup code
  };
}, [dependencies]);
```

#### When and What to Clean Up

You should clean up:

- **Timers:** Clear `setInterval` or `setTimeout`.
- **Event listeners:** Remove listeners you've added.
- **Subscriptions:** Unsubscribe from data streams.

This keeps your app efficient and free from bugs caused by "dangling" processes.

#### Common Memory Leak Scenarios

- **Leaving a timer running** after a component disappears.
- **Not removing a listener** when a component unmounts, causing callbacks to be fired on an unmounted component.
- **Continuing to fetch data** or listen to a data stream, even after a component is gone.

#### Example: Event Listener Without Cleanup

```javascript
useEffect(() => {
  window.addEventListener('resize', handleResize);
}, []);
```
If the component using this code unmounts, the event listener stays active, leading to a memory leak.

#### Example: Event Listener With Cleanup

```javascript
useEffect(() => {
  window.addEventListener('resize', handleResize);
  return () => {
    window.removeEventListener('resize', handleResize);
  };
}, []);
```
Now, when the component unmounts, the event listener is removed.

#### How React Handles Cleanup

- **Mount:** `useEffect` runs side effect code.
- **Update:** If dependencies change, React first runs the cleanup function, then the new effect code.
- **Unmount:** React runs the cleanup function.

#### Summary

Implementing cleanup functions in `useEffect` is essential to prevent memory leaks in React apps. Always clean up any resource your effect creates that could persist beyond the life of the component.

---

### 2. Step-by-Step Examples

#### Example 1: Cleaning Up a Timer

```javascript
import React, { useState, useEffect } from 'react';

function TimerComponent() {
  const [seconds, setSeconds] = useState(0);

  useEffect(() => {
    // Start a timer
    const intervalId = setInterval(() => {
      setSeconds(s => s + 1);
    }, 1000);

    // Cleanup function to clear the timer
    return () => {
      clearInterval(intervalId);
      console.log('Timer cleaned up');
    };
  }, []); // Empty dependencies: effect runs on mount and unmount

  return <div>Seconds: {seconds}</div>;
}

export default TimerComponent;
```
**How it works:**  
- The timer starts when the component mounts.
- When the component unmounts, the cleanup function stops the timer.

#### Example 2: Cleaning Up an Event Listener

```javascript
import React, { useEffect } from 'react';

function WindowWidth() {
  useEffect(() => {
    const handleResize = () => {
      console.log('Window resized:', window.innerWidth);
    };

    // Add event listener
    window.addEventListener('resize', handleResize);

    // Cleanup: remove the event listener
    return () => {
      window.removeEventListener('resize', handleResize);
      console.log('Event listener cleaned up');
    };
  }, []);

  return <div>Resize the window and check the console!</div>;
}

export default WindowWidth;
```
**How it works:**  
- The event listener is added when the component mounts.
- When the component unmounts, the event listener is removed.

#### Example 3: Cleaning Up a Subscription

Imagine subscribing to a fake API that sends updates:

```javascript
import React, { useState, useEffect } from 'react';

function FakeAPIComponent() {
  const [data, setData] = useState(null);

  useEffect(() => {
    let isSubscribed = true;

    // Simulate async data stream
    const timeoutId = setTimeout(() => {
      if (isSubscribed) {
        setData('New data received!');
      }
    }, 3000);

    // Cleanup: set isSubscribed to false and clear timeout
    return () => {
      isSubscribed = false;
      clearTimeout(timeoutId);
      console.log('Unsubscribed and cleaned up');
    };
  }, []);

  return <div>{data || 'Waiting for data...'}</div>;
}

export default FakeAPIComponent;
```
**How it works:**  
- The timeout simulates a data stream.
- The cleanup function cancels the timeout if the component unmounts early.

---

### 3. Hands-on Exercises

#### Exercise 1: Clean Up a Timer (Beginner)

Create a component that displays a counter updating every second. When the component unmounts, ensure the timer stops.

*Hint: Use `setInterval` and `clearInterval` inside a `useEffect` Hook.*

---

#### Exercise 2: Prevent Event Listener Leaks (Beginner-Intermediate)

Build a component that listens for mouse movements (`mousemove`) and displays the coordinates. Unmount the component and verify that the event listener is properly removed.

*Hint: Use `window.addEventListener` and `window.removeEventListener` in `useEffect`.*

---

#### Exercise 3: Data Fetch Cancellation (Intermediate)

Simulate a data-fetching component with `setTimeout` (to mimic a network request). If the component unmounts before the timeout finishes, ensure the state is **not updated** after unmounting.

*Hint: Use a `let isMounted = true` flag or a similar pattern in your cleanup function.*

---

#### Exercise 4: Optional Challenge – Multiple Cleanups (Advanced Beginner)

Create a component that sets up a timer and subscribes to a window event (like `resize`). Ensure both are cleaned up properly in the same cleanup function.

---

### 4. Additional Resources for Further Learning

- [React Docs: useEffect](https://react.dev/reference/react/useEffect)
- [React Docs: Effects and Lifecycle](https://react.dev/learn/synchronizing-with-effects)
- [Kent C. Dodds: useEffect Hook – Tips & Tricks](https://kentcdodds.com/blog/useeffect-vs-uselayouteffect)
- [Stack Overflow: How to Avoid Memory Leaks in React](https://stackoverflow.com/questions/53949393/can-i-perform-cleanup-operations-with-useeffect-in-react)

---

### 5. Key Takeaways and Summary

- Effects in React often need **cleanup** to avoid memory leaks.
- The `useEffect` Hook can return a **cleanup function** that React calls before the effect runs again or before the component unmounts.
- Always **clean up** timers, event listeners, and subscriptions in your effects.
- Failing to clean up can lead to **memory leaks** and hard-to-debug bugs in your app.
- Practicing cleanup ensures your React components behave predictably and efficiently.

---

**Remember:**  
Whenever you start something in `useEffect` that can “keep going” (like a timer, subscription, or event listener), make sure to stop it in the cleanup function! This is a key skill for building robust React apps.

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Skill Level:** Beginner

### Exercise 2

Syntax:**

### Exercise 3

How it works:**

### Exercise 4

How it works:**

### Exercise 5

How it works:**

### Exercise 6

Hint: Use `setInterval` and `clearInterval` inside a `useEffect` Hook.*

### Exercise 7



### Exercise 8

Hint: Use `window.addEventListener` and `window.removeEventListener` in `useEffect`.*

### Exercise 9



### Exercise 10

Hint: Use a `let isMounted = true` flag or a similar pattern in your cleanup function.*

### Exercise 11



### Exercise 12



### Exercise 13

Remember:**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- **Before the component unmounts**
- **Before running the effect again due to changed dependencies**
- **Timers:** Clear `setInterval` or `setTimeout`.
- **Event listeners:** Remove listeners you've added.
- **Subscriptions:** Unsubscribe from data streams.
- **Leaving a timer running** after a component disappears.
- **Not removing a listener** when a component unmounts, causing callbacks to be fired on an unmounted component.
- **Continuing to fetch data** or listen to a data stream, even after a component is gone.
- **Mount:** `useEffect` runs side effect code.
- **Update:** If dependencies change, React first runs the cleanup function, then the new effect code.
- **Unmount:** React runs the cleanup function.
- 
- The timer starts when the component mounts.
- When the component unmounts, the cleanup function stops the timer.
- The event listener is added when the component mounts.
- When the component unmounts, the event listener is removed.
- The timeout simulates a data stream.
- The cleanup function cancels the timeout if the component unmounts early.
- 
- [React Docs: useEffect](https://react.dev/reference/react/useEffect)
- [React Docs: Effects and Lifecycle](https://react.dev/learn/synchronizing-with-effects)
- [Kent C. Dodds: useEffect Hook – Tips & Tricks](https://kentcdodds.com/blog/useeffect-vs-uselayouteffect)
- [Stack Overflow: How to Avoid Memory Leaks in React](https://stackoverflow.com/questions/53949393/can-i-perform-cleanup-operations-with-useeffect-in-react)
- 
- Effects in React often need **cleanup** to avoid memory leaks.
- The `useEffect` Hook can return a **cleanup function** that React calls before the effect runs again or before the component unmounts.
- Always **clean up** timers, event listeners, and subscriptions in your effects.
- Failing to clean up can lead to **memory leaks** and hard-to-debug bugs in your app.
- Practicing cleanup ensures your React components behave predictably and efficiently.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
