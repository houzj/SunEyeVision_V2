
undefined4 * FUN_1806feec0(longlong param_1,undefined4 *param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 **ppuVar5;
  undefined8 *puVar6;
  undefined8 *puStack_70;
  longlong lStack_68;
  ulonglong uStack_60;
  undefined8 *puStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined4 auStack_40 [2];
  undefined8 *puStack_38;
  longlong lStack_30;
  ulonglong uStack_28;
  undefined8 *puStack_20;
  undefined8 uStack_18;
  
  puVar6 = (undefined8 *)0x0;
  if (*(char *)(param_1 + 0xc) == '\0') {
    lStack_68 = *(longlong *)(param_1 + 0x10);
    uStack_60 = *(ulonglong *)(lStack_68 + 0x18);
    puStack_58 = puVar6;
    puStack_70 = puVar6;
    if (uStack_60 < *(ulonglong *)(lStack_68 + 8)) {
      lVar1 = *(longlong *)(lStack_68 + 0x20);
      do {
        puStack_70 = *(undefined8 **)(lVar1 + uStack_60 * 8);
        if (puStack_70 != (undefined8 *)0x0) {
          puStack_58 = (undefined8 *)0x0;
          if (puStack_70 != *(undefined8 **)(lVar1 + (uStack_60 ^ 1) * 8)) break;
          if ((puStack_70 != (undefined8 *)0x0) &&
             (puStack_70 == *(undefined8 **)(lVar1 + (uStack_60 ^ 1) * 8))) {
            puStack_58 = *(undefined8 **)*puStack_70;
            puStack_70 = (undefined8 *)(*(undefined8 **)*puStack_70)[4];
            break;
          }
        }
        uStack_60 = uStack_60 + 1;
        puStack_58 = puVar6;
        puStack_70 = puVar6;
      } while (uStack_60 < *(ulonglong *)(lStack_68 + 8));
    }
    puStack_38 = puStack_70;
    lStack_30 = lStack_68;
    auStack_40[0] = 2;
    uStack_18 = 0;
    ppuVar5 = (undefined8 **)auStack_40;
    uStack_28 = uStack_60;
    puStack_20 = puStack_58;
  }
  else {
    puStack_70 = (undefined8 *)CONCAT44(puStack_70._4_4_,1);
    lStack_68 = 0;
    uStack_50 = 0;
    uStack_48 = *(undefined8 *)**(undefined8 **)(param_1 + 0x10);
    ppuVar5 = &puStack_70;
  }
  puVar6 = ppuVar5[1];
  puVar2 = ppuVar5[2];
  puVar3 = ppuVar5[3];
  puVar4 = ppuVar5[4];
  *param_2 = *(undefined4 *)ppuVar5;
  *(undefined8 **)(param_2 + 10) = ppuVar5[5];
  *(undefined8 **)(param_2 + 2) = puVar6;
  *(undefined8 **)(param_2 + 4) = puVar2;
  *(undefined8 **)(param_2 + 6) = puVar3;
  *(undefined8 **)(param_2 + 8) = puVar4;
  return param_2;
}

