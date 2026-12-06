
undefined8 *
FUN_1801505f0(undefined8 *param_1,ulonglong param_2,undefined8 *param_3,ulonglong param_4)

{
  longlong lVar1;
  ulonglong uVar2;
  code *pcVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  
  if (param_3 != (undefined8 *)0x0) {
    uVar2 = param_1[3];
    puVar5 = param_1;
    if (0xf < uVar2) {
      puVar5 = (undefined8 *)*param_1;
    }
    if (puVar5 <= param_3) {
      puVar5 = param_1;
      if (0xf < uVar2) {
        puVar5 = (undefined8 *)*param_1;
      }
      if (param_3 < (undefined8 *)((longlong)puVar5 + param_1[2])) {
        puVar5 = param_1;
        if (0xf < uVar2) {
          puVar5 = (undefined8 *)*param_1;
        }
        puVar5 = (undefined8 *)
                 FUN_18001f330(param_1,param_2,param_1,(longlong)param_3 - (longlong)puVar5,param_4)
        ;
        return puVar5;
      }
    }
  }
  uVar2 = param_1[2];
  if (uVar2 < param_2) {
    std::_Xout_of_range("invalid string position");
    pcVar3 = (code *)swi(3);
    puVar5 = (undefined8 *)(*pcVar3)();
    return puVar5;
  }
  if (param_4 < -uVar2 - 1) {
    if (param_4 != 0) {
      lVar1 = uVar2 + param_4;
      cVar4 = FUN_1800065c0(param_1,lVar1,0);
      if (cVar4 != '\0') {
        puVar6 = param_1;
        puVar5 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar6 = (undefined8 *)*param_1;
          puVar5 = (undefined8 *)*param_1;
        }
        if (param_1[2] - param_2 != 0) {
          memmove((void *)((longlong)puVar6 + param_4 + param_2),
                  (void *)((longlong)puVar5 + param_2),param_1[2] - param_2);
        }
        puVar5 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar5 = (undefined8 *)*param_1;
        }
        if (param_4 != 0) {
          memcpy((void *)((longlong)puVar5 + param_2),param_3,param_4);
        }
        param_1[2] = lVar1;
        puVar5 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar5 = (undefined8 *)*param_1;
        }
        *(undefined1 *)((longlong)puVar5 + lVar1) = 0;
      }
    }
    return param_1;
  }
  std::_Xlength_error("string too long");
  pcVar3 = (code *)swi(3);
  puVar5 = (undefined8 *)(*pcVar3)();
  return puVar5;
}

