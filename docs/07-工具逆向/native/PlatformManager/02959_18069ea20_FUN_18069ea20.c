
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069ea20(undefined8 param_1,longlong *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 ****ppppuVar6;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  undefined8 *puStack_90;
  undefined8 ***pppuStack_88;
  undefined8 *puStack_78;
  undefined8 uStack_70;
  undefined8 *puStack_68;
  undefined4 uStack_60;
  undefined8 uStack_58;
  undefined8 ***apppuStack_50 [2];
  longlong lStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  uStack_60 = 0;
  uStack_70 = 0;
  puStack_78 = (undefined8 *)FUN_1805a1950(&puStack_78,0,0);
  FUN_18069e570();
  FUN_18069e250(param_1,&puStack_78);
  puVar4 = puStack_78;
  FUN_18069d570(&puStack_68,*puStack_78,puStack_78,param_3);
  if (puStack_68 == puVar4) {
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      puVar5 = param_3;
      if (0xf < (ulonglong)param_3[3]) {
        puVar5 = (undefined8 *)*param_3;
      }
      uVar3 = FUN_18057a310();
      uStack_98 = 0xaa;
      puStack_90 = puVar5;
      FUN_18057a4b0(uVar3,2,&UNK_1807ea558,&UNK_1807ea620);
    }
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    FUN_180577f30(param_2,param_3,0,0xffffffffffffffff);
    puVar5 = (undefined8 *)*puVar4;
    *puVar4 = puVar4;
    puVar4[1] = puVar4;
    while (puVar5 != puVar4) {
      puVar1 = (undefined8 *)*puVar5;
      if (0xf < (ulonglong)puVar5[5]) {
        __3_YAXPEAX_Z(puVar5[2]);
      }
      puVar5[5] = 0xf;
      puVar5[4] = 0;
      *(undefined1 *)(puVar5 + 2) = 0;
      __3_YAXPEAX_Z(puVar5);
      puVar5 = puVar1;
    }
  }
  else {
    uStack_98 = 0x10;
    FUN_18069c060();
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      ppppuVar6 = apppuStack_50;
      if (0xf < uStack_38) {
        ppppuVar6 = (undefined8 ****)apppuStack_50[0];
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar3 = FUN_18057a310();
      uStack_98 = 0xaf;
      puStack_90 = param_3;
      pppuStack_88 = ppppuVar6;
      FUN_18057a4b0(uVar3,2,&UNK_1807ea528,&UNK_1807ea620);
    }
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    if (uStack_38 < 0x10) {
      if (lStack_40 != -1) {
        memmove(param_2,apppuStack_50);
      }
    }
    else {
      *param_2 = (longlong)apppuStack_50[0];
      apppuStack_50[0] = (undefined8 ****)0x0;
    }
    puVar4 = puStack_78;
    param_2[2] = lStack_40;
    param_2[3] = uStack_38;
    uStack_38 = 0xf;
    lStack_40 = 0;
    apppuStack_50[0] = (undefined8 ***)((ulonglong)apppuStack_50[0] & 0xffffffffffffff00);
    puVar5 = (undefined8 *)*puStack_78;
    *puStack_78 = puStack_78;
    puStack_78[1] = puStack_78;
    while (puVar5 != puVar4) {
      puVar1 = (undefined8 *)*puVar5;
      if (0xf < (ulonglong)puVar5[5]) {
        __3_YAXPEAX_Z(puVar5[2]);
      }
      puVar5[5] = 0xf;
      puVar5[4] = 0;
      *(undefined1 *)(puVar5 + 2) = 0;
      __3_YAXPEAX_Z(puVar5);
      puVar5 = puVar1;
    }
  }
  __3_YAXPEAX_Z(puVar4);
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_b8);
  return;
}

