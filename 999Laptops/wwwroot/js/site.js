document.addEventListener('DOMContentLoaded', function () {

    const modalPassInput = document.getElementById('modalPasswordInput');
    if (modalPassInput) {
        modalPassInput.addEventListener('input', function () {
            const val = this.value;
            const requirements = [
                { el: document.getElementById('m-req-length'), valid: val.length >= 8, text: "At least 8 characters" },
                { el: document.getElementById('m-req-upper'), valid: /[A-Z]/.test(val), text: "1 capital letter (A-Z)" },
                { el: document.getElementById('m-req-number'), valid: /[0-9]/.test(val), text: "1 digit (0-9)" },
                { el: document.getElementById('m-req-special'), valid: /[!@#$%^&*(),.?":{}|<>]/.test(val), text: "1 special character" }
            ];

            requirements.forEach(req => {
                if (req.el) {
                    if (req.valid) {
                        req.el.classList.replace('text-danger', 'text-success');
                        req.el.innerHTML = '✔ ' + req.text;
                    } else {
                        req.el.classList.replace('text-success', 'text-danger');
                        req.el.innerHTML = '✘ ' + req.text;
                    }
                }
            });
        });
    }

    const confirmPasswordInput = document.getElementById('modalConfirmPassword');
    const matchMessage = document.getElementById('passwordMatchMessage');
    const registerSubmitBtn = document.getElementById('btnRegisterSubmit');

    if (confirmPasswordInput && modalPassInput) {
        function checkPasswordMatch() {
            const pwd = modalPassInput.value;
            const confirmPwd = confirmPasswordInput.value;

            if (confirmPwd === "") {
                matchMessage.textContent = "";
                matchMessage.style.backgroundColor = "transparent";
                matchMessage.style.borderColor = "transparent";
                if (registerSubmitBtn) registerSubmitBtn.disabled = false;
                confirmPasswordInput.style.borderColor = "#ced4da";
                return;
            }

            if (pwd === confirmPwd) {
                matchMessage.textContent = "✔ Passwords match perfectly!";
                matchMessage.style.color = "#155724";
                matchMessage.style.backgroundColor = "#d4edda";
                matchMessage.style.borderColor = "#c3e6cb";
                confirmPasswordInput.style.borderColor = "#28a745";
                if (registerSubmitBtn) registerSubmitBtn.disabled = false;
            } else {
                matchMessage.textContent = "✘ Passwords do not match.";
                matchMessage.style.color = "#721c24";
                matchMessage.style.backgroundColor = "#f8d7da";
                matchMessage.style.borderColor = "#f5c6cb";
                confirmPasswordInput.style.borderColor = "#dc3545";
                if (registerSubmitBtn) registerSubmitBtn.disabled = true;
            }
        }

        confirmPasswordInput.addEventListener('input', checkPasswordMatch);
        modalPassInput.addEventListener('input', checkPasswordMatch);
    }

    const alerts = document.querySelectorAll('.alert-dismissible');
    alerts.forEach(function (alert) {
        setTimeout(function () {
            const bsAlert = bootstrap.Alert.getInstance(alert) || new bootstrap.Alert(alert);
            bsAlert.close();
        }, 5000);
    });

    document.querySelectorAll('[data-bs-toggle="modal"]').forEach(btn => {
        btn.addEventListener('click', function () {
            const target = this.getAttribute('data-bs-target');
            const currentModal = this.closest('.modal');
            if (currentModal && target) {
                const modalInst = bootstrap.Modal.getInstance(currentModal);
                if (modalInst) modalInst.hide();
            }
        });
    });

    const otpFields = document.querySelectorAll('#profileVerifyEmailModal .otp-field');
    const modalHiddenOtp = document.getElementById('modalHiddenOtp');

    if (otpFields.length > 0) {
        otpFields.forEach((field, index) => {
            field.addEventListener('input', (e) => {
                if (e.target.value.length >= 1 && index < otpFields.length - 1) {
                    otpFields[index + 1].focus();
                }
                combineModalOtp();
            });

            field.addEventListener('keydown', (e) => {
                if (e.key === 'Backspace' && field.value === '' && index > 0) {
                    otpFields[index - 1].focus();
                }
            });

            field.addEventListener('paste', (e) => {
                const data = e.clipboardData.getData('text').trim();
                if (data.length === otpFields.length && /^\d+$/.test(data)) {
                    data.split('').forEach((char, i) => {
                        otpFields[i].value = char;
                    });
                    combineModalOtp();
                    otpFields[otpFields.length - 1].focus();
                }
                e.preventDefault();
            });
        });
    }

    function combineModalOtp() {
        if (modalHiddenOtp) {
            let otp = "";
            otpFields.forEach(f => otp += f.value);
            modalHiddenOtp.value = otp;
        }
    }

    const triggerInput = document.getElementById('triggerVerifyModal');
    if (triggerInput && triggerInput.value === 'true') {
        const userEmail = document.getElementById('tempUserEmail')?.value;
        const displayEmail = document.getElementById('displayEmail');
        const hiddenEmailFields = document.querySelectorAll('.modalVerifyEmail, #modalVerifyEmail');

        if (displayEmail) displayEmail.innerText = userEmail;
        hiddenEmailFields.forEach(input => input.value = userEmail);

        const regModalEl = document.getElementById('registerModal');
        if (regModalEl) {
            const regInstance = bootstrap.Modal.getOrCreateInstance(regModalEl);
            regInstance.hide();
        }

        setTimeout(() => {
            const verifyModalEl = document.getElementById('profileVerifyEmailModal');
            if (verifyModalEl) {
                const verifyInstance = new bootstrap.Modal(verifyModalEl);
                verifyInstance.show();
            }
        }, 400);
    }

    const searchInput = document.getElementById("headerSearchInput");
    const categorySelect = document.getElementById("headerCategorySelect");
    const resultsDropdown = document.getElementById("searchResultsDropdown");
    const resultsList = document.getElementById("searchResultsList");
    let allProducts = [];

    async function fetchSearchData() {
        if (allProducts.length === 0) {
            try {
                const response = await fetch('/api/search/products');
                if (response.ok) {
                    allProducts = await response.json();
                }
            } catch (error) {
                console.error(error);
            }
        }
    }

    function performSearch() {
        const keyword = searchInput.value.toLowerCase().trim();
        const selectedCategory = categorySelect.value;

        if (keyword === "") {
            resultsDropdown.style.display = "none";
            return;
        }

        const filtered = allProducts.filter(product => {
            const matchesKeyword = product.name.toLowerCase().includes(keyword) ||
                product.categoryName.toLowerCase().includes(keyword);
            const matchesCategory = (selectedCategory === "0") ||
                (product.categoryName === selectedCategory);
            return matchesKeyword && matchesCategory;
        });

        renderResults(filtered);
    }

    function renderResults(products) {
        resultsList.innerHTML = "";

        if (products.length === 0) {
            resultsList.innerHTML = '<div class="p-3 text-center text-muted"><i class="fa fa-info-circle"></i> No products found.</div>';
            resultsDropdown.style.display = "block";
            return;
        }

        products.slice(0, 8).forEach(product => {
            const imageUrl = product.image
                ? `https://laptopimages2026.blob.core.windows.net/product-images/${product.image}`
                : '/img/no-image.png';

            const itemHtml = `
                <a href="/ProductDetail/${product.id}" class="list-group-item list-group-item-action d-flex align-items-center justify-content-between p-2" style="border-bottom: 1px solid #eee; text-decoration: none;">
                    <div class="d-flex align-items-center" style="gap: 15px;">
                        <img src="${imageUrl}" style="width: 45px; height: 45px; object-fit: cover; border-radius: 4px; border: 1px solid #ddd;" />
                        <div>
                            <h6 class="mb-0" style="font-size: 14px; font-weight: 600; color: #333; margin: 0;">${product.name}</h6>
                            <span class="badge bg-light text-dark" style="font-size: 11px; margin-top: 2px; border: 1px solid #ccc;">${product.categoryName}</span>
                        </div>
                    </div>
                    <span class="text-danger" style="font-weight: 700; font-size: 14px;">$${product.price.toFixed(2)}</span>
                </a>
            `;
            resultsList.insertAdjacentHTML('beforeend', itemHtml);
        });

        resultsDropdown.style.display = "block";
    }

    if (searchInput) {
        searchInput.addEventListener("focus", fetchSearchData);
        searchInput.addEventListener("input", performSearch);
    }

    if (categorySelect) {
        categorySelect.addEventListener("change", performSearch);
    }

    document.addEventListener("click", function (e) {
        if (searchInput && resultsDropdown && categorySelect) {
            if (!searchInput.contains(e.target) && !resultsDropdown.contains(e.target) && !categorySelect.contains(e.target)) {
                resultsDropdown.style.display = "none";
            }
        }
    });
});