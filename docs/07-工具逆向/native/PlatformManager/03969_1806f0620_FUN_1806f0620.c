
void FUN_1806f0620(int param_1,longlong *param_2,longlong param_3)

{
  byte *pbVar1;
  longlong lVar2;
  byte *pbVar3;
  int iVar4;
  byte bVar5;
  uint uVar6;
  uint uVar8;
  ulonglong uVar7;
  
  uVar6 = param_1 * 8 | 2;
  uVar7 = (ulonglong)uVar6;
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1806f8c00(param_3);
  }
  else {
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar3 = pbVar1;
    while (bVar5 = (byte)uVar7, 0x7f < uVar6) {
      uVar7 = uVar7 >> 7;
      *pbVar3 = bVar5 | 0x80;
      pbVar3 = pbVar3 + 1;
      uVar6 = (uint)uVar7;
    }
    *pbVar3 = bVar5;
    iVar4 = ((int)pbVar3 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar4;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar4;
  }
  uVar6 = (**(code **)(*param_2 + 0x70))(param_2);
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1806f8c00(param_3,uVar6);
  }
  else {
    pbVar1 = *(byte **)(param_3 + 8);
    uVar7 = (ulonglong)uVar6;
    pbVar3 = pbVar1;
    uVar8 = uVar6;
    while (bVar5 = (byte)uVar7, 0x7f < uVar8) {
      uVar7 = uVar7 >> 7;
      *pbVar3 = bVar5 | 0x80;
      pbVar3 = pbVar3 + 1;
      uVar8 = (uint)uVar7;
    }
    *pbVar3 = bVar5;
    iVar4 = ((int)pbVar3 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar4;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar4;
  }
  if ((int)uVar6 <= *(int *)(param_3 + 0x10)) {
    lVar2 = *(longlong *)(param_3 + 8);
    *(uint *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - uVar6;
    *(longlong *)(param_3 + 8) = lVar2 + (int)uVar6;
    if (lVar2 != 0) {
      if (*(char *)(param_3 + 0x1a) != '\0') {
                    /* WARNING: Could not recover jumptable at 0x0001806f072b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        (**(code **)(*param_2 + 0x78))(param_2,*(undefined1 *)(param_3 + 0x1b));
        return;
      }
                    /* WARNING: Could not recover jumptable at 0x0001806f0743. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)(*param_2 + 0x78))(param_2,uRam000000018085ce74);
      return;
    }
  }
                    /* WARNING: Could not recover jumptable at 0x0001806f0757. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_2 + 0x60))(param_2,param_3);
  return;
}

