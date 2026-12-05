
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18064ad80(undefined8 param_1,undefined8 *param_2,longlong param_3)

{
  undefined2 *puVar1;
  undefined1 auStack_538 [32];
  undefined8 uStack_518;
  undefined *puStack_508;
  undefined8 **ppuStack_500;
  undefined8 uStack_4f8;
  undefined8 uStack_4f0;
  undefined4 uStack_4e8;
  undefined8 uStack_4e0;
  undefined2 uStack_4d8;
  undefined2 uStack_4d6;
  undefined4 uStack_4d4;
  undefined4 uStack_4d0;
  undefined4 uStack_4cc;
  undefined8 uStack_4c8;
  ulonglong uStack_4c0;
  undefined2 uStack_4b8;
  undefined6 uStack_4b6;
  undefined8 uStack_4a8;
  ulonglong uStack_4a0;
  undefined8 *puStack_498;
  undefined4 *puStack_490;
  undefined4 uStack_488;
  undefined4 uStack_484;
  undefined4 uStack_480;
  undefined4 uStack_47c;
  longlong lStack_478;
  ulonglong uStack_470;
  undefined2 *puStack_468;
  undefined8 uStack_460;
  undefined8 uStack_458;
  ulonglong uStack_450;
  undefined *puStack_448;
  undefined1 *puStack_440;
  undefined8 uStack_438;
  undefined8 uStack_430;
  undefined1 auStack_428 [1008];
  ulonglong uStack_38;
  
  uStack_4e0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_538;
  uStack_4e8 = 0;
  uStack_438 = 0;
  puStack_448 = &UNK_1807e4968;
  puStack_440 = auStack_428;
  uStack_430 = 500;
  if (param_3 == 0) {
    puStack_498 = param_2;
    if (7 < (ulonglong)param_2[3]) {
      puStack_498 = (undefined8 *)*param_2;
    }
    puStack_490 = (undefined4 *)param_2[2];
    ppuStack_500 = &puStack_498;
    uStack_4f8 = (undefined8 *)&UNK_1807e43c0;
    uStack_4f0 = (undefined4 *)0x2;
    puStack_508 = puRam0000000180858d68;
    uStack_4d8 = 0x43c0;
    uStack_4d6 = 0x807e;
    uStack_4d4 = 1;
    uStack_4d0 = 2;
    uStack_4cc = 0;
    uStack_518 = 0;
    FUN_180648c10(&uStack_4f8,&puStack_448,&uStack_4d8,&puStack_508);
  }
  else {
    uStack_4a0 = 7;
    uStack_4a8 = 0;
    uStack_4b8 = 0;
    uStack_4c0 = 7;
    uStack_4c8 = 0;
    uStack_4d8 = 0;
    puVar1 = (undefined2 *)FUN_180641040(&uStack_488);
    if (&uStack_4b8 != puVar1 + 0x10) {
      if (7 < uStack_4a0) {
        __3_YAXPEAX_Z(CONCAT62(uStack_4b6,uStack_4b8));
      }
      uStack_4a0 = 7;
      uStack_4a8 = 0;
      uStack_4b8 = 0;
      FUN_180582320(&uStack_4b8,puVar1 + 0x10);
    }
    if (&uStack_4d8 != puVar1) {
      if (7 < uStack_4c0) {
        __3_YAXPEAX_Z(CONCAT44(uStack_4d4,CONCAT22(uStack_4d6,uStack_4d8)));
      }
      uStack_4c0 = 7;
      uStack_4c8 = 0;
      uStack_4d8 = 0;
      FUN_180582320(&uStack_4d8,puVar1);
    }
    if (7 < uStack_450) {
      __3_YAXPEAX_Z(puStack_468);
    }
    uStack_450 = 7;
    uStack_458 = 0;
    puStack_468 = (undefined2 *)((ulonglong)puStack_468 & 0xffffffffffff0000);
    if (7 < uStack_470) {
      __3_YAXPEAX_Z(CONCAT44(uStack_484,uStack_488));
    }
    puVar1 = &uStack_4b8;
    if (7 < uStack_4a0) {
      puVar1 = (undefined2 *)CONCAT62(uStack_4b6,uStack_4b8);
    }
    uStack_4f8._0_4_ = SUB84(puVar1,0);
    uStack_4f8._4_4_ = (undefined4)((ulonglong)puVar1 >> 0x20);
    uStack_4f0._0_4_ = (undefined4)uStack_4a8;
    uStack_4f0._4_4_ = (undefined4)((ulonglong)uStack_4a8 >> 0x20);
    puStack_468 = &uStack_4d8;
    if (7 < uStack_4c0) {
      puStack_468 = (undefined2 *)CONCAT44(uStack_4d4,CONCAT22(uStack_4d6,uStack_4d8));
    }
    uStack_488 = (undefined4)uStack_4f8;
    uStack_484 = uStack_4f8._4_4_;
    uStack_480 = (undefined4)uStack_4f0;
    uStack_47c = uStack_4f0._4_4_;
    uStack_470 = (ulonglong)ppuStack_500;
    uStack_460 = uStack_4c8;
    uStack_4f8 = puRam0000000180858d70;
    uStack_4f0 = &uStack_488;
    puStack_498 = puRam0000000180858d70;
    puStack_508 = &UNK_1807e43b0;
    ppuStack_500 = (undefined8 **)0x7;
    uStack_518 = 0;
    puStack_490 = uStack_4f0;
    lStack_478 = param_3;
    FUN_180648c10(&uStack_4f8,&puStack_448,&puStack_508,&puStack_498);
    if (7 < uStack_4c0) {
      __3_YAXPEAX_Z(CONCAT44(uStack_4d4,CONCAT22(uStack_4d6,uStack_4d8)));
    }
    uStack_4c0 = 7;
    uStack_4c8 = 0;
    uStack_4d8 = 0;
    if (7 < uStack_4a0) {
      __3_YAXPEAX_Z(CONCAT62(uStack_4b6,uStack_4b8));
    }
  }
  FUN_18064be70(param_1,&puStack_448);
  puStack_448 = &UNK_1807e4968;
  if (puStack_440 != auStack_428) {
    __3_YAXPEAX_Z();
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_538);
  return;
}

