
longlong * FUN_1800066a0(longlong *param_1,ulonglong param_2,ulonglong param_3)

{
  ulonglong uVar1;
  code *pcVar2;
  longlong *plVar3;
  longlong lVar4;
  
  uVar1 = param_1[2];
  if (uVar1 < param_2) {
    std::_Xout_of_range("invalid string position");
    pcVar2 = (code *)swi(3);
    plVar3 = (longlong *)(*pcVar2)();
    return plVar3;
  }
  if (param_3 < uVar1 - param_2) {
    if (param_3 != 0) {
      plVar3 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        plVar3 = (longlong *)*param_1;
      }
      lVar4 = uVar1 - param_3;
      if (lVar4 - param_2 != 0) {
        memmove((void *)((longlong)plVar3 + param_2),
                (void *)((longlong)((longlong)plVar3 + param_2) + param_3),lVar4 - param_2);
      }
      param_1[2] = lVar4;
      if (0xf < (ulonglong)param_1[3]) {
        *(undefined1 *)(*param_1 + lVar4) = 0;
        return param_1;
      }
      *(undefined1 *)((longlong)param_1 + lVar4) = 0;
    }
    return param_1;
  }
  param_1[2] = param_2;
  if ((ulonglong)param_1[3] < 0x10) {
    *(undefined1 *)((longlong)param_1 + param_2) = 0;
    return param_1;
  }
  *(undefined1 *)(*param_1 + param_2) = 0;
  return param_1;
}

