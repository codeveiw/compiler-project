// ========================================
// Configuration
// ========================================



const API_URL = window.location.origin + '/api/compiler';

// ========================================
// Global State
// ========================================
let compilationResults = null;

// ========================================
// Main Compile Function
// ========================================



// ========================================
// Light Code Validation (Flexible)
// ========================================
// ========================================
// Light Code Validation (Flexible + No Arabic Mixed)
// ========================================
function isProbablyCode(text) {
    const code = text.trim();

    if (code.length < 3)
        return false;

    const hasArabic = /[\u0600-\u06FF]/.test(code);
    const hasEnglish = /[a-zA-Z]/.test(code);

    // ❌ Arabic + English mixed
    if (hasArabic && hasEnglish)
        return false;

    // ❌ Arabic only
    if (hasArabic && !hasEnglish)
        return false;

    // Contains programming keywords
    if (/(int|float|string|bool|return|if|else|while|for)/.test(code))
        return true;

    // Contains equal (=)
    if (code.includes("="))
        return true;

    // Contains ; or braces
    if (/[;{}()]/.test(code))
        return true;

    // Contains operations
    if (/[+\-*\/]/.test(code))
        return true;

    // Pure English sentence (not code)
    if (/^[a-zA-Z\s]+$/.test(code))
        return false;

    return true;
}


async function compile() {
    const sourceCode = document.getElementById('sourceCode').value.trim();
    const compileBtn = document.getElementById('compileBtn');
    const statusMessage = document.getElementById('statusMessage');
    
    // Validate input
    if (!sourceCode) {
        showStatus('error','❌ Please enter code to analyze');
        return;
    }
    
if (!isProbablyCode(sourceCode)) {
    showStatus('error', '⚠️ Invalid input: Please enter valid code (no Arabic allowed).');
    return;
}
    // Disable button and show loading
    compileBtn.disabled = true;
    compileBtn.querySelector('.btn-text').textContent = 'Analyzing...';
    compileBtn.querySelector('.btn-icon').textContent = '⏳';
    showStatus('loading', '⏳Analyzing the code...');
    
    try {
        // Make API request
        const response = await fetch(`${API_URL}/compile`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Accept': 'application/json'
            },
            body: JSON.stringify({ sourceCode: sourceCode })
        });
        
        if (!response.ok) {
            throw new Error(`HTTP Error: ${response.status}`);
        }
        
        const data = await response.json();
        compilationResults = data;
        
        // Display all results
        displayTokens(data.tokens);
        displayParseTree(data.parseTree);
        displaySemantic(data.symbolTable, data.semanticErrors);
        displayIntermediateCode(data.intermediateCode);
        displayOptimization(data.optimizedCode, data.optimizationLog);
        displayTargetCode(data.targetCode);
        
        // Auto-switch to first tab
        showTab('tokens');
        
        // Show success message
        showStatus('success', '✅ Analysis completed successfully!');
        
    } catch (error) {
        console.error('Compilation Error:', error);
        showStatus('error', `❌ Error connecting to the server: ${error.message}`);
        displayError(error);
    } finally {
        // Re-enable button
        compileBtn.disabled = false;
        compileBtn.querySelector('.btn-text').textContent = 'Code Analysis';
        compileBtn.querySelector('.btn-icon').textContent = '🚀';
    }
}

// ========================================
// Display Functions
// ========================================

// Display Tokens (Lexical Analysis)


function displayTokens(tokens) {
    const container = document.getElementById('tokens');

    if (!tokens || tokens.length === 0) {
        container.innerHTML = `
            <div class="empty-state">
                <span class="empty-icon">📝</span>
                <p>لا توجد Tokens</p>
            </div>`;
        return;
    }

    let html = `
        <table class="table table-bordered table-striped text-center align-middle mt-4">
            <thead class="table-dark">
                <tr>
                    <th>#</th>
                    <th>Type</th>
                    <th>Value</th>
                    <th>Line</th>
                    <th>Column</th>
                </tr>
            </thead>
            <tbody>
    `;

    tokens.forEach((token, index) => {
        html += `
            <tr style="animation-delay: ${index * 0.03}s" class="fade-in-row">
                <td>${index + 1}</td>
                <td><strong>${token.type}</strong></td>
                <td style="font-family: 'Courier New';">${escapeHtml(token.value)}</td>
                <td>${token.line}</td>
                <td>${token.column}</td>
            </tr>
        `;
    });

    html += `
            </tbody>
        </table>
    `;

    container.innerHTML = html;
}




// Display Parse Tree (Syntax Analysis)
function displayParseTree(tree) {
    const container = document.getElementById('parseTree');

    if (!tree) {
        container.innerHTML = `
            <div class="empty-state ps-3">
                <span class="empty-icon">🌳</span>
                <p>لا يوجد Parse Tree</p>
            </div>`;
        return;
    }

    container.innerHTML = buildTreeView(tree);
}



