
undefined8 FUN_180006c8c(ushort *param_1,uint param_2,int *param_3)

{
  int iVar1;
  uint uVar2;
  uint uVar3;
  uint uVar4;
  
  uVar4 = 0;
  uVar3 = 0;
  uVar2 = uVar4;
  if (param_2 != 0) {
    do {
      if (0x10ffff < *param_1) {
        return 0x10;
      }
      iVar1 = func_0x000180006c5c(*param_1);
      uVar4 = uVar4 + 1;
      param_1 = param_1 + 1;
      uVar3 = uVar2 + iVar1;
      uVar2 = uVar3;
    } while (uVar4 < param_2);
    if (0x7f < uVar3) {
      if (uVar3 < 0x100) {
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
      goto code_r0x000180006d04;
    }
  }
  iVar1 = uVar3 + 2;
code_r0x000180006d04:
  *param_3 = iVar1;
  return 0;
}

