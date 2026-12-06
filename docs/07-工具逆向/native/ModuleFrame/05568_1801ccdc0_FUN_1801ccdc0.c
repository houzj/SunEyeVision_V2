
undefined8 *
FUN_1801ccdc0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4)

{
  longlong *plVar1;
  undefined8 *puVar2;
  longlong lVar3;
  void *pvVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  
  uVar6 = 0;
  uVar7 = (ulonglong)((longlong)param_3 + (7 - (longlong)param_2)) >> 3;
  if (param_3 < param_2) {
    uVar7 = uVar6;
  }
  if (uVar7 != 0) {
    do {
      puVar2 = *(undefined8 **)(param_4[4] + 8);
      if (puVar2 < *(undefined8 **)(param_4[4] + 0x10)) {
        *puVar2 = *param_2;
        *(longlong *)(param_4[4] + 8) = *(longlong *)(param_4[4] + 8) + 8;
      }
      else {
        if (puVar2 != (undefined8 *)0x0) {
          *puVar2 = *param_2;
        }
        lVar3 = param_4[4];
        plVar1 = (longlong *)(lVar3 + 8);
        *plVar1 = *plVar1 + 8;
        *(undefined8 *)(param_4[4] + 0x10) = *(undefined8 *)(lVar3 + 8);
      }
      uVar6 = uVar6 + 1;
      param_2 = param_2 + 1;
    } while (uVar6 != uVar7);
  }
  pvVar4 = (void *)*param_4;
  uVar5 = param_4[4];
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = uVar5;
  if (pvVar4 != (void *)0x0) {
    operator_delete(pvVar4);
  }
  return param_1;
}

