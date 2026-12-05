
/* WARNING: Type propagation algorithm not settling */

undefined8 * FUN_1800e87a0(longlong param_1,longlong param_2,undefined8 *param_3)

{
  longlong *_Dst;
  longlong *plVar1;
  undefined8 *_Dst_00;
  longlong *plVar2;
  
  _Dst_00 = param_3;
  if (param_1 != param_2) {
    plVar1 = (longlong *)(param_1 + 0x30);
    plVar2 = param_3 + 7;
    do {
      if (_Dst_00 != (undefined8 *)0x0) {
        plVar2[-4] = 0xf;
        plVar2[-5] = 0;
        *(undefined1 *)_Dst_00 = 0;
        if ((ulonglong)plVar1[-3] < 0x10) {
          if (plVar1[-4] + 1U != 0) {
            memmove(_Dst_00,(void *)(param_1 + (-0x38 - (longlong)param_3) + (longlong)plVar2),
                    plVar1[-4] + 1U);
          }
        }
        else {
          *_Dst_00 = *(undefined8 *)((longlong)plVar2 + param_1 + (-0x38 - (longlong)param_3));
          *(undefined8 *)((longlong)plVar2 + param_1 + (-0x38 - (longlong)param_3)) = 0;
        }
        _Dst = plVar2 + -3;
        plVar2[-5] = plVar1[-4];
        plVar2[-4] = plVar1[-3];
        plVar1[-3] = 0xf;
        plVar1[-4] = 0;
        *(undefined1 *)((longlong)plVar2 + param_1 + (-0x38 - (longlong)param_3)) = 0;
        *plVar2 = 0xf;
        plVar2[-1] = 0;
        *(undefined1 *)_Dst = 0;
        if ((ulonglong)plVar1[1] < 0x10) {
          if (*plVar1 + 1U != 0) {
            memmove(_Dst,plVar1 + -2,*plVar1 + 1U);
          }
        }
        else {
          *_Dst = plVar1[-2];
          plVar1[-2] = 0;
        }
        plVar2[-1] = *plVar1;
        *plVar2 = plVar1[1];
        plVar1[1] = 0xf;
        *plVar1 = 0;
        *(undefined1 *)(plVar1 + -2) = 0;
      }
      plVar2 = plVar2 + 8;
      _Dst_00 = _Dst_00 + 8;
      plVar1 = plVar1 + 8;
    } while (param_1 + (-0x38 - (longlong)param_3) + (longlong)plVar2 != param_2);
  }
  return _Dst_00;
}

