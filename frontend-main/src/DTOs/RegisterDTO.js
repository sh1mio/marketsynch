export const RegisterDTO = [
    {
        name: "companyName",
        placeholder: "Название компании",
        required: true
    },
    {
        name: "inn",
        placeholder: "ИНН",
        required: true,
    },
    {
        name: "firstName",
        placeholder: "Фамилия",
        required: true
    },
    {
        name: "name",
        placeholder: "Имя",
        required: true,
    },
    {
        name: "patronymic",
        placeholder: "Отчество (если имеется)",
        required: false
    },
    {
        name: "email",
        placeholder: "E-mail",
        required: true,
        type: "email",
    },
    {
        name: "phone",
        placeholder: "Телефон",
        required: true,
        type: "tel"
    },
    {
        name: "password",
        placeholder: "Пароль",
        required: true,
        type: "password",
        minLength: 8
    },
    {
        name: "confirmPassword",
        placeholder: "Повторите пароль",
        required: true,
        type: "password",
        minLength: 8
    }
]