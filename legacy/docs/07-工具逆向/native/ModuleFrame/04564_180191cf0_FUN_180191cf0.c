
longlong * FUN_180191cf0(longlong *param_1,ulonglong param_2,ulonglong param_3,char param_4)

{
  ulonglong uVar1;
  code *pcVar2;
  longlong *plVar3;
  longlong *plVar4;
  
  uVar1 = param_1[2];
  if (uVar1 < param_2) {
    std::_Xout_of_range("invalid string position");
    pcVar2 = (code *)swi(3);
    plVar3 = (longlong *)(*pcVar2)();
    return plVar3;
  }
  if (param_3 < -uVar1 - 1) {
    if (param_3 != 0) {
      uVar1 = uVar1 + param_3;
      if (uVar1 == 0xffffffffffffffff) {
        std::_Xlength_error("string too long");
        pcVar2 = (code *)swi(3);
        plVar3 = (longlong *)(*pcVar2)();
        return plVar3;
      }
      if ((ulonglong)param_1[3] < uVar1) {
        FUN_180006770(param_1,uVar1);
        if (uVar1 == 0) {
          return param_1;
        }
      }
      else if (uVar1 == 0) {
        param_1[2] = 0;
        if (0xf < (ulonglong)param_1[3]) {
          *(undefined1 *)*param_1 = 0;
          return param_1;
        }
        *(undefined1 *)param_1 = 0;
        return param_1;
      }
      plVar4 = param_1;
      plVar3 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        plVar4 = (longlong *)*param_1;
        plVar3 = (longlong *)*param_1;
      }
      if (param_1[2] - param_2 != 0) {
        memmove((void *)((longlong)plVar4 + param_3 + param_2),
                (undefined1 *)((longlong)plVar3 + param_2),param_1[2] - param_2);
      }
      if (param_3 == 1) {
        if ((ulonglong)param_1[3] < 0x10) {
          *(char *)((longlong)param_1 + param_2) = param_4;
        }
        else {
          *(char *)(*param_1 + param_2) = param_4;
        }
      }
      else {
        plVar3 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          plVar3 = (longlong *)*param_1;
        }
        memset((void *)((longlong)plVar3 + param_2),(int)param_4,param_3);
      }
      param_1[2] = uVar1;
      plVar3 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        plVar3 = (longlong *)*param_1;
      }
      *(undefined1 *)((longlong)plVar3 + uVar1) = 0;
    }
    return param_1;
  }
  std::_Xlength_error("string too long");
  pcVar2 = (code *)swi(3);
  plVar3 = (longlong *)(*pcVar2)();
  return plVar3;
}

