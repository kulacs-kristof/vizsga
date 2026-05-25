const backToTopButton = document.getElementById('backToTop');

window.addEventListener('scroll', function() {
  if (window.scrollY > 20) {
    backToTopButton.style.display = 'block';
  } else {
    backToTopButton.style.display = 'none';
  }
});

backToTopButton.addEventListener();
