
undefined8 FUN_180010288(int *param_1,int param_2,int *param_3)

{
  byte bVar1;
  undefined8 uVar2;
  uint uVar3;
  uint *puVar4;
  int iVar5;
  uint uVar6;
  
  if ((param_1 != param_3) && (uVar2 = FUN_18000dce4(param_1,param_3), (int)uVar2 != 0)) {
    return uVar2;
  }
  if ((param_3[1] < param_2 / 0x1c + 1 + *param_3) &&
     (uVar2 = FUN_18000f0e4(param_3), (int)uVar2 != 0)) {
    return uVar2;
  }
  if ((0x1b < param_2) && (uVar2 = FUN_18000fcd8(param_3,param_2 / 0x1c), (int)uVar2 != 0)) {
    return uVar2;
  }
  if (param_2 % 0x1c != 0) {
    puVar4 = *(uint **)(param_3 + 4);
    iVar5 = 0;
    bVar1 = (byte)(param_2 % 0x1c);
    uVar6 = 0;
    if (0 < *param_3) {
      do {
        iVar5 = iVar5 + 1;
        uVar3 = *puVar4 >> (0x1c - bVar1 & 0x1f) & (1 << (bVar1 & 0x1f)) - 1U;
        *puVar4 = (*puVar4 << (bVar1 & 0x1f) | uVar6) & 0xfffffff;
        puVar4 = puVar4 + 1;
        uVar6 = uVar3;
      } while (iVar5 < *param_3);
      if (uVar3 != 0) {
        *(uint *)(*(longlong *)(param_3 + 4) + (longlong)*param_3 * 4) = uVar3;
        *param_3 = *param_3 + 1;
      }
    }
  }
  func_0x00018000db28(param_3);
  return 0;
}

