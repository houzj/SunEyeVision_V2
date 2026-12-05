
undefined8 FUN_18019df20(longlong *param_1,longlong *param_2,int param_3,undefined8 param_4)

{
  undefined8 uVar1;
  longlong *_Dst;
  ulonglong _Size;
  
  if (param_3 < 0) {
    return 0;
  }
  if ((int)param_1[1] - (int)*param_1 < param_3) {
    uVar1 = FUN_1801a6350();
    return uVar1;
  }
  _Size = (ulonglong)param_3;
  if ((ulonglong)param_2[2] < _Size) {
    FUN_18003b480(param_2,_Size - param_2[2],0,param_4,0);
  }
  else {
    param_2[2] = _Size;
    if ((ulonglong)param_2[3] < 0x10) {
      *(undefined1 *)((longlong)param_2 + _Size) = 0;
    }
    else {
      *(undefined1 *)(*param_2 + _Size) = 0;
    }
  }
  _Dst = (longlong *)0x0;
  if ((param_2[2] != 0) && (_Dst = param_2, 0xf < (ulonglong)param_2[3])) {
    _Dst = (longlong *)*param_2;
  }
  if (_Dst != (longlong *)0x0) {
    memcpy(_Dst,(void *)*param_1,_Size);
    *param_1 = *param_1 + _Size;
  }
  return 1;
}

