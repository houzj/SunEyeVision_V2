
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bd9b0(longlong *param_1,longlong param_2)

{
  int iVar1;
  int iVar2;
  longlong lVar3;
  int iVar4;
  longlong *plVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  uint uVar8;
  ulonglong uVar9;
  undefined1 auStack_d8 [32];
  undefined1 auStack_b8 [4];
  undefined4 uStack_b4;
  longlong lStack_b0;
  longlong lStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined1 auStack_90 [16];
  undefined1 auStack_80 [56];
  ulonglong uStack_48;
  
  iVar4 = (**(code **)(*param_1 + 0x70))();
  uStack_98 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  uVar7 = 0;
  uStack_b4 = 0;
  plVar5 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,auStack_90);
  lVar3 = *plVar5;
  plVar5 = (longlong *)(**(code **)(*param_1 + 0xa8))(param_1);
  iVar1 = *(int *)(param_2 + 0x14);
  iVar2 = *(int *)(param_2 + 0x10);
  lStack_b0 = 0;
  lStack_a8 = 0;
  uStack_a0 = 0;
  (**(code **)(*plVar5 + 0x78))(plVar5,param_1,&lStack_b0);
  uVar9 = uVar7;
  if (lStack_a8 - lStack_b0 >> 3 != 0) {
    do {
      FUN_1806f2f90(*(undefined8 *)(uVar7 + lStack_b0),param_1,param_2);
      uVar8 = (int)uVar9 + 1;
      uVar7 = uVar7 + 8;
      uVar9 = (ulonglong)uVar8;
    } while ((ulonglong)(longlong)(int)uVar8 < (ulonglong)(lStack_a8 - lStack_b0 >> 3));
  }
  if (*(char *)(*(longlong *)(lVar3 + 0x20) + 0x48) == '\0') {
    uVar6 = (**(code **)(*plVar5 + 8))(plVar5,param_1);
    FUN_1806f3910(uVar6,param_2);
  }
  else {
    uVar6 = (**(code **)(*plVar5 + 8))();
    FUN_1806f3ea0(uVar6,param_2);
  }
  if (*(int *)(param_2 + 0x14) - *(int *)(param_2 + 0x10) != (iVar1 - iVar2) + iVar4) {
    auStack_b8[0] = 0;
    uVar6 = func_0x0001806e5510(auStack_80,3,&UNK_1807696d8,0x329);
    uStack_b4 = 1;
    uVar6 = FUN_1806e5700(uVar6,&UNK_180769718);
    uVar6 = FUN_1806e5700(uVar6,&UNK_180769760);
    func_0x0001806e5630(auStack_b8,uVar6);
    FUN_1806e55d0(auStack_80);
  }
  if (lStack_b0 != 0) {
    func_0x000180745cac();
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_d8);
  return;
}

