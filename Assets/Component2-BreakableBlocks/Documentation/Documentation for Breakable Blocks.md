# Component 2 - Breakable Blocks
This Pakage contains a component that makes blocks break when something hits them from any angle however it only happens when the game thinks it is night, to make sure it works there is a test script that drops balls onto the blocks, one ball when it is day so the block doesn't break and one at night so the block breaks

## Example Scene
Open the scene `ExampleBlocks` inside of the `Scenes` folder, this shows two blocks inside of the scene and two balls that have been turned off for now.

## Scripts
### BreakableBlocks
This Script takes advantage of `Unity Events` to make this quite simple which is nice, to make the blocks break, I created an `Event` called `hit`, as shown:

```.cs
[SerializeField]
    private UnityEvent hit;
```

Then I simply used a `OnCollisionEnter2D` method so that when an object enters the collider of the block it will trigger the Event which looks like this:

```.cs
 private void OnCollisionEnter2D(Collision2D other)
    {
         
        hit?.Invoke();
        
    }
```

Then to make sure it only triggered the Event when it is night, we added a `bool` called `isDay` and then below that we added a method called `SetDay` as shown:

```.cs
private bool isDay;

    public void SetDay(bool day)
    {
        isDay = day;
    }
```
This allows us to check whether it is day or not, then we change the block breaking part of the code to have an `if` statement that says, if it is not day then trigger the Event that will break the block:
```.cs
 private void OnCollisionEnter2D(Collision2D other)
    {
        if (!isDay)
        {
            hit?.Invoke();
        }
        
    }
```
The `!isDay` means that it is not day as the ! means not or false.

This Component is now done, next I'll explain the test script we made to make sure it would only trigger at night.

### TestBlocks