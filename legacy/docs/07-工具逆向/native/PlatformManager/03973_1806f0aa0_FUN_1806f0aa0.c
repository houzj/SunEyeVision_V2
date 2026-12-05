
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f0aa0(int param_1,undefined8 *param_2,longlong param_3)

{
  ulonglong *puVar1;
  byte *pbVar2;
  undefined8 uVar3;
  int iVar4;
  byte *pbVar5;
  ulonglong uVar6;
  uint uVar7;
  undefined1 auStack_88 [32];
  undefined1 auStack_68 [4];
  undefined4 uStack_64;
  undefined8 uStack_60;
  undefined1 auStack_58 [56];
  ulonglong uStack_20;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_64 = 0;
  uVar7 = param_1 * 8 | 2;
  uVar6 = (ulonglong)uVar7;
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1806f8c00(param_3);
  }
  else {
    pbVar2 = *(byte **)(param_3 + 8);
    pbVar5 = pbVar2;
    while (0x7f < uVar7) {
      *pbVar5 = (byte)uVar6 | 0x80;
      uVar6 = uVar6 >> 7;
      pbVar5 = pbVar5 + 1;
      uVar7 = (uint)uVar6;
    }
    *pbVar5 = (byte)uVar6;
    iVar4 = ((int)pbVar5 + 1) - (int)pbVar2;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar4;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar4;
  }
  if (0x7fffffff < (ulonglong)param_2[2]) {
    auStack_68[0] = 0;
    uVar3 = func_0x0001806e5510(auStack_58,3,&UNK_180769490,0x1a8);
    uStack_64 = 1;
    uVar3 = FUN_1806e5700(uVar3,&UNK_1807694d8);
    func_0x0001806e5630(auStack_68,uVar3);
    FUN_1806e55d0(auStack_58);
  }
  uVar6 = param_2[2];
  uVar7 = (uint)uVar6;
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1806f8c00(param_3,uVar6 & 0xffffffff);
  }
  else {
    pbVar2 = *(byte **)(param_3 + 8);
    pbVar5 = pbVar2;
    while (0x7f < uVar7) {
      *pbVar5 = (byte)uVar6 | 0x80;
      uVar6 = uVar6 >> 7 & 0x1ffffff;
      pbVar5 = pbVar5 + 1;
      uVar7 = (uint)uVar6;
    }
    *pbVar5 = (byte)uVar6;
    iVar4 = ((int)pbVar5 - (int)pbVar2) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar4;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar4;
  }
  puVar1 = param_2 + 2;
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  if (*(char *)(param_3 + 0x19) == '\0') {
    FUN_1806f8ae0(param_3,param_2,*puVar1 & 0xffffffff);
  }
  else {
    FUN_1806f8990();
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

