
longlong *
FUN_180034a80(longlong *param_1,longlong *param_2,void *param_3,size_t param_4,char *param_5)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  longlong *plVar4;
  void *_Dst;
  void *pvVar5;
  int _Val;
  size_t _Size;
  ulonglong uVar6;
  size_t _Size_00;
  void *pvVar7;
  
  lVar1 = *param_1;
  if (param_4 != 0) {
    pvVar7 = (void *)param_1[1];
    if ((ulonglong)(param_1[2] - (longlong)pvVar7) < param_4) {
      if ((lVar1 - (longlong)pvVar7) - 1U < param_4) {
        std::_Xlength_error("vector<T> too long");
        pcVar3 = (code *)swi(3);
        plVar4 = (longlong *)(*pcVar3)();
        return plVar4;
      }
      uVar6 = param_1[2] - lVar1;
      pvVar7 = (void *)((longlong)pvVar7 + (param_4 - lVar1));
      _Dst = (void *)0x0;
      pvVar5 = _Dst;
      if (uVar6 <= -(uVar6 >> 1) - 1) {
        pvVar5 = (void *)(uVar6 + (uVar6 >> 1));
      }
      if (pvVar5 < pvVar7) {
        pvVar5 = pvVar7;
      }
      if ((pvVar5 != (void *)0x0) && (_Dst = operator_new((__uint64)pvVar5), _Dst == (void *)0x0)) {
                    /* WARNING: Subroutine does not return */
        std::_Xbad_alloc();
      }
      pvVar7 = (void *)((longlong)_Dst + ((longlong)param_3 - *param_1));
      memset(pvVar7,(int)*param_5,param_4);
      memmove(_Dst,(void *)*param_1,(longlong)param_3 - *param_1);
      memmove((void *)((longlong)pvVar7 + param_4),param_3,param_1[1] - (longlong)param_3);
      pvVar7 = (void *)*param_1;
      lVar2 = param_1[1];
      if (pvVar7 != (void *)0x0) {
        operator_delete(pvVar7);
      }
      *param_1 = (longlong)_Dst;
      param_1[2] = (longlong)_Dst + (longlong)pvVar5;
      param_1[1] = (longlong)_Dst + param_4 + (lVar2 - (longlong)pvVar7);
    }
    else {
      if ((ulonglong)((longlong)pvVar7 - (longlong)param_3) < param_4) {
        _Val = (int)*param_5;
        memmove((void *)((longlong)param_3 + param_4),param_3,(longlong)pvVar7 - (longlong)param_3);
        memset((void *)param_1[1],_Val,(longlong)param_3 + (param_4 - param_1[1]));
        param_1[1] = param_1[1] + param_4;
        param_4 = (param_1[1] - (longlong)param_3) - param_4;
      }
      else {
        _Val = (int)*param_5;
        _Size = (longlong)pvVar7 - (longlong)((longlong)pvVar7 - param_4);
        pvVar5 = memmove(pvVar7,(void *)((longlong)pvVar7 - param_4),_Size);
        _Size_00 = (longlong)pvVar7 + (-param_4 - (longlong)param_3);
        param_1[1] = (longlong)pvVar5 + _Size;
        memmove((void *)((longlong)pvVar7 - _Size_00),param_3,_Size_00);
      }
      memset(param_3,_Val,param_4);
    }
  }
  *param_2 = (longlong)param_3 + (*param_1 - lVar1);
  return param_2;
}