function buildTreeView(node) {
    // Primitive values (string, number, boolean, null)
    if (typeof node !== "object" || node === null) {
        return `<li class="tree-leaf">${escapeHtml(node)}</li>`;
    }

    // If node is an array
    if (Array.isArray(node)) {
        let html = `<ul>`;
        node.forEach((item, index) => {
            html += `
                <li>
                    <strong>[${index}]</strong>
                    ${buildTreeView(item)}
                </li>`;
        });
        html += `</ul>`;
        return html;
    }

    // If node is an object
    let html = `<ul>`;
    for (const key in node) {
        html += `
            <li>
                <strong>${key}</strong>
                ${buildTreeView(node[key])}
            </li>`;
    }
    html += `</ul>`;
    return html;
}


// Display Semantic Analysis





function displaySemantic(symbolTable, errors) {
    const container = document.getElementById('semantic');
    let html = "";

    // ---------------------------
    // SYMBOL TABLE HEADER
    // ---------------------------
    html += `
        <div class="d-flex align-items-center mb-3">
            <i class="fa-solid fa-table-list me-2 text-primary fs-4"></i>
            <h4 class="fw-bold m-0">Symbol Table</h4>
        </div>
    `;

    // ---------------------------
    // SYMBOL TABLE CONTENT
    // ---------------------------
    if (symbolTable && Object.keys(symbolTable).length > 0) {

        html += `
            <div class="table-responsive">
            <table class="table table-hover table-bordered align-middle text-center shadow-sm">
                <thead class="bg-dark text-white">
                    <tr>
                        <th>#</th>
                        <th>Identifier</th>
                        <th>Type</th>
                        <th>Initialized</th>
                    </tr>
                </thead>
                <tbody>
        `;

        let index = 1;
        for (const [name, entry] of Object.entries(symbolTable)) {

            const typeColor =
                entry.dataType === "int" ? "text-primary" :
                entry.dataType === "float" ? "text-info" :
                entry.dataType === "string" ? "text-warning" :
                entry.dataType === "bool" ? "text-success" :
                "text-light";

            html += `
                <tr class="semantic-row">
                    <td class="fw-bold">${index++}</td>
                    <td class="fw-bold text-danger">${escapeHtml(name)}</td>
                    <td class="fw-bold ${typeColor}">${entry.dataType}</td>
                    <td>
                        ${entry.isInitialized
                            ? `<span class="text-success fw-bold"><i class="fa-solid fa-check"></i> Yes</span>`
                            : `<span class="text-warning fw-bold"><i class="fa-solid fa-xmark"></i> No</span>`
                         }
                    </td>
                </tr>
            `;
        }

        html += `
                </tbody>
            </table>
            </div>
        `;

    } else {
        html += `
            <div class="alert alert-secondary text-center shadow-sm">
                No symbols declared
            </div>`;
    }

    // ---------------------------
    // SEMANTIC ERRORS
    // ---------------------------
    html += `
        <div class="d-flex align-items-center mt-4 mb-2">
            <i class="fa-solid fa-bug text-danger fs-4 me-2"></i>
            <h4 class="fw-bold text-danger m-0">Semantic Errors</h4>
        </div>
    `;

    if (errors && errors.length > 0) {
        errors.forEach(err => {
            html += `
                <div class="alert alert-danger shadow-sm">
                    <i class="fa-solid fa-triangle-exclamation me-2"></i>
                    ${escapeHtml(err)}
                </div>
            `;
        });
    } else {
        html += `
            <div class="alert alert-success shadow-sm">
                <i class="fa-solid fa-circle-check me-2"></i>
                No semantic errors found!
            </div>`;
    }

    container.innerHTML = html;
}

// Display Intermediate Code


function displayIntermediateCode(code) {
    const container = document.getElementById('intermediate');

    if (!code || code.length === 0) {
        container.innerHTML = `
            <div class="empty-state">
                <span class="empty-icon">⚙️</span>
                <p>لا يوجد Intermediate Code</p>
            </div>`;
        return;
    }

    let html = `
        <div class="ic-card">
            <div class="ic-header ps-3">
                <i class="fa-solid fa-code"></i>
                Three Address Code (TAC)
            </div>
            <div class="ic-body">
                <ol class="ic-list">
    `;

    code.forEach(line => {
        html += `
            <li class="ic-line">
                <code>${escapeHtml(line)}</code>
            </li>
        `;
    });

    html += `
                </ol>
            </div>
        </div>
    `;

    container.innerHTML = html;
}

// Display Optimization


