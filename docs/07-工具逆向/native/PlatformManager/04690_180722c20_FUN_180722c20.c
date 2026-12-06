
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180722c20(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  char cVar4;
  uint uVar5;
  undefined8 uVar6;
  longlong *plVar7;
  undefined1 *puVar8;
  ulonglong uVar9;
  undefined1 *puVar10;
  ulonglong uVar11;
  undefined1 auStack_a8 [32];
  undefined8 uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  ulonglong uStack_70;
  ulonglong uStack_68;
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  cVar4 = FUN_180722e40();
  if (cVar4 != '\0') {
    plVar1 = (longlong *)(param_1 + 0x30);
    while( true ) {
      uStack_68 = 0xf;
      uStack_70 = 0;
      uStack_80 = 0;
      FUN_180577de0(&uStack_80,&UNK_1807cfcb0,1);
      uVar11 = uStack_68;
      uVar3 = uStack_70;
      puVar10 = (undefined1 *)CONCAT71(uStack_7f,uStack_80);
      puVar8 = &uStack_80;
      if (0xf < uStack_68) {
        puVar8 = puVar10;
      }
      uVar2 = *(ulonglong *)(param_1 + 0x40);
      plVar7 = plVar1;
      if (0xf < *(ulonglong *)(param_1 + 0x48)) {
        plVar7 = (longlong *)*plVar1;
      }
      uVar9 = uStack_70;
      if (uVar2 < uStack_70) {
        uVar9 = uVar2;
      }
      if (uVar9 == 0) {
        uVar5 = 0;
      }
      else {
        uVar5 = func_0x00018074660a(plVar7,puVar8);
      }
      if (uVar5 == 0) {
        if (uVar2 < uVar3) {
          uVar5 = 0xffffffff;
        }
        else {
          uVar5 = (uint)(uVar2 != uVar3);
        }
      }
      if (uVar5 == 0) {
        FUN_180729cb0(param_1 + 0x28);
        puVar10 = (undefined1 *)CONCAT71(uStack_7f,uStack_80);
        uVar11 = uStack_68;
      }
      if (0xf < uVar11) {
        func_0x000180745cac(puVar10);
      }
      if (uVar5 != 0) goto code_r0x000180722e15;
      uStack_68 = 0xf;
      uStack_70 = 0;
      uStack_80 = 0;
      if ((*(int *)(param_1 + 0x28) != 2) &&
         (((*(char *)(param_1 + 0xf7) == '\0' && (*(char *)(param_1 + 0xf5) == '\0')) ||
          (*(int *)(param_1 + 0x28) != 3)))) break;
      if ((longlong *)&uStack_80 != plVar1) {
        FUN_180577f30(&uStack_80,plVar1,0,0xffffffffffffffff);
      }
      FUN_180729cb0(param_1 + 0x28);
      FUN_180581e20(param_2,&UNK_1807cfcb0,1);
      FUN_180581d00(param_2,&uStack_80,0);
      if (0xf < uStack_68) {
        func_0x000180745cac(CONCAT71(uStack_7f,uStack_80));
      }
    }
    uVar6 = FUN_1805fb7b0(auStack_60,&UNK_180770758,plVar1);
    FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar6);
    if (0xf < uStack_48) {
      func_0x000180745cac(auStack_60[0]);
    }
    if (0xf < uStack_68) {
      func_0x000180745cac(CONCAT71(uStack_7f,uStack_80));
    }
  }
code_r0x000180722e15:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_a8);
  return;
}

