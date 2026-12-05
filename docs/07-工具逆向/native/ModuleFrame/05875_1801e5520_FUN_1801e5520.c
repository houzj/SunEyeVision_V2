
int FUN_1801e5520(undefined8 *param_1,longlong *param_2)

{
  undefined8 *_Memory;
  undefined8 *puVar1;
  undefined8 *_Memory_00;
  HANDLE pvVar2;
  int iVar3;
  int iVar4;
  
  iVar3 = 0;
  if (param_1 == (undefined8 *)0x0) {
    return 0x16;
  }
  if ((param_2 == (longlong *)0x0) || (*param_2 == 0)) {
    _Memory = calloc(1,0x28);
    if (_Memory == (undefined8 *)0x0) {
      iVar3 = 0xc;
    }
    else {
      _Memory[3] = 0;
      *(undefined4 *)(_Memory + 4) = 0;
      puVar1 = calloc(1,0x30);
      if (puVar1 == (undefined8 *)0x0) {
        iVar4 = 0xc;
      }
      else {
        *puVar1 = 0;
        puVar1[5] = 0;
        *(undefined4 *)(puVar1 + 1) = 0;
        puVar1[2] = 0;
        pvVar2 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
        puVar1[4] = pvVar2;
        iVar4 = iVar3;
        if (pvVar2 == (HANDLE)0x0) {
          iVar4 = 0x1c;
          free(puVar1);
          puVar1 = (undefined8 *)0x0;
        }
      }
      *_Memory = puVar1;
      if (iVar4 == 0) {
        puVar1 = _Memory + 1;
        if (puVar1 == (undefined8 *)0x0) {
          iVar4 = 0x16;
        }
        else {
          _Memory_00 = calloc(1,0x30);
          if (_Memory_00 == (undefined8 *)0x0) {
            iVar4 = 0xc;
          }
          else {
            *_Memory_00 = 0;
            _Memory_00[5] = 0;
            *(undefined4 *)(_Memory_00 + 1) = 0;
            _Memory_00[2] = 0;
            pvVar2 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
            _Memory_00[4] = pvVar2;
            iVar4 = iVar3;
            if (pvVar2 == (HANDLE)0x0) {
              iVar4 = 0x1c;
              free(_Memory_00);
              _Memory_00 = (undefined8 *)0x0;
            }
          }
          *puVar1 = _Memory_00;
          if (iVar4 == 0) {
            iVar4 = FUN_1801e3d30(_Memory + 2,0);
            if (iVar4 == 0) {
              *(undefined4 *)((longlong)_Memory + 0x24) = 0xfacade2;
              goto LAB_1801e5614;
            }
            FUN_1801e48f0(puVar1);
          }
        }
        FUN_1801e48f0(_Memory);
      }
      iVar3 = iVar4;
      free(_Memory);
      _Memory = (undefined8 *)0x0;
    }
  }
  else {
    iVar3 = 0x16;
    _Memory = (undefined8 *)0x0;
  }
LAB_1801e5614:
  *param_1 = _Memory;
  return iVar3;
}

