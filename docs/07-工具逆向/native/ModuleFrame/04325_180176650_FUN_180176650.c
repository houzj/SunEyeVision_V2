
ulonglong FUN_180176650(longlong param_1,longlong param_2)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  ulonglong *puVar4;
  undefined8 *puVar5;
  undefined8 local_48;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined1 local_38 [8];
  char local_30;
  undefined4 local_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  longlong local_18;
  
  uVar1 = *(undefined8 *)(param_2 + 0x50);
  uStack_40 = *(undefined4 *)(param_2 + 0x38);
  local_48._0_4_ = (undefined4)uVar1;
  local_48._4_4_ = (undefined4)((ulonglong)uVar1 >> 0x20);
  local_28 = (undefined4)local_48;
  uStack_24 = local_48._4_4_;
  local_48 = uVar1;
  uStack_20 = uStack_40;
  local_18 = param_2;
  uVar3 = FUN_180174120(param_1 + 0x1b8,local_38,0,&local_28,DAT_1802b1584);
  if (local_30 == '\0') {
    return uVar3 & 0xffffffffffffff00;
  }
  puVar4 = (ulonglong *)(param_1 + 0x210);
  puVar2 = *(undefined8 **)(param_1 + 0x218);
  if ((&local_48 < puVar2) && (puVar5 = (undefined8 *)*puVar4, puVar5 <= &local_48)) {
    if (puVar2 == *(undefined8 **)(param_1 + 0x220)) {
      FUN_18018fe20(puVar4,1);
    }
    puVar2 = *(undefined8 **)(param_1 + 0x218);
    puVar5 = (undefined8 *)
             (((longlong)&local_48 - (longlong)puVar5 & 0xfffffffffffffff0U) + *puVar4);
    if (puVar2 != (undefined8 *)0x0) {
      uVar1 = puVar5[1];
      *puVar2 = *puVar5;
      puVar2[1] = uVar1;
    }
    *(longlong *)(param_1 + 0x218) = *(longlong *)(param_1 + 0x218) + 0x10;
    return CONCAT71((int7)((ulonglong)puVar2 >> 8),1);
  }
  if (puVar2 == *(undefined8 **)(param_1 + 0x220)) {
    FUN_18018fe20(puVar4,1);
  }
  puVar2 = *(undefined8 **)(param_1 + 0x218);
  if (puVar2 != (undefined8 *)0x0) {
    *puVar2 = local_48;
    puVar2[1] = CONCAT44(uStack_3c,uStack_40);
  }
  *(longlong *)(param_1 + 0x218) = *(longlong *)(param_1 + 0x218) + 0x10;
  return CONCAT71((int7)((ulonglong)puVar2 >> 8),1);
}

