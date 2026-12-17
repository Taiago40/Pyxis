class NavMobile {
    constructor(menuBurguer, navList) {
        this.menuBurguer = document.querySelector(menuBurguer);
        this.navList = document.querySelector(navList);

        this.activeClass = "active";

        this.handleClick = this.handleClick.bind(this);
    }

    handleClick() {
        this.navList.classList.toggle(this.activeClass);
        this.menuBurguer.classList.toggle(this.activeClass);
    }

    addClickEvent() {
        this.menuBurguer.addEventListener("click", this.handleClick);
    }

    init() {
        if (this.menuBurguer) {
            this.addClickEvent();
        }

        return this;
    }
}

const navMobile = new NavMobile(
    ".menu-burguer",
    ".nav-list"
);

navMobile.init();