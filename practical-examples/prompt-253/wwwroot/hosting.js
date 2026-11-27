window.courseHosting = {
  inspect: () =>
    JSON.stringify(
      { origin: location.origin, baseURI: document.baseURI, secureContext: isSecureContext },
      null,
      2,
    ),
};
