
undefined8 FUN_18003d700(wchar_t *param_1)

{
  errno_t eVar1;
  wchar_t *_Filename;
  
  _Filename = param_1;
  if (7 < *(ulonglong *)(param_1 + 0xc)) {
    _Filename = *(wchar_t **)param_1;
  }
  eVar1 = _waccess_s(_Filename,0);
  if (eVar1 != -1) {
    if (7 < *(ulonglong *)(param_1 + 0xc)) {
      operator_delete(*(void **)param_1);
    }
    param_1[0xc] = L'\a';
    param_1[0xd] = L'\0';
    param_1[0xe] = L'\0';
    param_1[0xf] = L'\0';
    param_1[8] = L'\0';
    param_1[9] = L'\0';
    param_1[10] = L'\0';
    param_1[0xb] = L'\0';
    *param_1 = L'\0';
    return 1;
  }
  if (7 < *(ulonglong *)(param_1 + 0xc)) {
    operator_delete(*(void **)param_1);
  }
  param_1[0xc] = L'\a';
  param_1[0xd] = L'\0';
  param_1[0xe] = L'\0';
  param_1[0xf] = L'\0';
  param_1[8] = L'\0';
  param_1[9] = L'\0';
  param_1[10] = L'\0';
  param_1[0xb] = L'\0';
  *param_1 = L'\0';
  return 0;
}

