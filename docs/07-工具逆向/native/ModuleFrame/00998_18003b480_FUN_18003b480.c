
longlong * FUN_18003b480(longlong *param_1,ulonglong param_2,char param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  code *pcVar3;
  longlong *plVar4;
  
  if (-param_1[2] - 1U <= param_2) {
    std::_Xlength_error("string too long");
    pcVar3 = (code *)swi(3);
    plVar4 = (longlong *)(*pcVar3)();
    return plVar4;
  }
  if (param_2 != 0) {
    uVar1 = param_1[2] + param_2;
    if (uVar1 == 0xffffffffffffffff) {
      std::_Xlength_error("string too long");
      pcVar3 = (code *)swi(3);
      plVar4 = (longlong *)(*pcVar3)();
      return plVar4;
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
    lVar2 = param_1[2];
    if (param_2 == 1) {
      if ((ulonglong)param_1[3] < 0x10) {
        *(char *)((longlong)param_1 + lVar2) = param_3;
      }
      else {
        *(char *)(*param_1 + lVar2) = param_3;
      }
    }
    else {
      plVar4 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        plVar4 = (longlong *)*param_1;
      }
      memset((undefined1 *)(lVar2 + (longlong)plVar4),(int)param_3,param_2);
    }
    param_1[2] = uVar1;
    plVar4 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      plVar4 = (longlong *)*param_1;
    }
    *(undefined1 *)((longlong)plVar4 + uVar1) = 0;
  }
  return param_1;
}

