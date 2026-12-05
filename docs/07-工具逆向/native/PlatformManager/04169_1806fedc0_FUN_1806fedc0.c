
undefined8 * FUN_1806fedc0(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 **ppuVar7;
  undefined8 *puStack_78;
  longlong lStack_70;
  ulonglong uStack_68;
  longlong lStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined4 uStack_48;
  undefined4 auStack_40 [2];
  undefined8 *puStack_38;
  longlong lStack_30;
  ulonglong uStack_28;
  longlong lStack_20;
  undefined8 uStack_18;
  
  ppuVar7 = &puStack_78;
  uStack_48 = 0;
  if (*(char *)(param_1 + 0xc) == '\0') {
    lStack_70 = *(longlong *)(param_1 + 0x10);
    lStack_60 = 0;
    puStack_78 = (undefined8 *)0x0;
    uStack_68 = *(ulonglong *)(lStack_70 + 0x18);
    if (uStack_68 < *(ulonglong *)(lStack_70 + 8)) {
      lVar1 = *(longlong *)(lStack_70 + 0x20);
      do {
        puVar2 = *(undefined8 **)(lVar1 + uStack_68 * 8);
        if (puVar2 != (undefined8 *)0x0) {
          if (puVar2 != *(undefined8 **)(lVar1 + (uStack_68 ^ 1) * 8)) {
            puStack_78 = puVar2;
            break;
          }
          if ((puVar2 != (undefined8 *)0x0) &&
             (puVar2 == *(undefined8 **)(lVar1 + (uStack_68 ^ 1) * 8))) {
            lStack_60 = *(longlong *)*puVar2;
            puStack_78 = *(undefined8 **)(*(longlong *)*puVar2 + 0x20);
            break;
          }
        }
        uStack_68 = uStack_68 + 1;
      } while (uStack_68 < *(ulonglong *)(lStack_70 + 8));
    }
    auStack_40[0] = 2;
    uStack_18 = 0;
    ppuVar7 = (undefined8 **)auStack_40;
    puStack_38 = puStack_78;
    lStack_30 = lStack_70;
    uStack_28 = uStack_68;
    lStack_20 = lStack_60;
  }
  else {
    puStack_78 = (undefined8 *)CONCAT44(puStack_78._4_4_,1);
    lStack_70 = 0;
    uStack_58 = 0;
    uStack_50 = *(undefined8 *)**(undefined8 **)(param_1 + 0x10);
  }
  uVar3 = ppuVar7[1];
  uVar4 = ppuVar7[2];
  uVar5 = ppuVar7[3];
  *param_2 = *ppuVar7;
  param_2[1] = uVar3;
  uVar3 = ppuVar7[4];
  uVar6 = ppuVar7[5];
  param_2[2] = uVar4;
  param_2[3] = uVar5;
  param_2[4] = uVar3;
  param_2[5] = uVar6;
  return param_2;
}

