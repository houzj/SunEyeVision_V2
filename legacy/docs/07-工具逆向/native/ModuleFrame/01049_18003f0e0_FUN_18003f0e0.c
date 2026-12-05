
void FUN_18003f0e0(undefined8 *param_1,ulonglong param_2,longlong param_3)

{
  ulonglong uVar1;
  undefined8 *_Dst;
  ulonglong uVar2;
  undefined8 *_Src;
  ulonglong uVar3;
  
  uVar3 = param_2 | 7;
  if (uVar3 < 0x7fffffffffffffff) {
    uVar1 = param_1[3];
    uVar2 = uVar1 >> 1;
    param_2 = uVar3;
    if ((uVar3 / 3 < uVar2) && (param_2 = uVar2 + uVar1, 0x7ffffffffffffffe - uVar2 < uVar1)) {
      param_2 = 0x7ffffffffffffffe;
    }
  }
  uVar3 = param_2 + 1;
  _Dst = (undefined8 *)0x0;
  if ((uVar3 != 0) &&
     ((0x7fffffffffffffff < uVar3 || (_Dst = operator_new(uVar3 * 2), _Dst == (undefined8 *)0x0))))
  {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  if (param_3 != 0) {
    _Src = param_1;
    if (7 < (ulonglong)param_1[3]) {
      _Src = (undefined8 *)*param_1;
    }
    if (param_3 != 0) {
      memcpy(_Dst,_Src,param_3 * 2);
    }
  }
  if (7 < (ulonglong)param_1[3]) {
    operator_delete((void *)*param_1);
  }
  *param_1 = _Dst;
  param_1[3] = param_2;
  param_1[2] = param_3;
  if (7 < param_2) {
    param_1 = _Dst;
  }
  *(undefined2 *)((longlong)param_1 + param_3 * 2) = 0;
  return;
}

