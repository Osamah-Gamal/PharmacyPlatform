// إزالة المفضلة من صفحة المفضلة وتحديث العدد
function removeFavoriteCard(type, id, btn) {
    if (!window.isAuthenticated) {
        showLoginRequiredAlert();
        return;
    }
    fetch('/api/Interactive/favorite', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ entityType: type, entityId: id })
    })
    .then(res => {
        if (!res.ok) {
            if(res.status === 401) {
                showLoginRequiredAlert();
            }
            throw new Error('Network response was not ok');
        }
        return res.json();
    })
    .then(data => {
        // احذف الكارد من الصفحة
        var card = btn.closest('.card');
        if(card) card.remove();
        // حدث العدد في البادج الرئيسية
        var mainBadge = document.querySelector('.badge.bg-danger-subtle');
        if(mainBadge) {
            let n = parseInt(mainBadge.textContent) || 1;
            mainBadge.textContent = (n-1) + ' عنصر مفضل';
        }
        // حدث عدد القسم
        var section = btn.closest('.col-md-4');
        if(section) {
            var badge = section.querySelector('.badge.rounded-pill');
            if(badge) {
                let n = parseInt(badge.textContent) || 1;
                badge.textContent = n-1;
            }
        }
        Swal.fire({
            toast: true,
            position: 'top-end',
            icon: 'info',
            title: 'تم الإزالة من المفضلة',
            showConfirmButton: false,
            timer: 2000,
            timerProgressBar: true
        });
    }).catch(e => console.error("Error", e));
}
function toggleFavorite(type, id, btn) {
    fetch('/api/Interactive/favorite', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ entityType: type, entityId: id })
    })
    .then(res => {
        if (!res.ok) {
            if(res.status === 401) {
                Swal.fire('تنبيه', 'يجب تسجيل الدخول لإضافة المفضلة.', 'warning');
            }
            throw new Error('Network response was not ok');
        }
        return res.json();
    })
    .then(data => {
        const icon = btn.querySelector('i');
        if (data.isFavorite) {
            icon.classList.remove('bi-heart');
            icon.classList.add('bi-heart-fill');
            icon.classList.remove('text-white');
            icon.classList.add('text-danger');
            
            Swal.fire({
                toast: true,
                position: 'top-end',
                icon: 'success',
                title: 'تم الإضافة إلى المفضلة بنجاح',
                showConfirmButton: false,
                timer: 3000,
                timerProgressBar: true
            });
        } else {
            icon.classList.remove('bi-heart-fill');
            icon.classList.add('bi-heart');
            icon.classList.remove('text-danger');
            icon.classList.add('text-secondary');
            
            Swal.fire({
                toast: true,
                position: 'top-end',
                icon: 'info',
                title: 'تم الإزالة من المفضلة',
                showConfirmButton: false,
                timer: 3000,
                timerProgressBar: true
            });
        }
    }).catch(e => console.error("Error", e));
}

function showLoginRequiredAlert() {
    Swal.fire({
        title: 'تنبيه',
        text: 'يجب تسجيل الدخول للتقييم أو الإضافة إلى المفضلة.',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'تسجيل الدخول',
        cancelButtonText: 'إلغاء'
    }).then((result) => {
        if (result.isConfirmed) {
            window.location.href = '/Account/Login?returnUrl=' + encodeURIComponent(window.location.pathname);
        }
    });
}

document.addEventListener('DOMContentLoaded', function() {
    document.querySelectorAll('.rating-stars i').forEach(star => {
        star.addEventListener('click', function(e) {
            if (!window.isAuthenticated) {
                showLoginRequiredAlert();
                return;
            }

            e.stopPropagation();
            var container = this.closest('.rating-stars');
            var type = container.getAttribute('data-type');
            var id = container.getAttribute('data-id');
            var score = this.getAttribute('data-rating');

            Swal.fire({
                title: 'تقييمك يهمنا',
                text: "برجاء ترك تعليق مختصر حول تجربتك:",
                input: 'textarea',
                inputPlaceholder: 'اكتب تعليقك هنا...',
                showCancelButton: true,
                confirmButtonColor: '#3085d6',
                cancelButtonColor: '#d33',
                confirmButtonText: 'إرسال التقييم',
                cancelButtonText: 'إلغاء',
                inputValidator: (value) => {
                    // Comment is optional, so we return null if valid
                    return null;
                }
            }).then((result) => {
                if (result.isConfirmed) {
                    var userComment = result.value || '';
                    
                    fetch('/api/Interactive/rate', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json' },
                        body: JSON.stringify({ 
                            entityType: parseInt(type), 
                            entityId: parseInt(id), 
                            score: parseInt(score), 
                            comment: userComment 
                        })
                    })
                    .then(res => {
                        if (!res.ok) {
                            if(res.status === 401) {
                                Swal.fire('تنبيه', 'يجب تسجيل الدخول للتقييم.', 'warning');
                            }
                            throw new Error('Network response was not ok');
                        }
                        return res.json();
                    })
                    .then(data => {
                        if(document.getElementById('avgRating')) {
                            document.getElementById('avgRating').innerText = data.averageRating + ' / 5';
                        }
                        var stars = container.querySelectorAll('i');
                        stars.forEach(s => {
                            var val = parseInt(s.getAttribute('data-rating'));
                            if (val <= data.userScore) {
                                s.classList.remove('bi-star');
                                s.classList.add('bi-star-fill');
                                s.classList.add('text-warning');
                            } else {
                                s.classList.remove('bi-star-fill');
                                s.classList.add('bi-star');
                                s.classList.remove('text-warning');
                            }
                        });
                        
                        Swal.fire({
                            toast: true,
                            position: 'top-end',
                            icon: 'success',
                            title: 'تم تسجيل التقييم بنجاح',
                            showConfirmButton: false,
                            timer: 3000,
                            timerProgressBar: true
                        });
                    }).catch(err => console.error("Error", err));
                }
            });
        });
    });
});

function triggerRatingClick(score, comment) {
    const starsContainer = document.querySelector('.rating-stars');
    if (!starsContainer) return;
    
    const type = starsContainer.getAttribute('data-type');
    const id = starsContainer.getAttribute('data-id');
    
    let parsedComment = "";
    try {
        parsedComment = typeof comment === 'string' && comment.startsWith('"') ? JSON.parse(comment) : comment;
    } catch(e) {
        parsedComment = comment;
    }

    Swal.fire({
        title: 'تعديل تقييمك',
        text: "يمكنك تعديل تعليقك أدناه:",
        input: 'textarea',
        inputValue: parsedComment || '',
        inputPlaceholder: 'اكتب تعليقك هنا...',
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        confirmButtonText: 'تحديث التقييم',
        cancelButtonText: 'إلغاء',
    }).then((result) => {
        if (result.isConfirmed) {
            var userComment = result.value || '';
            
            fetch('/api/Interactive/rate', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ 
                    entityType: parseInt(type), 
                    entityId: parseInt(id), 
                    score: parseInt(score), 
                    comment: userComment 
                })
            })
            .then(res => {
                if (res.ok) {
                    Swal.fire({
                        toast: true,
                        position: 'top-end',
                        icon: 'success',
                        title: 'تم تعديل التقييم بنجاح',
                        showConfirmButton: false,
                        timer: 3000,
                        timerProgressBar: true
                    });
                    location.reload();
                } else {
                    Swal.fire('خطأ', 'فشل تحديث التقييم.', 'error');
                }
            });
        }
    });
}
