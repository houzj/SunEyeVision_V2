
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063bc40(longlong *param_1,undefined8 *param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  undefined2 *puVar6;
  undefined8 ***pppuVar7;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined8 *puStack_c0;
  undefined8 *puStack_b8;
  undefined8 uStack_a8;
  undefined2 uStack_a0;
  undefined6 uStack_9e;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined8 **appuStack_60 [3];
  ulonglong uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_a8 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  FUN_18063bf20();
  uVar3 = FUN_1805820d0(param_2,&UNK_1807d56fc,0,4);
  FUN_1805815f0(param_2,appuStack_60,0,uVar3);
  uStack_88 = 7;
  uStack_90 = 0;
  uStack_a0 = 0;
  pppuVar7 = appuStack_60;
  if (0xf < uStack_48) {
    pppuVar7 = (undefined8 ***)appuStack_60[0];
  }
  puVar4 = (undefined8 *)FUN_1806ab460(&uStack_80,pppuVar7);
  if (7 < (ulonglong)puVar4[3]) {
    puVar4 = (undefined8 *)*puVar4;
  }
  if (puVar4 == (undefined8 *)0x0) {
    iVar2 = -0x1fffffff;
  }
  else {
    iVar2 = FUN_18058f000(puVar4,&uStack_a0);
  }
  if (7 < uStack_68) {
    __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
  }
  if (iVar2 == 0) {
    FUN_180582390(&uStack_a0,&UNK_1807e3b48,4);
    puVar6 = &uStack_a0;
    if (7 < uStack_88) {
      puVar6 = (undefined2 *)CONCAT62(uStack_9e,uStack_a0);
    }
    lVar5 = LoadLibraryW(puVar6);
    *param_1 = lVar5;
    if (lVar5 == 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        puVar4 = (undefined8 *)FUN_18063bb80(auStack_40);
        puVar6 = &uStack_a0;
        if (7 < uStack_88) {
          puVar6 = (undefined2 *)CONCAT62(uStack_9e,uStack_a0);
        }
        puStack_c0 = (undefined8 *)FUN_1806ab720(&uStack_80,puVar6);
        if (0xf < (ulonglong)puVar4[3]) {
          puVar4 = (undefined8 *)*puVar4;
        }
        if (0xf < (ulonglong)puStack_c0[3]) {
          puStack_c0 = (undefined8 *)*puStack_c0;
        }
        uVar3 = FUN_18057a310();
        uStack_c8 = 0x21;
        puStack_b8 = puVar4;
        FUN_18057a4b0(uVar3,4,&UNK_1807e3b58,&UNK_1807e3b08);
        if (0xf < uStack_68) {
          __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
        }
        uStack_68 = 0xf;
        uStack_70 = 0;
        uStack_80 = 0;
        if (0xf < uStack_28) {
          __3_YAXPEAX_Z(auStack_40[0]);
        }
      }
    }
    else {
      cVar1 = FUN_18057a5b0(2);
      if (cVar1 != '\0') {
        puVar6 = &uStack_a0;
        if (7 < uStack_88) {
          puVar6 = (undefined2 *)CONCAT62(uStack_9e,uStack_a0);
        }
        puStack_c0 = (undefined8 *)FUN_1806ab720(auStack_40,puVar6);
        if (0xf < (ulonglong)puStack_c0[3]) {
          puStack_c0 = (undefined8 *)*puStack_c0;
        }
        uVar3 = FUN_18057a310();
        uStack_c8 = 0x26;
        FUN_18057a4b0(uVar3,2,&UNK_1807e3a90,&UNK_1807e3b08);
        if (0xf < uStack_28) {
          __3_YAXPEAX_Z(auStack_40[0]);
        }
      }
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar3 = FUN_18057a310();
      uStack_c8 = 0x1a;
      puStack_c0 = param_2;
      FUN_18057a4b0(uVar3,4,&UNK_1807e3b20,&UNK_1807e3b08);
    }
  }
  if (7 < uStack_88) {
    __3_YAXPEAX_Z(CONCAT62(uStack_9e,uStack_a0));
  }
  uStack_88 = 7;
  uStack_90 = 0;
  uStack_a0 = 0;
  if (0xf < uStack_48) {
    __3_YAXPEAX_Z(appuStack_60[0]);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_e8);
  return;
}

