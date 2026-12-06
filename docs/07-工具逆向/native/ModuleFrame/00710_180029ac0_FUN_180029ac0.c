
void FUN_180029ac0(longlong *param_1)

{
  ulonglong *puVar1;
  int iVar2;
  byte bVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  
  FUN_180026020();
  uVar7 = 0;
  *(undefined4 *)(param_1 + 10) = 0;
  uVar4 = uVar7;
  uVar8 = uVar7;
  do {
    uVar8 = uVar8 + 1;
    bVar3 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    *(uint *)(param_1 + 10) =
         *(uint *)(param_1 + 10) | (uint)*(byte *)(param_1[2] + -1 + uVar8) << (bVar3 & 0x1f);
  } while (uVar4 < 0x20);
  param_1[0xb] = 0;
  uVar4 = uVar7;
  uVar8 = uVar7;
  do {
    uVar8 = uVar8 + 1;
    bVar3 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    param_1[0xb] = param_1[0xb] | (ulonglong)*(byte *)(param_1[2] + 3 + uVar8) << (bVar3 & 0x3f);
  } while (uVar4 < 0x20);
  param_1[0xc] = 0;
  uVar4 = uVar7;
  uVar8 = uVar7;
  do {
    uVar8 = uVar8 + 1;
    bVar3 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    param_1[0xc] = param_1[0xc] | (ulonglong)*(byte *)(param_1[2] + 7 + uVar8) << (bVar3 & 0x3f);
  } while (uVar4 < 0x20);
  *(undefined4 *)(param_1 + 0xd) = 0;
  uVar4 = uVar7;
  uVar8 = uVar7;
  do {
    uVar8 = uVar8 + 1;
    bVar3 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    *(uint *)(param_1 + 0xd) =
         *(uint *)(param_1 + 0xd) | (uint)*(byte *)(param_1[2] + 0xb + uVar8) << (bVar3 & 0x1f);
  } while (uVar4 < 0x20);
  iVar2 = ((int)param_1[0xc] - (int)param_1[0xb]) + -1;
  uVar8 = (ulonglong)(((int)(iVar2 + (iVar2 >> 0x1f & 0x1fU)) >> 5) + 1);
  param_1[0xf] = param_1[0xe];
  FUN_1800323a0(param_1 + 0xe,uVar8);
  if ((0x10 < (ulonglong)param_1[5]) && (uVar4 = uVar7, uVar8 != 0)) {
    do {
      puVar1 = (ulonglong *)(param_1[0xe] + uVar4 * 8);
      *puVar1 = 0;
      uVar5 = uVar7;
      uVar9 = uVar7;
      do {
        uVar9 = uVar9 + 1;
        uVar6 = uVar5 + 8;
        *puVar1 = *puVar1 | (ulonglong)
                            *(byte *)(param_1[2] + (longlong)((int)uVar4 * 4 + 0x10) + -1 + uVar9)
                            << ((byte)uVar5 & 0x3f);
        uVar5 = uVar6;
      } while (uVar6 < 0x20);
      uVar4 = uVar4 + 1;
    } while (uVar4 < uVar8);
  }
                    /* WARNING: Could not recover jumptable at 0x000180029c46. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

