
undefined8 FUN_18000681c(uint *param_1,ulonglong param_2,int *param_3)

{
  uint uVar1;
  uint uVar2;
  uint uVar3;
  uint uVar4;
  uint uVar5;
  int iVar6;
  
  uVar2 = (uint)param_2;
  param_2 = param_2 & 0xffffffff;
  if (((uVar2 < 2) || (uVar4 = *param_1, 3 < uVar4)) || ((uVar4 < 2 && (0x27 < param_1[1])))) {
    return 0x10;
  }
  uVar5 = 0;
  uVar3 = 1;
  uVar4 = param_1[1] + uVar4 * 0x28;
  if (1 < uVar2) {
    param_1 = param_1 + 2;
    do {
      uVar1 = func_0x00018000680c(uVar4);
      uVar5 = uVar5 + (uint)(uVar4 == 0) + (uint)(uVar1 != (uVar1 / 7) * 7) + uVar1 / 7;
      if (uVar3 < uVar2 - 1) {
        uVar4 = *param_1;
      }
      uVar3 = uVar3 + 1;
      param_1 = param_1 + 1;
    } while (uVar3 < (uint)param_2);
    if (0x7f < uVar5) {
      if (uVar5 < 0x100) {
        iVar6 = uVar5 + 3;
      }
      else {
        if (0xffff < uVar5) {
          return 0x10;
        }
        iVar6 = uVar5 + 4;
      }
      goto code_r0x000180006901;
    }
  }
  iVar6 = uVar5 + 2;
code_r0x000180006901:
  *param_3 = iVar6;
  return 0;
}

