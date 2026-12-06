
undefined8 * FUN_180006300(undefined8 *param_1,undefined8 *param_2,ulonglong param_3)

{
  ulonglong uVar1;
  code *pcVar2;
  undefined8 *puVar3;
  
  if (param_2 != (undefined8 *)0x0) {
    uVar1 = param_1[3];
    puVar3 = param_1;
    if (0xf < uVar1) {
      puVar3 = (undefined8 *)*param_1;
    }
    if (puVar3 <= param_2) {
      puVar3 = param_1;
      if (0xf < uVar1) {
        puVar3 = (undefined8 *)*param_1;
      }
      if (param_2 < (undefined8 *)((longlong)puVar3 + param_1[2])) {
        puVar3 = param_1;
        if (0xf < uVar1) {
          puVar3 = (undefined8 *)*param_1;
        }
        puVar3 = (undefined8 *)
                 FUN_180006470(param_1,param_1,(longlong)param_2 - (longlong)puVar3,param_3);
        return puVar3;
      }
    }
  }
  if (param_3 == 0xffffffffffffffff) {
    std::_Xlength_error("string too long");
    pcVar2 = (code *)swi(3);
    puVar3 = (undefined8 *)(*pcVar2)();
    return puVar3;
  }
  if ((ulonglong)param_1[3] < param_3) {
    FUN_180006770(param_1,param_3,param_1[2]);
  }
  else if (param_3 == 0) {
    param_1[2] = 0;
    if ((ulonglong)param_1[3] < 0x10) {
      *(undefined1 *)param_1 = 0;
      return param_1;
    }
    *(undefined1 *)*param_1 = 0;
    return param_1;
  }
  if (param_3 != 0) {
    puVar3 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar3 = (undefined8 *)*param_1;
    }
    if (param_3 != 0) {
      memcpy(puVar3,param_2,param_3);
    }
    param_1[2] = param_3;
    puVar3 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar3 = (undefined8 *)*param_1;
    }
    *(undefined1 *)((longlong)puVar3 + param_3) = 0;
  }
  return param_1;
}

