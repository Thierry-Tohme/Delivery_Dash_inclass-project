# CSC 231: Delivery progress and UI

Goal: explain and extend the delivery counter, package instructions, and three-delivery completion message in one hour.

## Run the scene

Open `Assets/Scenes/SampleScene.unity` and press Play. Drive with W/A/S/D, collect the pink package, and bring it to the customer. One package/customer pair is available at a time. Each successful delivery moves both to new random main-road locations. Complete three deliveries to finish. Stop and restart Play Mode to reset the session.

## One-hour walkthrough

| Minutes | Activity |
| --- | --- |
| 0–10 | Play once. Trace `hasPackage` through the pickup and customer conditions in `Assets/Scripts/Collision.cs`. |
| 10–20 | Expand `Delivery UI > Delivery Panel` in the Hierarchy. Inspect the two TextMeshPro labels, their anchors, and the Canvas Scaler. Select Delivery UI to find the text references on its DeliveryUI component; Player's Collision component references that UI component. |
| 20–35 | Explain `deliveriesCompleted`, `deliveryGoal`, `++`, and the interpolated counter string. Predict what would go wrong if the counter increased outside the successful-delivery condition. |
| 35–45 | Trace `DeliveryUI.UpdateDisplay(...)`. Explain how Collision passes the count, goal, and carrying state to the UI, why completion is checked first, and why the display updates only when state changes. |
| 45–50 | Practice: add a temporary `Debug.Log` inside the delivery condition that prints the number of deliveries remaining. Test it, then remove it. |
| 50–60 | Work through the checks below and explain the result of each test. |

## Code to understand

- `[SerializeField]` exposes a private field in the Inspector. The two text references belong to DeliveryUI on the Delivery UI object. Collision on Player only references the DeliveryUI component.
- `Start()` caches the player's ParticleSystem, stops its initial emission, and sets the initial UI.
- The package condition requires no carried package and an unfinished goal.
- The customer condition requires a carried package. Only this branch increments `deliveriesCompleted`.
- `DeliveryUI.UpdateDisplay(...)` derives the display from the count, goal, and package state passed by Collision. It owns text formatting and instruction messages; Collision owns the gameplay state and tells the UI when it changes.
- `player` is already a Driver reference, so `player.SetSpeed(...)` can call it directly.
- A normal `float` cannot be null; the old null comparison in `Driver.SetSpeed` was removed.

## Manual checks

1. Start: `Deliveries: 0 / 3` and `Find a package!`.
2. Visit the customer empty-handed: count stays zero.
3. Pick up a package: the instruction changes to `Deliver to a customer!`; count stays zero.
4. While carrying a package, it stays hidden and the customer stays at the same location.
5. Deliver: the count increases once, the particles stop emitting, and normal speed returns.
6. After delivery, find the newly placed package and customer. Visiting the new customer without a package gives no extra progress and does not move the pair.
7. Repeat until `Deliveries: 3 / 3` and `All deliveries complete!`.
8. Check that the speed boost still works during the round.

The goal is editable on Player. The same package object is reused for every delivery, so raising the goal does not require adding more packages. After the final delivery, the pair is hidden and driving remains available.

## Changing delivery locations

`Assets/Scripts/DeliveryRoute.cs` handles placement. Its component is on Collectibles, with references to the package, customer, player, and 25 transforms under Delivery Road Points.

- `Collision.Start()` chooses the first pair of locations.
- `CollectPackage()` hides the package with `SetActive(false)` instead of destroying it.
- After each delivery, `MoveToNextDelivery()` builds a list of valid pairs and selects one at random.
- The package and customer use different markers, at least 8 units apart and at least 3 units from the player when placed.
- Neither may reuse either marker from the immediately previous delivery. Earlier locations can appear again in later rounds.
- After the goal is reached, `CompleteRoute()` hides both objects.
- Select Collectibles to see cyan road-marker gizmos in the Scene view. Move or add markers on clear main roads and update the Road Points list in the Inspector. Their road placement is authored in the scene, so newly added markers must be checked manually.

Practice explaining the list, nested loops, `continue`, `Random.Range`, and the difference between hiding and destroying an object. You can change Minimum Pair Distance to adjust trip length.

## Verification performed

The original UI and delivery flow were checked in Unity 6000.3.11f1 using real 2D trigger callbacks. The changing-location feature passed checks of all 25 markers against road pixels, 500 randomized pairs (spacing, player clearance, and exclusion of the previous pair), and a complete three-delivery Play Mode run using actual trigger callbacks. Empty visits, package reuse, relocation timing, and final completion were checked. Temporary setup and test helpers were removed afterward.

After extracting DeliveryUI, a further three-delivery Play Mode check passed for the initial counter, pickup instruction, progress updates, completion message, and route relocation. Text references are assigned on the Delivery UI object.
