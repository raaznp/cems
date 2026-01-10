window.initScrollToTop = () => {
    const mybutton = document.getElementById("btn-back-to-top");
    if (!mybutton) return;

    window.onscroll = function () {
        scrollFunction(mybutton);
    };

    mybutton.addEventListener("click", backToTop);

    function scrollFunction(btn) {
        if (btn && (document.body.scrollTop > 200 || document.documentElement.scrollTop > 200)) {
            btn.style.display = "flex";
        } else if (btn) {
            btn.style.display = "none";
        }
    }

    function backToTop() {
        window.scrollTo({ top: 0, behavior: 'smooth' });
    }
};
