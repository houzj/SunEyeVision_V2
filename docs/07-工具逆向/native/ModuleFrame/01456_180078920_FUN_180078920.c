
void FUN_180078920(longlong *param_1)

{
  void *_Memory;
  undefined1 *puVar1;
  ulonglong uVar2;
  void *pvVar3;
  longlong lVar4;
  ulonglong _NewSize;
  
  pvVar3 = (void *)0x0;
  if (param_1[2] == 0) {
    if (*param_1 == 0) {
      puVar1 = operator_new(1);
      if (puVar1 != (undefined1 *)0x0) {
        *puVar1 = 0;
        _NewSize = param_1[5];
        *param_1 = (longlong)puVar1;
        param_1[1] = (longlong)puVar1;
        goto LAB_180078987;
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
LAB_180078987:
  lVar4 = param_1[3];
  _Memory = (void *)param_1[2];
  uVar2 = (lVar4 - (longlong)_Memory) + 0x10;
  if (_NewSize < uVar2) {
    _NewSize = uVar2;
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

