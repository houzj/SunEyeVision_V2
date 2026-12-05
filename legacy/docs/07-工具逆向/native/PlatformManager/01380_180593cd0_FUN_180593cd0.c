
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180593cd0(undefined8 param_1,undefined8 *param_2)

{
  char cVar1;
  uint uVar2;
  undefined8 uVar3;
  undefined2 *puVar4;
  undefined8 *puVar5;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  undefined8 *puStack_50;
  undefined8 uStack_48;
  undefined8 *puStack_40;
  undefined2 uStack_38;
  undefined6 uStack_36;
  undefined8 uStack_28;
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  puVar5 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    puVar5 = (undefined8 *)*param_2;
  }
  puStack_40 = param_2;
  FUN_1806ab460(&uStack_38,puVar5);
  puVar4 = &uStack_38;
  if (7 < uStack_20) {
    puVar4 = (undefined2 *)CONCAT62(uStack_36,uStack_38);
  }
  uVar2 = GetFileAttributesW(puVar4);
  if ((uVar2 == 0xffffffff) || ((uVar2 & 1) == 0)) {
    if (7 < uStack_20) {
      __3_YAXPEAX_Z(CONCAT62(uStack_36,uStack_38));
    }
    uStack_38 = 0;
    uStack_28 = 0;
    uStack_20 = 7;
    if (0xf < (ulonglong)param_2[3]) {
      __3_YAXPEAX_Z(*param_2);
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      puVar5 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        puVar5 = (undefined8 *)*param_2;
      }
      uVar3 = FUN_18057a310();
      uStack_58 = 0x24a;
      puStack_50 = puVar5;
      FUN_18057a4b0(uVar3,4,&UNK_1807cbc98,&UNK_1807cbc48);
    }
    if (7 < uStack_20) {
      __3_YAXPEAX_Z(CONCAT62(uStack_36,uStack_38));
    }
    uStack_20 = 7;
    uStack_28 = 0;
    uStack_38 = 0;
    if (0xf < (ulonglong)param_2[3]) {
      __3_YAXPEAX_Z(*param_2);
    }
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_78);
  return;
}

