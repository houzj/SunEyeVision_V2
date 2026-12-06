
undefined8 FUN_1801b3360(undefined8 param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  uint uVar4;
  ulonglong uVar5;
  
  uVar3 = 0;
  if (param_2[2] != 0) {
    uVar1 = param_2[3];
    uVar5 = uVar3;
    do {
      puVar2 = param_2;
      if (0xf < uVar1) {
        puVar2 = (undefined8 *)*param_2;
      }
      if (*(char *)((longlong)puVar2 + uVar3) != '.') {
        puVar2 = param_2;
        if (0xf < uVar1) {
          puVar2 = (undefined8 *)*param_2;
        }
        if (*(char *)((longlong)puVar2 + uVar3) != '_') {
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          if ('/' < *(char *)((longlong)puVar2 + uVar3)) {
            puVar2 = param_2;
            if (0xf < uVar1) {
              puVar2 = (undefined8 *)*param_2;
            }
            if (*(char *)((longlong)puVar2 + uVar3) < ':') goto LAB_1801b341b;
          }
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          if ('@' < *(char *)((longlong)puVar2 + uVar3)) {
            puVar2 = param_2;
            if (0xf < uVar1) {
              puVar2 = (undefined8 *)*param_2;
            }
            if (*(char *)((longlong)puVar2 + uVar3) < '[') goto LAB_1801b341b;
          }
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          if (*(char *)((longlong)puVar2 + uVar3) < 'a') {
            return 0;
          }
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          if ('z' < *(char *)((longlong)puVar2 + uVar3)) {
            return 0;
          }
        }
      }
LAB_1801b341b:
      uVar4 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar4;
      uVar3 = uVar3 + 1;
    } while ((ulonglong)(longlong)(int)uVar4 < (ulonglong)param_2[2]);
  }
  return 1;
}

