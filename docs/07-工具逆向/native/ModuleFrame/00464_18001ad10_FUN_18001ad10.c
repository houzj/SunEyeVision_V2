
void FUN_18001ad10(longlong *param_1,uint *param_2,undefined1 *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  undefined1 *_Dst;
  size_t _Size;
  undefined1 *_Dst_00;
  ulonglong uVar4;
  
  puVar2 = (undefined8 *)*param_1;
  lVar3 = puVar2[2];
  uVar4 = lVar3 + 1;
  if ((ulonglong)*param_2 < 2) {
    if ((ulonglong)puVar2[3] < uVar4) {
      (**(code **)*puVar2)(puVar2,uVar4);
    }
    puVar2[2] = uVar4;
    *(undefined1 *)(lVar3 + puVar2[1]) = *param_3;
  }
  else {
    _Size = (ulonglong)*param_2 - 1;
    uVar4 = uVar4 + _Size;
    if ((ulonglong)puVar2[3] < uVar4) {
      (**(code **)*puVar2)(puVar2,uVar4);
    }
    _Dst_00 = (undefined1 *)(lVar3 + puVar2[1]);
    puVar2[2] = uVar4;
    cVar1 = (char)param_2[1];
    if (param_2[2] == 2) {
      memset(_Dst_00,(int)cVar1,_Size);
      _Dst_00[_Size] = *param_3;
    }
    else {
      if (param_2[2] == 3) {
        uVar4 = _Size >> 1;
        memset(_Dst_00,(int)cVar1,uVar4);
        _Dst = _Dst_00 + uVar4 + 1;
        _Dst_00[uVar4] = *param_3;
        _Size = _Size - uVar4;
      }
      else {
        _Dst = _Dst_00 + 1;
        *_Dst_00 = *param_3;
      }
      memset(_Dst,(int)cVar1,_Size);
    }
  }
  return;
}

