

At its core, BlazorQuery manages query caching based on query keys. Query keys in BlazorQuery are represented by the QueryKey class, 
which stores one or more serializable values that uniquely describe a query’s data.

As long as your query key is serializable and unique to the data being fetched, you can use it to reliably cache and retrieve data.

# The QueryKey Class

QueryKey is a small utility type that stores an array of parts (object[] Parts)
and provides deterministic equality & hashing using JSON serialization.

Deterministic equality:
Two QueryKey instances are considered equal if their serialized JSON representations match, regardless of object property order.

# Simple Query Keys

The simplest form of a query key is a single constant value or string.
This pattern is useful for:
- Generic list or index endpoints
- Non-hierarchical resources
- Global or static data

```
// A list of todos
var key = new QueryKey("todos");

// Something else, whatever!
var key = new QueryKey("something", "special");
```

Use these simple keys when the query doesn’t depend on any parameters or dynamic context.

# Array Keys with Variables

When a query needs additional information to uniquely describe its data,
you can include multiple items (strings, numbers, objects, etc.) inside the QueryKey.

This is useful for:
- Hierarchical or nested resources
- Identifying a specific item by ID or index
- Queries with filters, parameters, or dynamic options

```
// A single todo by ID
var key = new QueryKey("todo", 5);

// A specific todo in preview mode
var key = new QueryKey("todo", 5, new { preview = true });

// A filtered list of completed todos
var key = new QueryKey("todos", new { type = "done" });
```

Each key part contributes to the uniqueness of the query in the cache.

# Deterministic Hashing

BlazorQuery hashes query keys deterministically.
That means object key order doesn’t matter — the following keys are considered equal:

```
new QueryKey("todos", new { status = "active", page = 2 });
new QueryKey("todos", new { page = 2, status = "active" });
new QueryKey("todos", new { page = 2, status = "active", other = (string?)null });
```

However, array order matters, just like in TanStack Query:
```
// These are NOT equal
new QueryKey("todos", "active", 2);
new QueryKey("todos", 2, "active");
new QueryKey("todos", null, 2, "active");

```

This ensures predictable caching behavior while allowing flexible use of objects for parameters.

# Include Variables That Affect Fetching

If your query function depends on a variable, always include that variable in your query key.
The key acts as a dependency signature — whenever any part of it changes, the query will refetch automatically.

```
var query = new UseQuery<Todo>(
    key: new QueryKey("todo", todoId),
    fetchFn: () => FetchTodoById(todoId),
    client
);
```

By including todoId in the query key, BlazorQuery ensures:

Each todoId has its own cached result

Changing todoId triggers a new fetch

Cached data for other todos remains intact