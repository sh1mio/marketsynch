import "./ToggleSwitch.css";

export default function ToggleSwitch({ name, label, checked = false, onChange, linkText, linkUrl }) {
    const handleToggle = (e) => {
        const newValue = e.target.checked;
        if (onChange) {
            onChange(newValue);
        }
    };

    // Разделяем текст на части для вставки ссылки
    let textParts = [];
    if (linkText && label.includes(linkText)) {
        const index = label.indexOf(linkText);
        textParts = [
            label.substring(0, index),
            label.substring(index, index + linkText.length),
            label.substring(index + linkText.length)
        ];
    } else {
        textParts = [label, "", ""];
    }

    return (
        <div className="toggle_switch_container">
            <label className="toggle_switch_label">
                <input
                    type="checkbox"
                    name={name}
                    checked={checked}
                    onChange={handleToggle}
                    className="toggle_switch_input"
                />
                <span className="toggle_switch_slider"></span>
                <span className="toggle_switch_text">
                    {textParts[0]}
                    {linkText && (
                        <a href={linkUrl || "#"} className="toggle_switch_link" onClick={(e) => e.stopPropagation()}>
                            {textParts[1]}
                        </a>
                    )}
                    {textParts[2]}
                </span>
            </label>
        </div>
    );
}

