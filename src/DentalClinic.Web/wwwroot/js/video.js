// Plays the large video of the home page in its place. Without this script, its link opens the video's own page.
for (const link of document.querySelectorAll('a[data-player]')) {
  link.addEventListener('click', event => {
    if (event.ctrlKey || event.metaKey || event.shiftKey) return;

    event.preventDefault();
    const player = document.createElement('iframe');
    player.src = `${link.dataset.player}&autoplay=1`;
    player.title = link.getAttribute('aria-label');
    player.allow = 'autoplay; encrypted-media; fullscreen; picture-in-picture';
    player.allowFullscreen = true;
    player.className = link.parentElement.classList.contains('upright') ? 'player upright' : 'player';
    link.replaceWith(player);
    player.focus();
  });
}
