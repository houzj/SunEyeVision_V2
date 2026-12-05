
undefined8 FUN_1800069cc(undefined1 *param_1,uint param_2,int *param_3)

{
  int iVar1;
  uint uVar2;
  uint uVar3;
  ulonglong uVar4;
  
  uVar2 = 0;
  uVar4 = (ulonglong)param_2;
  uVar3 = 0;
  if (param_2 != 0) {
    do {
      iVar1 = func_0x000180006968(*param_1);
      uVar3 = (uint)uVar4;
      if (iVar1 == -1) {
        return 0x10;
      }
      uVar2 = uVar2 + 1;
      param_1 = param_1 + 1;
    } while (uVar2 < uVar3);
  }
  if (uVar3 < 0x80) {
    iVar1 = uVar3 + 2;
  }
  else if (uVar3 < 0x100) {
    iVar1 = uVar3 + 3;
  }
  else if (uVar3 < 0x10000) {
    iVar1 = uVar3 + 4;
  }
  else {
    if (0xffffff < uVar3) {
      return 0x10;
    }
    iVar1 = uVar3 + 5;
  }
  *param_3 = iVar1;
  return 0;
}

