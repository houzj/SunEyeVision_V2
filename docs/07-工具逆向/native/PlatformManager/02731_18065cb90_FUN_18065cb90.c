
void FUN_18065cb90(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 uStackX_8;
  undefined1 auStack_40 [16];
  undefined8 *puStack_30;
  undefined8 *puStack_28;
  undefined8 uStack_20;
  
  puStack_30 = (undefined8 *)0x0;
  puStack_28 = (undefined8 *)0x0;
  uStack_20 = 0;
  uStackX_8 = param_1;
  FUN_18058cf50(param_2,&UNK_1807db468,&puStack_30);
  puVar2 = puStack_28;
  puVar1 = puStack_30;
  for (puVar5 = puStack_30; puVar5 != puVar2; puVar5 = puVar5 + 4) {
    puVar4 = puVar5;
    if (0xf < (ulonglong)puVar5[3]) {
      puVar4 = (undefined8 *)*puVar5;
    }
    uVar3 = atoi(puVar4);
    uStackX_8 = CONCAT44(uStackX_8._4_4_,uVar3);
    FUN_1805b34b0(param_3,auStack_40,0,&uStackX_8,uRam0000000180879350);
  }
  puVar5 = puVar1;
  if (puVar1 != (undefined8 *)0x0) {
    for (; puVar5 != puVar2; puVar5 = puVar5 + 4) {
      if (0xf < (ulonglong)puVar5[3]) {
        __3_YAXPEAX_Z(*puVar5);
      }
      puVar5[3] = 0xf;
      puVar5[2] = 0;
      *(undefined1 *)puVar5 = 0;
    }
    __3_YAXPEAX_Z(puVar1);
  }
  return;
}

