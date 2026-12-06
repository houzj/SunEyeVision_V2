
undefined8 FUN_1801e8660(undefined8 *param_1,int param_2,uint param_3)

{
  uint *puVar1;
  uint *_Memory;
  undefined8 *_Memory_00;
  int *piVar2;
  HANDLE pvVar3;
  int iVar4;
  
  if (param_2 == 0) {
    if (param_3 < 0x80000000) {
      _Memory = calloc(1,0x18);
      if (_Memory == (uint *)0x0) {
        iVar4 = 0xc;
      }
      else {
        *_Memory = param_3;
        puVar1 = _Memory + 2;
        iVar4 = 0;
        if (puVar1 != (uint *)0x0) {
          _Memory_00 = calloc(1,0x30);
          if (_Memory_00 == (undefined8 *)0x0) {
            puVar1[0] = 0;
            puVar1[1] = 0;
          }
          else {
            *_Memory_00 = 0;
            _Memory_00[5] = 0;
            *(undefined4 *)(_Memory_00 + 1) = 0;
            _Memory_00[2] = 0;
            pvVar3 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
            _Memory_00[4] = pvVar3;
            if (pvVar3 == (HANDLE)0x0) {
              iVar4 = 0x1c;
              free(_Memory_00);
              _Memory_00 = (undefined8 *)0x0;
            }
            *(undefined8 **)puVar1 = _Memory_00;
            if (iVar4 == 0) {
              pvVar3 = CreateSemaphoreA((LPSECURITY_ATTRIBUTES)0x0,0,0x7fffffff,(LPCSTR)0x0);
              *(HANDLE *)(_Memory + 4) = pvVar3;
              if (pvVar3 != (HANDLE)0x0) {
                *param_1 = _Memory;
                return 0;
              }
              FUN_1801e48f0(puVar1);
            }
          }
        }
        iVar4 = 0x1c;
        free(_Memory);
      }
    }
    else {
      iVar4 = 0x16;
    }
  }
  else {
    iVar4 = 1;
  }
  piVar2 = _errno();
  *piVar2 = iVar4;
  return 0xffffffff;
}

