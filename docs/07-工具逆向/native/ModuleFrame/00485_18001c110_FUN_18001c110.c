
void FUN_18001c110(longlong *param_1,uint *param_2,undefined8 *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  size_t _Size;
  ulonglong uVar4;
  void *_Dst;
  size_t _Size_00;
  
  puVar2 = (undefined8 *)*param_1;
  uVar4 = param_3[1];
  if (uVar4 < *param_2) {
    _Size_00 = *param_2 - uVar4;
    lVar3 = puVar2[2];
    uVar4 = _Size_00 + lVar3 + uVar4;
    if ((ulonglong)puVar2[3] < uVar4) {
      (**(code **)*puVar2)(puVar2,uVar4);
    }
    puVar2[2] = uVar4;
    cVar1 = (char)param_2[1];
    _Dst = (void *)(puVar2[1] + lVar3);
    if (param_2[2] == 2) {
      memset(_Dst,(int)cVar1,_Size_00);
      memmove((void *)(_Size_00 + (longlong)_Dst),(void *)*param_3,param_3[1]);
    }
    else {
      if (param_2[2] == 3) {
        uVar4 = _Size_00 >> 1;
        memset(_Dst,(int)cVar1,uVar4);
        _Size = param_3[1];
        _Dst = (void *)((longlong)_Dst + uVar4);
        memmove(_Dst,(void *)*param_3,_Size);
        _Size_00 = _Size_00 - uVar4;
      }
      else {
        _Size = param_3[1];
        memmove(_Dst,(void *)*param_3,_Size);
      }
      memset((void *)(_Size + (longlong)_Dst),(int)cVar1,_Size_00);
    }
  }
  else {
    lVar3 = puVar2[2];
    uVar4 = lVar3 + uVar4;
    if ((ulonglong)puVar2[3] < uVar4) {
      (**(code **)*puVar2)(puVar2,uVar4);
    }
    puVar2[2] = uVar4;
    memmove((void *)(puVar2[1] + lVar3),(void *)*param_3,param_3[1]);
  }
  return;
}

