
longlong FUN_1800303a0(longlong param_1,ulonglong param_2,ulonglong param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  undefined8 *local_30;
  undefined8 *local_28;
  
  uVar7 = 0xfffffffffffffffe;
  if ((param_2 < 0x10000) && (param_3 < 0x100)) {
    uVar3 = 0;
    if ((*(ulonglong *)(param_1 + 0x18) <= param_3) &&
       (*(ulonglong *)(param_1 + 0x18) = param_3 + 1, uVar6 = uVar3,
       *(longlong *)(param_1 + 0x10) != 0)) {
      do {
        FUN_180034790(*(longlong *)(param_1 + 0x20) + uVar3,*(undefined8 *)(param_1 + 0x18));
        uVar6 = uVar6 + 1;
        uVar3 = uVar3 + 0x18;
      } while (uVar6 < *(ulonglong *)(param_1 + 0x10));
    }
    if (*(ulonglong *)(param_1 + 0x10) <= param_2) {
      *(ulonglong *)(param_1 + 0x10) = param_2 + 1;
      uVar2 = FUN_180034700(&local_30,*(undefined8 *)(param_1 + 0x18));
      FUN_1800345b0(param_1 + 0x20,*(undefined8 *)(param_1 + 0x10),uVar2,param_4,uVar7);
      if (local_30 != (undefined8 *)0x0) {
        if (local_30 != local_28) {
          puVar4 = local_30 + 7;
          do {
            if ((void *)puVar4[-2] != (void *)0x0) {
              operator_delete((void *)puVar4[-2]);
              puVar4[-2] = 0;
              puVar4[-1] = 0;
              *puVar4 = 0;
            }
            if ((void *)puVar4[-5] != (void *)0x0) {
              operator_delete((void *)puVar4[-5]);
              puVar4[-5] = 0;
              puVar4[-4] = 0;
              puVar4[-3] = 0;
            }
            puVar1 = puVar4 + 1;
            puVar4 = puVar4 + 8;
          } while (puVar1 != local_28);
        }
        operator_delete(local_30);
      }
    }
    lVar5 = param_3 * 0x40 + *(longlong *)(*(longlong *)(param_1 + 0x20) + param_2 * 0x18);
  }
  else {
    lVar5 = 0;
  }
  return lVar5;
}

