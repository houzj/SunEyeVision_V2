
undefined8 *
FUN_1801cc980(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
             undefined8 *param_5)

{
  undefined8 uVar1;
  char cVar2;
  undefined8 *_Dst;
  longlong lVar3;
  longlong lVar4;
  
  _Dst = param_5;
  if ((param_1 != param_2) && (param_3 != param_4)) {
    do {
      while (cVar2 = FUN_1801ce380(&stack0x00000030,*param_3,*param_1), cVar2 != '\0') {
        uVar1 = *param_3;
        param_3 = param_3 + 1;
        _Dst = param_5 + 1;
        *param_5 = uVar1;
        param_5 = _Dst;
        if (param_3 == param_4) goto LAB_1801cca05;
      }
      uVar1 = *param_1;
      param_1 = param_1 + 1;
      _Dst = param_5 + 1;
      *param_5 = uVar1;
      param_5 = _Dst;
    } while (param_1 != param_2);
  }
LAB_1801cca05:
  lVar4 = (longlong)param_2 - (longlong)param_1 >> 3;
  memmove(_Dst,param_1,lVar4 * 8);
  lVar3 = (longlong)param_4 - (longlong)param_3 >> 3;
  memmove(_Dst + lVar4,param_3,lVar3 * 8);
  return _Dst + lVar4 + lVar3;
}

