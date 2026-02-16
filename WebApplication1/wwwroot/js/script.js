// document.addEventListener("DOMContentLoaded", () => {
// 	const start = document.querySelector("#hero").getBoundingClientRect().bottom;
// 	 // + window.screen.height / 100 * 4;
// 	const end = document.querySelector("footer").getBoundingClientRect().top;
// 	 // + window.screen.height / 100 ;

// 	document.addEventListener("scroll", testSidebar);


// 	function testSidebar() {
// 		let sidebar = document.querySelector("sidebar");
// 		var user_pos = window.pageYOffset;
// 		var sidebar_top = sidebar.getBoundingClientRect().top;

// 		// console.log(sidebar_top);
// 		// console.log(user_pos)
// 		// console.log(start);
// 		// console.log(end);
// 		// console.log(window.screen.height - sidebar_top);
// 		sidebar.style.top = user_pos + start;

// 		if (sidebar_top <= user_pos ) {
// 			// sidebar.style.position = "fixed";
// 			sidebar.style.top = (sidebar_top / 100) + "vh";
// 		}
// 	}
// })