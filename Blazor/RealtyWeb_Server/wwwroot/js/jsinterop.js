/*
КОНСПЕКТ: ES-модуль для localStorage
- export function — функции модуля; загружается динамически: import("./js/jsinterop.js") в C#.
- localStorage.setItem/getItem/removeItem; значения — только строки.
- Модуль изолирован: не засоряет глобальную область видимости window.
*/
// Работа с localStorage (гл. 9, листинг 9.3). Изолированный JS-модуль.
export function set(key, value) {
    localStorage.setItem(key, value);
}

export function get(key) {
    return localStorage.getItem(key);
}

export function remove(key) {
    localStorage.removeItem(key);
}
