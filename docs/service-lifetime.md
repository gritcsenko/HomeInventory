# How to choose the lifetime of a service

This page is for developers who register a service. Follow the steps in order. Choose the lifetime from what the service does, not from how a similar service is registered.

In short:

1. A service that keeps data of one request is scoped. One that keeps data for all requests is a singleton. One that keeps data of the object that uses it is transient.
2. A service that keeps nothing is transient if it is cheap to create, and a singleton if it is expensive to create. If it is cheap but the container has to dispose of it, it is scoped.
3. A singleton never keeps a scoped service.
4. If these answers conflict, a lifetime or the design changes.

To find the cause of a problem, go to [Failure modes](#failure-modes).

Repeat the steps whenever the inside of a service changes in one of these ways, even if its interface stays the same:

- It keeps other data than before, or stops keeping data.
- It receives another service.
- It becomes more expensive or cheaper to create.
- It is no longer safe to use from several threads.
- It now has to be disposed of.

## Terms

| Term | Meaning |
|:---|:---|
| Singleton | One instance for the whole application |
| Scoped | One instance for each scope |
| Transient | A new instance each time a service is needed |
| Scope | The time in which scoped services live. Each request has its own scope. Code can also create one, for example for work in the background. The "Scope Accessor" pattern of this project is something else: it passes a service from an endpoint to the methods that it calls. |
| Container | The part of .NET that creates the registered services and disposes of them |
| Factory method | A method that you register to create a service, instead of letting the container call the constructor |
| State | Data that the service keeps between two calls and that can change |

"Shall" marks a requirement. "Should" marks a recommendation: you can choose differently if you have a reason, and you write that reason in the pull request.

## Step 1: Ask whose state the service keeps

Data that a method receives, uses and forgets is not state. This is also true for data, or a service, that the method gets through an accessor: an object that returns what belongs to the current request. A service can keep the accessor, but not what it returns. The accessor itself can be a singleton, because it keeps the requests apart.

A service that it receives in the constructor is not its state either. Step 3 covers those.

| The service keeps | Lifetime | If you choose wrongly |
|:---|:---|:---|
| Data of one request | Scoped | As a singleton, it shows the data of one user to another. As a transient, each part of the request sees different data. |
| Data that all requests share | Singleton | With any other lifetime, each request starts without the shared data. |
| Data of the one object that uses it | Transient | With any other lifetime, two objects that use the service change each other's data. |
| Nothing | Go on with step 2 | Every lifetime gives the right result. |

If a service keeps data of more than one kind, that is a [conflict](#when-the-answers-conflict).

## Step 2: If it keeps nothing, ask what it costs to create

- **Cheap to create:** the service should be transient. If someone later adds state by mistake, the data is lost, which a test can show. In a singleton, the same mistake can show the data of one user to another.
- **Cheap to create, but the container has to dispose of it:** the service should be scoped. Then there is only one instance to dispose of in each scope.
- **Expensive to create:** the service should be a singleton. Examples are a service that reads a file or compiles a pattern in its constructor. If it has to be disposed of, the container does that when the application stops.

## Step 3: Check what the service receives

Look at each constructor parameter. A service keeps what it receives for as long as it lives.

- A singleton shall not receive a scoped service. It would keep the service of the first request forever.
- A singleton shall not receive a transient service that in turn receives a scoped one, however many services are in between. It would keep the scoped service through them.
- A singleton should not receive a transient service that keeps state. That state would then be shared by all requests.

Two things are easy to miss:

- **Some classes are singletons although nobody registers them as such:** background services, and middleware that does not implement `IMiddleware`. The rules apply to them too. Such middleware can receive a scoped service as a parameter of its `InvokeAsync` method. Middleware that implements `IMiddleware` is registered like any other service, so do the steps for it.
- **A service provider as a parameter hides what the service receives.** A singleton that asks it for a scoped service breaks the first rule.

If the service breaks one of these rules, that is a [conflict](#when-the-answers-conflict).

## Step 4: Check who receives the service

Look at each class that has the service as a constructor parameter, and apply step 3 to that class. If you make a service scoped, a singleton that uses it is now in [conflict](#when-the-answers-conflict). Then the lifetime of that singleton can change too.

## Step 5: Check the demands of the lifetime

- **Singleton:** it shall be safe to use from several threads at once, because requests run at the same time.
- **Scoped:** it shall not be used by several tasks at the same time, unless it is safe for that. Parts of one request can also run in parallel.
- **Transient:** it shall not need to be disposed of by the container. The container keeps every such instance until the scope ends, or until the application stops if a singleton uses it. Step 2 already makes such a service scoped or a singleton if it keeps nothing. If it keeps data of the object that uses it, that is a [conflict](#when-the-answers-conflict).

## Step 6: Start the application

Run the integration tests, or start the application in the development environment. If a singleton receives a scoped service, the application does not start, and the error names both services:

```text
Cannot consume scoped service '…' from singleton '…'.
```

If a factory method creates the service, or the service asks a service provider, .NET cannot see what the service receives. Then the application starts, and the error appears only when the service is used for the first time:

```text
Cannot resolve scoped service '…' from root provider.
```

Outside the development environment there is no error at all: the singleton silently keeps the service of the first request. So such a service needs a test that uses it in the development environment.

The application does not find the other mistakes on this page. Look for them in the code review.

## When one interface has several implementations

An interface has no lifetime. Each implementation has its own, so do the steps for each of them. Two implementations of the same interface can have different lifetimes.

The class that receives the interface does not know which implementation it gets. What counts in steps 3 and 4 depends on how it receives them:

| The class receives | What counts |
|:---|:---|
| All implementations, as a collection | Every implementation. A single scoped one is enough for a conflict with a singleton. |
| One implementation, and several are registered | The implementation that was registered last, because .NET provides that one. |
| One implementation, chosen by a key | The implementation with that key. |

- **A new implementation can cause a conflict** in a class that nobody changed. Do step 4 for the new implementation before you register it.
- **The error names the interface**, not the implementation. Look at the lifetime of each implementation to find the cause.
- **Do not give all implementations the same lifetime to solve a conflict.** Solve it for the implementation that causes it, as described in [When the answers conflict](#when-the-answers-conflict).
- **A method that registers implementations** should not set one lifetime for all of them, unless the steps give the same answer for each.

Example: a singleton receives all checks for a new password as a collection. The check for the length keeps nothing and is transient. A new check keeps the name of the current user, which the password must not contain, so it is scoped. The singleton is now in conflict, although neither it nor the first check changed.

## When a service wraps another one

Two patterns wrap a service:

- A **decorator** has the same interface as the service inside it and adds something, such as a cache or a log message.
- An **adapter** gives the service inside it a different interface.

The wrapper and the service inside it are two services, so do the steps for each of them, starting with the inner one. These points need attention:

- **The wrapper keeps the inner service for as long as it lives.** Step 3 applies: a singleton wrapper shall not receive a scoped inner service. A wrapper that lives shorter than the inner service is fine.
- **Ask whose state the wrapper itself keeps.** A wrapper that only passes calls on keeps nothing. A cache is state that all requests share, even if the inner service is scoped.
- **The classes that use the service now depend on the lifetime of the wrapper.** If you put a scoped decorator around a singleton, every singleton that uses it is in conflict. Do step 4 for the wrapper.
- **In a chain of decorators, check every link.** The class that uses the service sees only the outermost one, but a scoped service further inside causes the same conflict.
- **Register the inner service on its own**, and let the container create it. If a factory method creates the inner service with `new`, the container does not dispose of it.
- **Decorators are often created by a factory method.** Then step 6 finds a wrong lifetime only when the service is used.

Example: a service that loads products is scoped, because it keeps the entities that it read for the current request. A decorator caches what this service loads, and all requests share the cache. The cache makes the decorator a singleton, but a singleton shall not receive the scoped service. Both answers are right, so the design changes: the cache moves into its own singleton. The decorator then keeps nothing and becomes transient. It receives the cache and the service that loads products. The cache keeps copies of the data, not the entities themselves, because those belong to one request.

## When the answers conflict

A conflict shows that something has to change: the lifetime of one service, the lifetimes of both, or the design. Do not pick a lifetime that only makes the error go away: the service would then lose data or share data it must not share.

A conflict has one of these causes:

- **A new service does not fit.** The steps give a lifetime that the services around it do not allow, or the service keeps data of more than one kind.
- **A service changed inside.** Its lifetime was right, but one of the changes listed at the top of this page made it wrong. This happens even if everyone follows the steps.
- **A service was registered without these steps.** Its lifetime was wrong from the start.
- **An implementation was added** to an [interface that has several](#when-one-interface-has-several-implementations). All lifetimes can be right, but a class that receives the interface now also gets a service with another lifetime. The same happens when a decorator is put around a service.

If the conflict is inside one service, for example because it keeps two kinds of data, go to the table below.

**If the conflict is between two services, first check both.** The lifetime of one or both can change. Do steps 1 and 2 for each of them. Then do steps 3 and 4 for each service whose lifetime changes, and continue until no conflict is left.

Example of a change that affects both services:

1. A service that formats messages keeps nothing and is cheap to create, so it is transient. A report service receives it. The report service keeps nothing but is expensive to create, because it compiles its templates, so it is a singleton. Both lifetimes are right.
2. The formatter now also keeps the ID of the request. Step 1 makes it scoped.
3. Step 4 finds the conflict: the report service is a singleton and can no longer receive the formatter.
4. The compiled templates move into their own singleton. The report service is now cheap to create, so step 2 makes it transient, and it can receive the formatter.

**If the lifetimes are right, or the conflict is inside one service, change the design:**

| Conflict | Change |
|:---|:---|
| The service keeps data of more than one kind | Split it into one service for each kind. |
| A singleton needs a scoped service | Pass the scoped service, or the data from it, to the method that needs it. If the singleton works outside a request, let it receive `IServiceScopeFactory`, create a scope for each piece of work and dispose of that scope afterwards. |
| A [wrapper](#when-a-service-wraps-another-one) keeps data that all requests share, and the service inside it is scoped | Move the shared data into its own singleton. |
| A singleton needs a transient service that keeps state | Let the singleton create a new instance for each piece of work. |
| A service that keeps nothing is a singleton only because it is expensive to create, and it needs a scoped service | Move the expensive part into its own singleton. The rest is then cheap to create, so step 2 applies to it. |
| A singleton is not safe to use from several threads | Make its state safe to share, or stop sharing it. |
| A transient service that keeps data of the object that uses it has to be disposed of | Create it with a factory, and let the code that uses it dispose of it. |

After the change, start again with step 1 for each service that you changed.

An existing registration is no reason to keep a lifetime. If it differs from the answer of these steps, change it.

## Failure modes

This table helps in two ways: to find the cause of a problem, and to know what to look for in a code review. The failures that are hardest to notice come first.

| What is wrong | What happens | When you notice it | How to prevent it |
|:---|:---|:---|:---|
| A singleton keeps data of one request in a field | One user sees the data of another | No error. A user reports it. | Step 1 |
| A singleton keeps a scoped service | It uses the service of the first request for all others | In development, an error at the start, or at the first use if a factory method or a service provider is involved. Elsewhere, no error. | Steps 3, 4 and 6 |
| One class that keeps data is registered for two interfaces | There are two instances, and each has only a part of the data | No error, but data is missing | Register the class once. Register each interface with the same lifetime and a factory method that returns the instance of the class. |
| Code creates its own scope during a request | It gets other instances than the request, so changes are not saved together | No error, but data is missing | Create a scope only for work that is independent of the request |
| Work continues after the request has ended | The scoped services that it uses are already disposed of | An error in the background that nobody may see | Create a scope for that work |
| A singleton is not safe for several threads | Data is damaged, or calls fail now and then | Under load, and hard to repeat | Step 5 |
| A scoped service is used by several tasks at once | Data is damaged, or calls fail now and then | When calls happen to overlap, and hard to repeat | Wait for one task before you start the next, or create a scope for each task |
| The application runs in several copies | Each copy has its own singletons, so the data differs | Results depend on the copy that answers | Keep such data outside the application, for example in the database |
| A service listens to an event of a singleton and never stops | The singleton keeps every such service in memory | Memory use grows slowly | Stop listening when the service is disposed of |
| A singleton uses a transient service that has to be disposed of | It is not disposed of until the application stops | Memory or connections run out slowly | Step 5 |
| You create the instance yourself and register it, or a factory method creates an inner service with `new` | The container does not dispose of it | Files or connections stay open | Let the container create it |
| A singleton keeps settings that it read when it was created | New settings have no effect | Only a restart helps | Read the settings when they are needed |
| A transient service keeps data that others expect to share | Each object that uses the service has its own data | Wrong results at once, so a test finds it | Step 1 |

## Examples

| Service | What decides | Lifetime |
|:---|:---|:---|
| Keeps the ID of the request for log messages | Data of one request | Scoped |
| Keeps entities that were read, to save their changes together | Data of one request | Scoped |
| Keeps exchange rates so that they are read only once a day | Data that all requests share | Singleton |
| Collects the parts of one text and then joins them | Data of the one object that uses it | Transient |
| Converts liters to gallons | Keeps nothing, cheap to create | Transient |
| Encrypts text with a key object that has to be disposed of | Keeps nothing, cheap to create, has to be disposed of | Scoped |
| Checks text with patterns that it compiles in its constructor | Keeps nothing, expensive to create | Singleton |

## Sources

- [Dependency injection guidelines for .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines)
- [Service lifetimes in .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)
- [Captive dependency](https://blog.ploeh.dk/2014/06/02/captive-dependency/), the article that named the mistake in step 3