function displayOptimization(code, log) {
    const container = document.getElementById('optimization');
    let html = "";


   
    html += `
        <div class="opt-card">
            <div class="opt-header ps-3">
                <i class="fa-solid fa-wand-magic-sparkles"></i>
                Optimized Intermediate Code
            </div>
            <div class="opt-body">
    `;

    if (code && code.length > 0) {
        html += `<ol class="opt-list">`;
        code.forEach(line => {
            html += `
                <li class="opt-line">
                    <code>${escapeHtml(line)}</code>
                </li>
            `;
        });
        html += `</ol>`;
    } else {
        html += `
            <div class="alert alert-secondary text-center mt-2">
                No optimized code found
            </div>
        `;
    }

    html += `</div></div>`; 


 
    html += `
        <div class="opt-card mt-4">
            <div class="opt-header success-header ps-3">
                <i class="fa-solid fa-list-check"></i>
                Optimizations Applied
            </div>
            <div class="opt-body">
    `;

    if (log && log.length > 0) {
        log.forEach(entry => {
            html += `
                <div class="opt-log-item">
                    <i class="fa-solid fa-check text-success"></i>
                    <span>${escapeHtml(entry)}</span>
                </div>
            `;
        });
    } else {
        html += `
            <div class="alert alert-warning">
                ℹ️ No optimizations were applied.
            </div>
        `;
    }

    html += `
            </div>
        </div>
    `;

    container.innerHTML = html;
}



// Display Target Code
function displayTargetCode(code) {
    const container = document.getElementById('target');
    
    if (!code || code.length === 0) {
        container.innerHTML = '<div class="empty-state"><span class="empty-icon">💻</span><p>لا يوجد Target Code</p></div>';
        return;
    }
    
    let html = '';
    html += '<pre style="direction: ltr; background: #1e1e1e; color: #d4d4d4; padding: 25px;">';
    html += code.join('\n');
    html += '</pre>';
    
    container.innerHTML = html;
}

// Display Error
function displayError(error) {
    const errorHtml = `
        <div class="empty-state">
            <span class="empty-icon" style="color: #f44336;">❌</span>
            <p style="color: #f44336; font-weight: bold;">An error occurred during the analysis.</p>
            <p style="color: #999; margin-top: 10px;">${escapeHtml(error.message)}</p>
            <p style="color: #999; margin-top: 10px; font-size: 0.9rem;">Make sure the server is running at: ${API_URL}</p>
        </div>
    `;
    
    // Show error in all tabs
    document.getElementById('tokens').innerHTML = errorHtml;
    document.getElementById('parseTree').innerHTML = errorHtml;
    document.getElementById('semantic').innerHTML = errorHtml;
    document.getElementById('intermediate').innerHTML = errorHtml;
    document.getElementById('optimization').innerHTML = errorHtml;
    document.getElementById('target').innerHTML = errorHtml;
}

// ========================================
// Tab Management
// ========================================
function showTab(tabName) {
    // Hide all tab contents
    document.querySelectorAll('.tab-content').forEach(content => {
        content.classList.remove('active');
    });
    
    // Remove active class from all buttons
    document.querySelectorAll('.tab-btn').forEach(btn => {
        btn.classList.remove('active');
    });
    
    // Show selected tab content
    const selectedTab = document.getElementById(tabName);
    if (selectedTab) {
        selectedTab.classList.add('active');
    }
    
    // Add active class to clicked button
    const clickedButton = document.querySelector(`[data-tab="${tabName}"]`);
    if (clickedButton) {
        clickedButton.classList.add('active');
    }
}

// ========================================
// Status Message Management
// ========================================
function showStatus(type, message) {
    const statusMessage = document.getElementById('statusMessage');
    
    // Remove all existing classes
    statusMessage.className = 'status-message';
    
    // Add appropriate class and show
    statusMessage.classList.add(type, 'show');
    statusMessage.textContent = message;
    
    // Auto-hide after 5 seconds (except for loading)
    if (type !== 'loading') {
        setTimeout(() => {
            statusMessage.classList.remove('show');
        }, 5000);
    }
}

// ========================================
// Utility Functions
// ========================================

// Escape HTML to prevent XSS
function escapeHtml(text) {
    const map = {
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#039;'
    };
    return text.toString().replace(/[&<>"']/g, m => map[m]);
}

// ========================================
// Keyboard Shortcuts
// ========================================
document.addEventListener('keydown', (event) => {
    // Ctrl/Cmd + Enter to compile
    if ((event.ctrlKey || event.metaKey) && event.key === 'Enter') {
        event.preventDefault();
        compile();
    }
});

// ========================================
// Initialize on Page Load
// ========================================
document.addEventListener('DOMContentLoaded', () => {
    console.log('✅ Compiler Analyzer Frontend Loaded');
    console.log('📡 API URL:', API_URL);
    console.log('⌨️ Shortcut: Ctrl/Cmd + Enter to compile');
    
    // Test API connection
    testApiConnection();
});

// Test API Connection
async function testApiConnection() {
    try {
        const response = await fetch(`${API_URL}/health`);
        if (response.ok) {
            console.log('✅ API Connection Successful');
        } else {
            console.warn('⚠️ API returned non-OK status:', response.status);
        }
    } catch (error) {
        console.error('❌ Cannot connect to API:', error.message);
        console.log('💡 Make sure the backend server is running on:', API_URL);
    }
}





