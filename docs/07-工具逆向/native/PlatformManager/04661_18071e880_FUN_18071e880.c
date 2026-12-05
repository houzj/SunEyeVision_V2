
undefined8 *
FUN_18071e880(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,longlong *param_4)

{
  longlong *plVar1;
  undefined8 *puVar2;
  longlong lVar3;
  longlong lVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  
  uVar5 = 0;
  uVar6 = (ulonglong)((longlong)param_3 + (7 - (longlong)param_2)) >> 3;
  if (param_3 < param_2) {
    uVar6 = uVar5;
  }
  if (uVar6 != 0) {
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
      uVar5 = uVar5 + 1;
      param_2 = param_2 + 1;
    } while (uVar5 != uVar6);
  }
  lVar3 = *param_4;
  lVar4 = param_4[4];
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = lVar4;
  if (lVar3 != 0) {
    func_0x000180745cac();
  }
  return param_1;
}

