
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180723160(longlong param_1,undefined8 param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  char cVar3;
  uint uVar4;
  longlong *plVar5;
  undefined1 *puVar6;
  undefined *puVar7;
  undefined1 *puVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  undefined1 auStack_78 [32];
  undefined8 uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  ulonglong uStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
  FUN_180577de0(&uStack_50,&UNK_1807ecadc,1);
  uVar9 = uStack_38;
  uVar2 = uStack_40;
  plVar5 = (longlong *)(param_1 + 0x30);
  puVar8 = (undefined1 *)CONCAT71(uStack_4f,uStack_50);
  puVar6 = &uStack_50;
  if (0xf < uStack_38) {
    puVar6 = puVar8;
  }
  uVar1 = *(ulonglong *)(param_1 + 0x40);
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    plVar5 = (longlong *)*plVar5;
  }
  uVar10 = uStack_40;
  if (uVar1 < uStack_40) {
    uVar10 = uVar1;
  }
  if (uVar10 == 0) {
    uVar4 = 0;
  }
  else {
    uVar4 = func_0x00018074660a(plVar5,puVar6);
  }
  if (uVar4 == 0) {
    if (uVar1 < uVar2) {
      uVar4 = 0xffffffff;
    }
    else {
      uVar4 = (uint)(uVar1 != uVar2);
    }
  }
  if (uVar4 == 0) {
    FUN_180729cb0(param_1 + 0x28);
    puVar8 = (undefined1 *)CONCAT71(uStack_4f,uStack_50);
    uVar9 = uStack_38;
  }
  if (0xf < uVar9) {
    func_0x000180745cac(puVar8);
  }
  if (uVar4 != 0) {
    uStack_38 = 0xf;
    uStack_40 = 0;
    uStack_50 = 0;
    FUN_180577de0(&uStack_50,&UNK_180770518,1);
    cVar3 = FUN_1807201d0(param_1,&uStack_50);
    if (0xf < uStack_38) {
      func_0x000180745cac(CONCAT71(uStack_4f,uStack_50));
    }
    if (cVar3 == '\0') goto code_r0x0001807232c2;
    puVar7 = &UNK_1807657fc;
  }
  else {
    puVar7 = &UNK_1807ec9f8;
  }
  FUN_180577de0(param_2,puVar7,1);
code_r0x0001807232c2:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_78);
  return;
}

