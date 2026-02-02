// // Add logout button to Swagger UI
// window.onload = function() {
//     setTimeout(function() {
//         const toolbar = document.querySelector('.topbar-wrapper');
//         if (toolbar && !document.getElementById('swaggerLogout')) {
//             const logoutBtn = document.createElement('button');
//             logoutBtn.id = 'swaggerLogout';
//             logoutBtn.innerHTML = 'Logout';
//             logoutBtn.style.cssText = 'margin-left: 10px; padding: 8px 16px; background: #dc3545; color: white; border: none; border-radius: 4px; cursor: pointer;';
//             logoutBtn.onclick = function() {
//                 fetch('/api/v1/SwaggerLogin/logout', { method: 'POST' })
//                 .then(() => window.location.href = '/swagger-login.html');
//             };
//             toolbar.appendChild(logoutBtn);
//         }
//     }, 1000);
// };