export async function create(canvas, values) {
  await import("./lib/chart.umd.min.js");
  const Chart = globalThis.Chart;
  const chart = new Chart(canvas, {
    type: "bar",
    data: { labels: ["Razor", "Forms", "APIs"], datasets: [{ label: "Bookings", data: values }] },
  });
  canvas.dataset.chartReady = "true";
  return {
    update(next) {
      chart.data.datasets[0].data = next;
      chart.update();
    },
    dispose() {
      chart.destroy();
    },
  };
}
