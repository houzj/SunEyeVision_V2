
ulonglong FUN_1806c8910(longlong param_1,longlong param_2)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  ulonglong *puVar4;
  undefined8 *puVar5;
  undefined8 uStack_48;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined1 auStack_38 [8];
  char cStack_30;
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  longlong lStack_18;
  
  uVar1 = *(undefined8 *)(param_2 + 0x50);
  uStack_40 = *(undefined4 *)(param_2 + 0x38);
  uStack_48._0_4_ = (undefined4)uVar1;
  uStack_48._4_4_ = (undefined4)((ulonglong)uVar1 >> 0x20);
  uStack_28 = (undefined4)uStack_48;
  uStack_24 = uStack_48._4_4_;
  uStack_48 = uVar1;
  uStack_20 = uStack_40;
  lStack_18 = param_2;
  uVar3 = FUN_1806c5eb0(param_1 + 0x1b8,auStack_38,0,&uStack_28,uRam000000018085cdcc);
  if (cStack_30 == '\0') {
    return uVar3 & 0xffffffffffffff00;
  }
  puVar4 = (ulonglong *)(param_1 + 0x210);
  puVar2 = *(undefined8 **)(param_1 + 0x218);
  if ((&uStack_48 < puVar2) && (puVar5 = (undefined8 *)*puVar4, puVar5 <= &uStack_48)) {
    if (puVar2 == *(undefined8 **)(param_1 + 0x220)) {
      FUN_1806e2520(puVar4,1);
    }
    puVar2 = *(undefined8 **)(param_1 + 0x218);
    puVar5 = (undefined8 *)
             (((longlong)&uStack_48 - (longlong)puVar5 & 0xfffffffffffffff0U) + *puVar4);
    if (puVar2 != (undefined8 *)0x0) {
      uVar1 = puVar5[1];
      *puVar2 = *puVar5;
      puVar2[1] = uVar1;
    }
    *(longlong *)(param_1 + 0x218) = *(longlong *)(param_1 + 0x218) + 0x10;
    return CONCAT71((int7)((ulonglong)puVar2 >> 8),1);
  }
  if (puVar2 == *(undefined8 **)(param_1 + 0x220)) {
    FUN_1806e2520(puVar4,1);
  }
  puVar2 = *(undefined8 **)(param_1 + 0x218);
  if (puVar2 != (undefined8 *)0x0) {
    *puVar2 = uStack_48;
    puVar2[1] = CONCAT44(uStack_3c,uStack_40);
  }
  *(longlong *)(param_1 + 0x218) = *(longlong *)(param_1 + 0x218) + 0x10;
  return CONCAT71((int7)((ulonglong)puVar2 >> 8),1);
}

