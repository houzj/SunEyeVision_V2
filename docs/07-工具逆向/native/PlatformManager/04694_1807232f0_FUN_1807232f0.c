
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807232f0(longlong param_1,longlong *param_2,longlong param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  ulonglong uVar3;
  char cVar4;
  uint uVar5;
  longlong *plVar6;
  undefined1 *puVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined1 *puVar10;
  bool bVar11;
  undefined1 auStack_98 [32];
  longlong lStack_78;
  longlong lStack_70;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  ulonglong uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  lStack_70 = param_1;
  FUN_180577de0(&uStack_60,&UNK_1807ddeb4,1);
  uVar9 = uStack_48;
  uVar3 = uStack_50;
  plVar6 = (longlong *)(param_1 + 0x30);
  puVar10 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
  puVar7 = &uStack_60;
  if (0xf < uStack_48) {
    puVar7 = puVar10;
  }
  uVar1 = *(ulonglong *)(param_1 + 0x40);
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    plVar6 = (longlong *)*plVar6;
  }
  uVar8 = uStack_50;
  if (uVar1 < uStack_50) {
    uVar8 = uVar1;
  }
  if (uVar8 == 0) {
    uVar5 = 0;
  }
  else {
    uVar5 = func_0x00018074660a(plVar6,puVar7);
  }
  lVar2 = lStack_70;
  if (uVar5 == 0) {
    if (uVar1 < uVar3) {
      uVar5 = 0xffffffff;
    }
    else {
      uVar5 = (uint)(uVar1 != uVar3);
    }
  }
  bVar11 = uVar5 == 0;
  if (bVar11) {
    FUN_180729cb0(lStack_70 + 0x28);
    puVar10 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
    uVar9 = uStack_48;
  }
  if (0xf < uVar9) {
    func_0x000180745cac(puVar10);
  }
  if (bVar11) {
    param_3 = param_3 + 1;
  }
  cVar4 = FUN_180723730(lVar2,&lStack_78,param_3);
  if (cVar4 != '\0') {
    if (bVar11) {
      if (lStack_78 == -0x8000000000000000) {
        *param_2 = -0x8000000000000000;
        goto code_r0x00018072342d;
      }
      lStack_78 = -lStack_78;
    }
    *param_2 = lStack_78;
  }
code_r0x00018072342d:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_98);
  return;
}

