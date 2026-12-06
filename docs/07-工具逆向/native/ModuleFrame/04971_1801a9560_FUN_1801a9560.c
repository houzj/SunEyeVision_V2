
longlong * FUN_1801a9560(longlong param_1,longlong *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong *plVar2;
  ulonglong uVar3;
  char cVar4;
  longlong lVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  ulonglong in_stack_ffffffffffffff98;
  longlong local_60;
  longlong lStack_58;
  ulonglong local_50;
  undefined8 *puStack_48;
  
  lVar5 = FUN_1801a8c00(param_1,param_3,param_3,param_4,
                        in_stack_ffffffffffffff98 & 0xffffffff00000000);
  lVar1 = *(longlong *)(param_1 + 0x20);
  uVar7 = *(longlong *)(param_1 + 0x10) + lVar5 & *(longlong *)(param_1 + 8) - 1U;
  local_60 = *(longlong *)(lVar1 + uVar7 * 8);
  if (local_60 != 0) {
    if (local_60 == *(longlong *)(lVar1 + (uVar7 ^ 1) * 8)) {
      if ((local_60 != 0) && (local_60 == *(longlong *)(lVar1 + (uVar7 ^ 1) * 8))) {
        uVar7 = uVar7 & 0xfffffffffffffffe;
        plVar2 = *(longlong **)(lVar1 + uVar7 * 8);
        puVar8 = (undefined8 *)((undefined8 *)*plVar2)[1];
        cVar4 = *(char *)((longlong)puVar8 + 0x19);
        puStack_48 = (undefined8 *)*plVar2;
        while (cVar4 == '\0') {
          cVar4 = FUN_1801a8a80(puVar8[4],param_3);
          if (cVar4 == '\0') {
            puVar6 = (undefined8 *)*puVar8;
          }
          else {
            puVar6 = (undefined8 *)puVar8[2];
            puVar8 = puStack_48;
          }
          puStack_48 = puVar8;
          puVar8 = puVar6;
          cVar4 = *(char *)((longlong)puVar6 + 0x19);
        }
        if ((puStack_48 == (undefined8 *)*plVar2) ||
           (cVar4 = FUN_1801a8a80(param_3,puStack_48[4]), cVar4 != '\0')) {
          puStack_48 = (undefined8 *)*plVar2;
        }
        if (puStack_48 != (undefined8 *)*plVar2) {
          local_60 = puStack_48[4];
          lStack_58 = param_1;
          local_50 = uVar7;
          goto LAB_1801a96ac;
        }
      }
    }
    else {
      do {
        cVar4 = FUN_1801a8640(local_60,param_3);
        lVar1 = param_1;
        uVar3 = uVar7;
        if (cVar4 != '\0') goto LAB_1801a96a8;
        local_60 = *(longlong *)(local_60 + 0x18);
      } while (local_60 != 0);
    }
  }
  local_60 = 0;
  lVar1 = lStack_58;
  uVar3 = local_50;
LAB_1801a96a8:
  local_50 = uVar3;
  lStack_58 = lVar1;
  puStack_48 = (undefined8 *)0x0;
LAB_1801a96ac:
  param_2[4] = uVar7;
  *param_2 = local_60;
  param_2[1] = lStack_58;
  param_2[2] = local_50;
  param_2[3] = (longlong)puStack_48;
  return param_2;
}

