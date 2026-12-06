
void FUN_180037b80(undefined8 *param_1,void *param_2,void *param_3)

{
  void *pvVar1;
  ulonglong uVar2;
  ulonglong _Size;
  
  if (param_2 != param_3) {
    _Size = (longlong)param_3 - (longlong)param_2;
    pvVar1 = (void *)*param_1;
    uVar2 = param_1[2] - (longlong)pvVar1;
    if (uVar2 < _Size) {
      if (-(uVar2 >> 1) - 1 < uVar2) {
        uVar2 = 0;
      }
      else {
        uVar2 = uVar2 + (uVar2 >> 1);
      }
      if (uVar2 < _Size) {
        uVar2 = _Size;
      }
      if (pvVar1 != (void *)0x0) {
        operator_delete(pvVar1);
        *param_1 = 0;
        param_1[1] = 0;
        param_1[2] = 0;
      }
      FUN_180034990(param_1,uVar2);
    }
    pvVar1 = memmove((void *)*param_1,param_2,_Size);
    param_1[1] = (longlong)pvVar1 + _Size;
  }
  return;
}

