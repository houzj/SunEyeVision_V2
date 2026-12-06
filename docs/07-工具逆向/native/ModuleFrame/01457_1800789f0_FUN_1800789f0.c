
void FUN_1800789f0(longlong *param_1)

{
  ulonglong uVar1;
  void *_Memory;
  undefined1 *puVar2;
  void *pvVar3;
  longlong lVar4;
  ulonglong _NewSize;
  
  pvVar3 = (void *)0x0;
  if (param_1[2] == 0) {
    if (*param_1 == 0) {
      puVar2 = operator_new(1);
      if (puVar2 != (undefined1 *)0x0) {
        *puVar2 = 0;
        _NewSize = param_1[5];
        *param_1 = (longlong)puVar2;
        param_1[1] = (longlong)puVar2;
        goto LAB_180078a57;
      }
      *param_1 = 0;
      param_1[1] = 0;
    }
    _NewSize = param_1[5];
  }
  else {
    lVar4 = param_1[4] - param_1[2];
    _NewSize = lVar4 + (lVar4 + 1U >> 1);
  }
LAB_180078a57:
  _Memory = (void *)param_1[2];
  lVar4 = param_1[3];
  uVar1 = (lVar4 - (longlong)_Memory) + 1;
  if (_NewSize < uVar1) {
    _NewSize = uVar1;
  }
  if (_NewSize == 0) {
    free(_Memory);
  }
  else {
    pvVar3 = realloc(_Memory,_NewSize);
  }
  param_1[2] = (longlong)pvVar3;
  param_1[3] = (longlong)pvVar3 + (lVar4 - (longlong)_Memory);
  param_1[4] = (longlong)pvVar3 + _NewSize;
  return;
}

