document.addEventListener("click", async (event) => {
  const action = event.target.closest("[data-circuit-action]")?.dataset.circuitAction;
  if (!action) return;
  const output = document.getElementById("circuit-browser-status");
  try {
    if (action === "pause") {
      output.textContent = "Requesting pause";
      await Blazor.pauseCircuit();
      output.textContent = "Circuit paused; use Resume without a full reload";
    } else {
      output.textContent = "Resuming";
      await Blazor.resumeCircuit();
      output.textContent = "Circuit resumed";
    }
  } catch (error) {
    output.textContent = "Circuit operation failed: " + error.message;
  }
});
