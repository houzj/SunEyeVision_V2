
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18071b260(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  longlong lVar6;
  uint uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [4];
  undefined4 uStack_74;
  undefined8 uStack_70;
  undefined1 auStack_68 [56];
  ulonglong uStack_30;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uVar8 = 0;
  uStack_74 = 0;
  lVar2 = *(longlong *)(*(longlong *)(param_1 + 8) + 0x40);
  uVar9 = uVar8;
  if ((lVar2 != param_1) && (uVar9 = 0, lVar2 != 0)) {
    auStack_78[0] = 0;
    uVar4 = func_0x0001806e5510(auStack_68,3,&UNK_18076f980,0x217);
    uVar9 = 1;
    uStack_74 = 1;
    uVar4 = FUN_1806e5700(uVar4,&UNK_18076fa88);
    func_0x0001806e5630(auStack_78,uVar4);
  }
  if (uVar9 != 0) {
    FUN_1806e55d0(auStack_68);
  }
  uVar4 = *(undefined8 *)(*(longlong *)(param_1 + 8) + 0x18);
  lVar2 = *(longlong *)(*(longlong *)(param_1 + 8) + 0x28);
  uVar9 = uVar8;
  uVar10 = uVar8;
  if (0 < *(int *)(lVar2 + 0x2c)) {
    do {
      lVar6 = *(longlong *)(lVar2 + 0x30) + uVar9;
      iVar1 = *(int *)(*(longlong *)(*(longlong *)(param_1 + 8) + 0x30) + uVar10);
      lVar3 = param_1;
      if (*(longlong *)(lVar6 + 0x58) != 0) {
        lVar3 = *(longlong *)(*(longlong *)(param_1 + 8) + 0x48);
      }
      if ((*(int *)(&UNK_180762cf0 + (longlong)*(int *)(lVar6 + 0x3c) * 4) == 10) &&
         (*(int *)(lVar6 + 0x40) != 3)) {
        uVar5 = FUN_18071b5b0(uVar4,*(undefined8 *)(lVar6 + 0x68));
        *(undefined8 *)(iVar1 + lVar3) = uVar5;
      }
      uVar7 = (int)uVar8 + 1;
      uVar8 = (ulonglong)uVar7;
      uVar9 = uVar9 + 0x90;
      uVar10 = uVar10 + 4;
    } while ((int)uVar7 < *(int *)(lVar2 + 0x2c));
  }
  iVar1 = *(int *)(*(longlong *)(param_1 + 8) + 0x14);
  if (iVar1 != -1) {
    *(undefined1 *)(iVar1 + param_1) = 1;
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_98);
  return;
}

