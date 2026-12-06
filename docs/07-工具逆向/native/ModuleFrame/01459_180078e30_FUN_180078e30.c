
undefined8 *
FUN_180078e30(undefined8 *param_1,ulonglong param_2,ulonglong param_3,undefined8 *param_4,
             ulonglong param_5)

{
  code *pcVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  size_t _Size;
  
  if (param_4 != (undefined8 *)0x0) {
    uVar4 = param_1[3];
    puVar2 = param_1;
    if (0xf < uVar4) {
      puVar2 = (undefined8 *)*param_1;
    }
    if (puVar2 <= param_4) {
      puVar2 = param_1;
      if (0xf < uVar4) {
        puVar2 = (undefined8 *)*param_1;
      }
      if (param_4 < (undefined8 *)((longlong)puVar2 + param_1[2])) {
        puVar2 = param_1;
        if (0xf < uVar4) {
          puVar2 = (undefined8 *)*param_1;
        }
        puVar2 = (undefined8 *)
                 FUN_180078ab0(param_1,param_2,param_3,param_1,(longlong)param_4 - (longlong)puVar2,
                               param_5);
        return puVar2;
      }
    }
  }
  uVar4 = param_1[2];
  if (uVar4 < param_2) {
    std::_Xout_of_range("invalid string position");
    pcVar1 = (code *)swi(3);
    puVar2 = (undefined8 *)(*pcVar1)();
    return puVar2;
  }
  uVar5 = uVar4 - param_2;
  if (uVar5 < param_3) {
    param_3 = uVar5;
  }
  if (uVar4 - param_3 < -param_5 - 1) {
    _Size = uVar5 - param_3;
    if (param_5 < param_3) {
      puVar3 = param_1;
      puVar2 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar3 = (undefined8 *)*param_1;
        puVar2 = (undefined8 *)*param_1;
      }
      if (_Size != 0) {
        memmove((void *)((longlong)puVar3 + param_5 + param_2),
                (void *)((longlong)puVar2 + param_3 + param_2),_Size);
      }
    }
    if ((param_5 != 0) || (param_3 != 0)) {
      uVar4 = (param_1[2] - param_3) + param_5;
      if (uVar4 == 0xffffffffffffffff) {
        std::_Xlength_error("string too long");
        pcVar1 = (code *)swi(3);
        puVar2 = (undefined8 *)(*pcVar1)();
        return puVar2;
      }
      if ((ulonglong)param_1[3] < uVar4) {
        FUN_180006770(param_1,uVar4);
        if (uVar4 == 0) {
          return param_1;
        }
      }
      else if (uVar4 == 0) {
        param_1[2] = 0;
        if (0xf < (ulonglong)param_1[3]) {
          *(undefined1 *)*param_1 = 0;
          return param_1;
        }
        *(undefined1 *)param_1 = 0;
        return param_1;
      }
      if (param_3 < param_5) {
        puVar3 = param_1;
        puVar2 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar3 = (undefined8 *)*param_1;
          puVar2 = (undefined8 *)*param_1;
        }
        if (_Size != 0) {
          memmove((void *)((longlong)puVar3 + param_5 + param_2),
                  (void *)((longlong)puVar2 + param_3 + param_2),_Size);
        }
      }
      puVar2 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar2 = (undefined8 *)*param_1;
      }
      if (param_5 != 0) {
        memcpy((void *)((longlong)puVar2 + param_2),param_4,param_5);
      }
      param_1[2] = uVar4;
      puVar2 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar2 = (undefined8 *)*param_1;
      }
      *(undefined1 *)((longlong)puVar2 + uVar4) = 0;
    }
    return param_1;
  }
  std::_Xlength_error("string too long");
  pcVar1 = (code *)swi(3);
  puVar2 = (undefined8 *)(*pcVar1)();
  return puVar2;
}

