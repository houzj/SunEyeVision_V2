
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d1020(longlong *param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  uint *puVar2;
  undefined1 auStack_a8 [32];
  undefined8 uStack_88;
  undefined8 uStack_78;
  uint uStack_70;
  uint uStack_6c;
  uint uStack_68;
  uint uStack_64;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  if (*(longlong *)(param_2 + 0x28) == 0) {
    uVar1 = FUN_180718ad0();
    *(undefined8 *)(param_2 + 0x28) = uVar1;
  }
  uVar1 = *(undefined8 *)(param_3 + 0x20);
  uStack_88 = (ulonglong)uStack_88._4_4_ << 0x20;
  FUN_1806d9440(param_1,&uStack_70,uVar1,*(undefined8 *)(param_2 + 8));
  if (uStack_70 == 0) {
    if (*(char *)(*param_1 + 0x29) != '\0') {
      puVar2 = (uint *)FUN_1806d9a10(param_1,&uStack_70,uVar1,0);
      uStack_70 = *puVar2;
      uStack_6c = puVar2[1];
      uStack_68 = puVar2[2];
      uStack_64 = puVar2[3];
      if (uStack_70 != 0) goto code_r0x0001806d10dc;
    }
    uStack_88 = *(ulonglong *)(param_3 + 0x20);
    FUN_1806c8dd0(param_1,*(undefined8 *)(param_2 + 8),param_3,5);
  }
  else {
code_r0x0001806d10dc:
    if (uStack_70 == 1) {
      *(ulonglong *)(param_2 + 0x18) = CONCAT44(uStack_64,uStack_68);
    }
    else {
      uVar1 = FUN_1805fb7b0(auStack_50,&UNK_1807ec9e8,*(undefined8 *)(param_3 + 0x20));
      uStack_88 = FUN_180583260(&uStack_70,uVar1,&UNK_180766480);
      FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 8),param_3,5);
      if (0xf < uStack_58) {
        func_0x000180745cac(CONCAT44(uStack_6c,uStack_70));
      }
      uStack_58 = 0xf;
      uStack_60 = 0;
      uStack_70 = uStack_70 & 0xffffff00;
      if (0xf < uStack_38) {
        func_0x000180745cac(auStack_50[0]);
      }
    }
  }
  uVar1 = *(undefined8 *)(param_3 + 0x28);
  uStack_88 = uStack_88 & 0xffffffff00000000;
  FUN_1806d9440(param_1,&uStack_70,uVar1,*(undefined8 *)(param_2 + 8));
  if (uStack_70 == 0) {
    if (*(char *)(*param_1 + 0x29) != '\0') {
      puVar2 = (uint *)FUN_1806d9a10(param_1,&uStack_70,uVar1,0);
      uStack_70 = *puVar2;
      uStack_6c = puVar2[1];
      uStack_68 = puVar2[2];
      uStack_64 = puVar2[3];
      if (uStack_70 != 0) goto code_r0x0001806d11cf;
    }
    uStack_88 = *(ulonglong *)(param_3 + 0x28);
    FUN_1806c8dd0(param_1,*(undefined8 *)(param_2 + 8),param_3,6);
  }
  else {
code_r0x0001806d11cf:
    if (uStack_70 == 1) {
      *(ulonglong *)(param_2 + 0x20) = CONCAT44(uStack_64,uStack_68);
    }
    else {
      uVar1 = FUN_1805fb7b0(auStack_50,&UNK_1807ec9e8,*(undefined8 *)(param_3 + 0x28));
      uStack_88 = FUN_180583260(&uStack_70,uVar1,&UNK_180766480);
      FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 8),param_3,6);
      if (0xf < uStack_58) {
        func_0x000180745cac(CONCAT44(uStack_6c,uStack_70));
      }
      uStack_58 = 0xf;
      uStack_60 = 0;
      uStack_70 = uStack_70 & 0xffffff00;
      if (0xf < uStack_38) {
        func_0x000180745cac(auStack_50[0]);
      }
    }
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_a8);
  return;
}

