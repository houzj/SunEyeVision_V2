
undefined1 FUN_18003f200(undefined8 *param_1,ulonglong param_2,char param_3)

{
  ulonglong uVar1;
  void *_Src;
  code *pcVar2;
  undefined1 uVar3;
  ulonglong uVar4;
  
  if (0x7ffffffffffffffe < param_2) {
    std::_Xlength_error("string too long");
    pcVar2 = (code *)swi(3);
    uVar3 = (*pcVar2)();
    return uVar3;
  }
  uVar1 = param_1[3];
  if (uVar1 < param_2) {
    FUN_18003f0e0(param_1,param_2,param_1[2]);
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
    uVar4 = param_1[2];
    if (param_2 < (ulonglong)param_1[2]) {
      uVar4 = param_2;
    }
    if (7 < uVar1) {
      _Src = (void *)*param_1;
      if (uVar4 != 0) {
        memcpy(param_1,_Src,uVar4 * 2);
      }
      operator_delete(_Src);
    }
    param_1[2] = uVar4;
    param_1[3] = 7;
    *(undefined2 *)((longlong)param_1 + uVar4 * 2) = 0;
  }
  return param_2 != 0;
}

