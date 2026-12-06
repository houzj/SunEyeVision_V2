
undefined1 FUN_180582ed0(undefined8 *param_1,ulonglong param_2,char param_3)

{
  ulonglong uVar1;
  undefined8 uVar2;
  code *pcVar3;
  undefined1 uVar4;
  ulonglong uVar5;
  
  if (0x7ffffffffffffffe < param_2) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    pcVar3 = (code *)swi(3);
    uVar4 = (*pcVar3)();
    return uVar4;
  }
  uVar1 = param_1[3];
  if (uVar1 < param_2) {
    FUN_1805830a0(param_1,param_2,param_1[2]);
  }
  else if ((param_3 == '\0') || (7 < param_2)) {
    if (param_2 == 0) {
      param_1[2] = 0;
      if (7 < uVar1) {
        param_1 = (undefined8 *)*param_1;
      }
      *(undefined2 *)param_1 = 0;
    }
  }
  else {
    uVar5 = param_1[2];
    if (param_2 < (ulonglong)param_1[2]) {
      uVar5 = param_2;
    }
    if (7 < uVar1) {
      uVar2 = *param_1;
      if (uVar5 != 0) {
        func_0x000180746604(param_1,uVar2,uVar5 * 2);
      }
      __3_YAXPEAX_Z(uVar2);
    }
    param_1[2] = uVar5;
    param_1[3] = 7;
    *(undefined2 *)((longlong)param_1 + uVar5 * 2) = 0;
  }
  return param_2 != 0;
}

