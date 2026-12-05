
undefined8 *
FUN_180078ab0(undefined8 *param_1,ulonglong param_2,ulonglong param_3,undefined8 *param_4,
             ulonglong param_5,ulonglong param_6)

{
  ulonglong uVar1;
  code *pcVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  void *_Dst;
  void *_Src;
  ulonglong uVar6;
  size_t _Size;
  
  uVar1 = param_1[2];
  if ((uVar1 < param_2) || ((ulonglong)param_4[2] < param_5)) {
    std::_Xout_of_range("invalid string position");
    pcVar2 = (code *)swi(3);
    puVar4 = (undefined8 *)(*pcVar2)();
    return puVar4;
  }
  uVar6 = uVar1 - param_2;
  if (uVar6 < param_3) {
    param_3 = uVar6;
  }
  uVar3 = param_4[2] - param_5;
  if (uVar3 < param_6) {
    param_6 = uVar3;
  }
  if (-param_6 - 1 <= uVar1 - param_3) {
    std::_Xlength_error("string too long");
    pcVar2 = (code *)swi(3);
    puVar4 = (undefined8 *)(*pcVar2)();
    return puVar4;
  }
  uVar3 = (uVar1 - param_3) + param_6;
  _Size = uVar6 - param_3;
  if (uVar1 < uVar3) {
    FUN_1800065c0(param_1,uVar3,0);
  }
  if (param_1 == param_4) {
    if (param_3 < param_6) {
      if (param_2 < param_5) {
        if (param_5 < param_2 + param_3) {
          puVar5 = param_1;
          puVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            puVar5 = (undefined8 *)*param_1;
            puVar4 = (undefined8 *)*param_1;
          }
          if (param_3 != 0) {
            memmove((void *)((longlong)puVar5 + param_2),(void *)((longlong)puVar4 + param_5),
                    param_3);
          }
          puVar5 = param_1;
          puVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            puVar5 = (undefined8 *)*param_1;
            puVar4 = (undefined8 *)*param_1;
          }
          if (_Size != 0) {
            memmove((void *)((longlong)puVar5 + param_6 + param_2),
                    (void *)((longlong)puVar4 + param_3 + param_2),_Size);
          }
          puVar5 = param_1;
          puVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            puVar5 = (undefined8 *)*param_1;
            puVar4 = (undefined8 *)*param_1;
          }
          _Size = param_6 - param_3;
          if (_Size == 0) goto LAB_180078de5;
          _Src = (void *)((longlong)puVar4 + param_6 + param_5);
          _Dst = (void *)((longlong)puVar5 + param_3 + param_2);
        }
        else {
          puVar5 = param_1;
          puVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            puVar5 = (undefined8 *)*param_1;
            puVar4 = (undefined8 *)*param_1;
          }
          if (_Size != 0) {
            memmove((void *)((longlong)puVar5 + param_6 + param_2),
                    (void *)((longlong)puVar4 + param_3 + param_2),_Size);
          }
          puVar5 = param_1;
          puVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            puVar5 = (undefined8 *)*param_1;
            puVar4 = (undefined8 *)*param_1;
          }
          if (param_6 == 0) goto LAB_180078de5;
          _Dst = (void *)((longlong)puVar5 + param_2);
          _Src = (void *)((longlong)puVar4 + param_6 + (param_5 - param_3));
          _Size = param_6;
        }
      }
      else {
        puVar5 = param_1;
        puVar4 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar5 = (undefined8 *)*param_1;
          puVar4 = (undefined8 *)*param_1;
        }
        if (_Size != 0) {
          memmove((void *)((longlong)puVar5 + param_6 + param_2),
                  (void *)((longlong)puVar4 + param_3 + param_2),_Size);
        }
        puVar5 = param_1;
        puVar4 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar5 = (undefined8 *)*param_1;
          puVar4 = (undefined8 *)*param_1;
        }
        if (param_6 == 0) goto LAB_180078de5;
        _Src = (void *)((longlong)puVar4 + param_5);
        _Dst = (void *)((longlong)puVar5 + param_2);
        _Size = param_6;
      }
    }
    else {
      puVar5 = param_1;
      puVar4 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar5 = (undefined8 *)*param_1;
        puVar4 = (undefined8 *)*param_1;
      }
      if (param_6 != 0) {
        memmove((void *)((longlong)puVar5 + param_2),(void *)((longlong)puVar4 + param_5),param_6);
      }
      puVar5 = param_1;
      puVar4 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar5 = (undefined8 *)*param_1;
        puVar4 = (undefined8 *)*param_1;
      }
      if (_Size == 0) goto LAB_180078de5;
      _Src = (void *)((longlong)puVar4 + param_3 + param_2);
      _Dst = (void *)((longlong)puVar5 + param_6 + param_2);
    }
    memmove(_Dst,_Src,_Size);
  }
  else {
    puVar5 = param_1;
    puVar4 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar5 = (undefined8 *)*param_1;
      puVar4 = (undefined8 *)*param_1;
    }
    if (_Size != 0) {
      memmove((void *)((longlong)puVar5 + param_6 + param_2),
              (void *)((longlong)puVar4 + param_3 + param_2),_Size);
    }
    if (0xf < (ulonglong)param_4[3]) {
      param_4 = (undefined8 *)*param_4;
    }
    puVar4 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar4 = (undefined8 *)*param_1;
    }
    if (param_6 != 0) {
      memcpy((void *)((longlong)puVar4 + param_2),(void *)((longlong)param_4 + param_5),param_6);
    }
  }
LAB_180078de5:
  param_1[2] = uVar3;
  puVar4 = param_1;
  if (0xf < (ulonglong)param_1[3]) {
    puVar4 = (undefined8 *)*param_1;
  }
  *(undefined1 *)((longlong)puVar4 + uVar3) = 0;
  return param_1;
}

