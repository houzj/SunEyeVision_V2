
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069cba0(undefined8 param_1,longlong *param_2,undefined4 param_3,undefined4 param_4,
                  undefined8 *param_5,char param_6)

{
  undefined8 *puVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 ****ppppuVar5;
  undefined8 *puVar6;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined8 *puStack_c0;
  undefined4 uStack_b8;
  undefined8 *puStack_b0;
  undefined8 ***pppuStack_a8;
  undefined8 *puStack_98;
  undefined8 uStack_90;
  undefined8 *puStack_88;
  undefined4 uStack_80;
  undefined8 uStack_78;
  undefined8 ***apppuStack_70 [2];
  longlong lStack_60;
  ulonglong uStack_58;
  ulonglong uStack_50;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  uStack_80 = 0;
  uStack_90 = 0;
  puStack_98 = (undefined8 *)FUN_1805a1950(&puStack_98,0,0);
  FUN_18069c620(param_1,param_3,param_4,&puStack_98);
  puVar6 = puStack_98;
  if ((param_6 == '\0') ||
     (FUN_18069d570(&puStack_88,*puStack_98,puStack_98,param_5), puStack_88 != puVar6)) {
    uStack_c8 = 0x40;
    FUN_18069c060();
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      ppppuVar5 = apppuStack_70;
      if (0xf < uStack_58) {
        ppppuVar5 = (undefined8 ****)apppuStack_70[0];
      }
      if (0xf < (ulonglong)param_5[3]) {
        param_5 = (undefined8 *)*param_5;
      }
      uVar3 = FUN_18057a310();
      puStack_c0 = (undefined8 *)CONCAT44(puStack_c0._4_4_,param_4);
      uStack_c8 = 0x198;
      uStack_b8 = param_3;
      puStack_b0 = param_5;
      pppuStack_a8 = ppppuVar5;
      FUN_18057a4b0(uVar3,2,&UNK_1807ea1e0,&UNK_1807ea0d8);
    }
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    if (uStack_58 < 0x10) {
      if (lStack_60 != -1) {
        memmove(param_2,apppuStack_70);
      }
    }
    else {
      *param_2 = (longlong)apppuStack_70[0];
      apppuStack_70[0] = (undefined8 ****)0x0;
    }
    puVar6 = puStack_98;
    param_2[2] = lStack_60;
    param_2[3] = uStack_58;
    uStack_58 = 0xf;
    lStack_60 = 0;
    apppuStack_70[0] = (undefined8 ***)((ulonglong)apppuStack_70[0] & 0xffffffffffffff00);
    puVar4 = (undefined8 *)*puStack_98;
    *puStack_98 = puStack_98;
    puStack_98[1] = puStack_98;
    while (puVar4 != puVar6) {
      puVar1 = (undefined8 *)*puVar4;
      if (0xf < (ulonglong)puVar4[5]) {
        __3_YAXPEAX_Z(puVar4[2]);
      }
      puVar4[5] = 0xf;
      puVar4[4] = 0;
      *(undefined1 *)(puVar4 + 2) = 0;
      __3_YAXPEAX_Z(puVar4);
      puVar4 = puVar1;
    }
  }
  else {
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      puVar4 = param_5;
      if (0xf < (ulonglong)param_5[3]) {
        puVar4 = (undefined8 *)*param_5;
      }
      uVar3 = FUN_18057a310();
      uStack_c8 = 0x194;
      puStack_c0 = puVar4;
      FUN_18057a4b0(uVar3,2,&UNK_1807ea0a8,&UNK_1807ea0d8);
    }
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    FUN_180577f30(param_2,param_5,0,0xffffffffffffffff);
    puVar4 = (undefined8 *)*puVar6;
    *puVar6 = puVar6;
    puVar6[1] = puVar6;
    while (puVar4 != puVar6) {
      puVar1 = (undefined8 *)*puVar4;
      if (0xf < (ulonglong)puVar4[5]) {
        __3_YAXPEAX_Z(puVar4[2]);
      }
      puVar4[5] = 0xf;
      puVar4[4] = 0;
      *(undefined1 *)(puVar4 + 2) = 0;
      __3_YAXPEAX_Z(puVar4);
      puVar4 = puVar1;
    }
  }
  __3_YAXPEAX_Z(puVar6);
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_e8);
  return;
}

