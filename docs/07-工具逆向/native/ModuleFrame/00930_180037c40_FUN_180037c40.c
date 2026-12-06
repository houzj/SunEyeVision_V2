
void FUN_180037c40(longlong *param_1,void *param_2,void *param_3,longlong param_4)

{
  longlong lVar1;
  code *pcVar2;
  void *_Dst;
  void *pvVar3;
  ulonglong uVar4;
  void *pvVar5;
  size_t _Size;
  ulonglong _Size_00;
  
  _Size_00 = param_4 - (longlong)param_3;
  if (_Size_00 != 0) {
    pvVar3 = (void *)param_1[1];
    if ((ulonglong)(param_1[2] - (longlong)pvVar3) < _Size_00) {
      lVar1 = *param_1;
      if ((lVar1 - (longlong)pvVar3) - 1U < _Size_00) {
        std::_Xlength_error("vector<T> too long");
        pcVar2 = (code *)swi(3);
        (*pcVar2)();
        return;
      }
      uVar4 = param_1[2] - lVar1;
      _Dst = (void *)0x0;
      pvVar3 = (void *)((longlong)pvVar3 + (_Size_00 - lVar1));
      pvVar5 = _Dst;
      if (uVar4 <= -(uVar4 >> 1) - 1) {
        pvVar5 = (void *)(uVar4 + (uVar4 >> 1));
      }
      if (pvVar5 < pvVar3) {
        pvVar5 = pvVar3;
      }
      if ((pvVar5 != (void *)0x0) && (_Dst = operator_new((__uint64)pvVar5), _Dst == (void *)0x0)) {
                    /* WARNING: Subroutine does not return */
        std::_Xbad_alloc();
      }
      _Size = (longlong)param_2 - *param_1;
      pvVar3 = memmove(_Dst,(void *)*param_1,_Size);
      pvVar3 = memmove((void *)((longlong)pvVar3 + _Size),param_3,_Size_00);
      memmove((void *)(_Size_00 + (longlong)pvVar3),param_2,param_1[1] - (longlong)param_2);
      pvVar3 = (void *)*param_1;
      lVar1 = param_1[1];
      if (pvVar3 != (void *)0x0) {
        operator_delete(pvVar3);
      }
      *param_1 = (longlong)_Dst;
      param_1[2] = (longlong)_Dst + (longlong)pvVar5;
      param_1[1] = (longlong)_Dst + _Size_00 + (lVar1 - (longlong)pvVar3);
    }
    else {
      memmove(pvVar3,param_3,_Size_00);
      pvVar3 = (void *)param_1[1];
      if ((param_2 != pvVar3) && (pvVar3 != (void *)((longlong)pvVar3 + _Size_00))) {
        FUN_18003b230();
      }
      param_1[1] = param_1[1] + _Size_00;
    }
  }
  return;
}

