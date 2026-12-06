
longlong * FUN_18069d570(longlong *param_1,longlong *param_2,longlong *param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  
  if (param_2 == param_3) {
    *param_1 = (longlong)param_2;
    return param_1;
  }
  uVar1 = param_4[2];
  uVar2 = param_4[3];
  do {
    plVar5 = param_2 + 2;
    puVar6 = param_4;
    if (0xf < uVar2) {
      puVar6 = (undefined8 *)*param_4;
    }
    uVar3 = param_2[4];
    if (0xf < (ulonglong)param_2[5]) {
      plVar5 = (longlong *)*plVar5;
    }
    uVar7 = uVar1;
    if (uVar3 < uVar1) {
      uVar7 = uVar3;
    }
    if (uVar7 == 0) {
      uVar4 = 0;
    }
    else {
      uVar4 = func_0x00018074660a(plVar5,puVar6);
    }
    if (uVar4 == 0) {
      if (uVar1 <= uVar3) {
        uVar4 = (uint)(uVar3 != uVar1);
        goto code_r0x00018069d5fa;
      }
    }
    else {
code_r0x00018069d5fa:
      if (uVar4 == 0) break;
    }
    param_2 = (longlong *)*param_2;
  } while (param_2 != param_3);
  *param_1 = (longlong)param_2;
  return param_1;
}

