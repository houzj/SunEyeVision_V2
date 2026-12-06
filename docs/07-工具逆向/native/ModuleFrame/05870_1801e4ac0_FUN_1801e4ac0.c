
undefined4 FUN_1801e4ac0(undefined8 *param_1,longlong *param_2)

{
  int iVar1;
  undefined4 uVar2;
  undefined8 *_Memory;
  void *pvVar3;
  HANDLE pvVar4;
  
  uVar2 = 0;
  if (param_1 == (undefined8 *)0x0) {
    uVar2 = 0x16;
  }
  else if (((param_2 == (longlong *)0x0) || ((int *)*param_2 == (int *)0x0)) ||
          (*(int *)*param_2 != 1)) {
    _Memory = calloc(1,0x30);
    if (_Memory == (undefined8 *)0x0) {
      uVar2 = 0xc;
    }
    else {
      *_Memory = 0;
      _Memory[5] = 0;
      if ((param_2 == (longlong *)0x0) || (*param_2 == 0)) {
        *(undefined4 *)(_Memory + 1) = 0;
      }
      else {
        iVar1 = *(int *)(*param_2 + 4);
        *(int *)(_Memory + 1) = iVar1;
        if (*(int *)(*param_2 + 8) == 1) {
          *(int *)(_Memory + 1) = -1 - iVar1;
          pvVar3 = malloc(0x20);
          _Memory[5] = pvVar3;
          *(undefined4 *)((longlong)pvVar3 + 8) = 0;
          *(undefined8 **)_Memory[5] = _Memory;
          *(undefined8 *)(_Memory[5] + 0x18) = 0;
          *(undefined8 *)(_Memory[5] + 0x10) = 0;
        }
      }
      _Memory[2] = 0;
      pvVar4 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      _Memory[4] = pvVar4;
      if (pvVar4 == (HANDLE)0x0) {
        uVar2 = 0x1c;
        free(_Memory);
        _Memory = (undefined8 *)0x0;
      }
    }
    *param_1 = _Memory;
  }
  else {
    uVar2 = 0x28;
  }
  return uVar2;
}

