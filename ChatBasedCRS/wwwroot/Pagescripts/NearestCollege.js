document.getElementById("btnFindNearest")
    .addEventListener("click", async () => {

        const locRes = await fetch("/User/Admission/GetUserLocation");
        const location = await locRes.json();

        fetchNearestColleges(location.latitude, location.longitude);
    });


async function fetchNearestColleges(lat, lng) {
    const res = await fetch(
        `/User/Admission/GetNearestColleges?lat=${lat}&lng=${lng}`
    );

    const colleges = await res.json();
    renderColleges(colleges);
}

function renderColleges(colleges) {
    const container = document.getElementById("nearestCollegeResult");
    container.innerHTML = "";

    if (colleges.length === 0) {
        container.innerHTML = "<p>No colleges found nearby.</p>";
        return;
    }

    colleges.forEach(c => {
        container.innerHTML += `
            <div class="col-md-6 col-lg-4">
                <div class="card h-100 shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title">${c.name}</h5>
                        <p class="card-text">
                            Distance: <strong>${c.distanceKm} km</strong>
                        </p>
                        <a href="${c.mapUrl}" target="_blank"
                           class="btn btn-outline-primary btn-sm">
                           Get Directions
                        </a>
                    </div>
                </div>
            </div>
        `;
    });
}
