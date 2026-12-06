
undefined4 * FUN_1801ad520(longlong param_1,undefined4 *param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 **ppuVar5;
  undefined8 *puVar6;
  undefined8 *local_70;
  longlong lStack_68;
  ulonglong uStack_60;
  undefined8 *puStack_58;
  undefined8 uStack_50;
  undefined8 local_48;
  undefined4 local_40 [2];
  undefined8 *local_38;
  longlong lStack_30;
  ulonglong local_28;
  undefined8 *puStack_20;
  undefined8 local_18;
  
  puVar6 = (undefined8 *)0x0;
  if (*(char *)(param_1 + 0xc) == '\0') {
    lStack_68 = *(longlong *)(param_1 + 0x10);
    uStack_60 = *(ulonglong *)(lStack_68 + 0x18);
    puStack_58 = puVar6;
    local_70 = puVar6;
    if (uStack_60 < *(ulonglong *)(lStack_68 + 8)) {
      lVar1 = *(longlong *)(lStack_68 + 0x20);
      do {
        local_70 = *(undefined8 **)(lVar1 + uStack_60 * 8);
        if (local_70 != (undefined8 *)0x0) {
          puStack_58 = (undefined8 *)0x0;
          if (local_70 != *(undefined8 **)(lVar1 + (uStack_60 ^ 1) * 8)) break;
          if ((local_70 != (undefined8 *)0x0) &&
             (local_70 == *(undefined8 **)(lVar1 + (uStack_60 ^ 1) * 8))) {
            puStack_58 = *(undefined8 **)*local_70;
            local_70 = (undefined8 *)(*(undefined8 **)*local_70)[4];
            break;
          }
        }
        uStack_60 = uStack_60 + 1;
        puStack_58 = puVar6;
        local_70 = puVar6;
      } while (uStack_60 < *(ulonglong *)(lStack_68 + 8));
    }
    local_38 = local_70;
    lStack_30 = lStack_68;
    local_40[0] = 2;
    local_18 = 0;
    ppuVar5 = (undefined8 **)local_40;
    local_28 = uStack_60;
    puStack_20 = puStack_58;
  }
  else {
    local_70 = (undefined8 *)CONCAT44(local_70._4_4_,1);
    lStack_68 = 0;
    uStack_50 = 0;
    local_48 = *(undefined8 *)**(undefined8 **)(param_1 + 0x10);
    ppuVar5 = &local_70;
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

