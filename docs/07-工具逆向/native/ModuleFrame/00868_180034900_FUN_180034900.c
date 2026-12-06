
/* WARNING: Removing unreachable block (ram,0x000180034930) */

void FUN_180034900(undefined8 *param_1,__uint64 param_2,char *param_3)

{
  void *_Dst;
  
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  if (param_2 != 0) {
    _Dst = operator_new(param_2);
    if (_Dst == (void *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    *param_1 = _Dst;
    param_1[1] = _Dst;
    param_1[2] = (longlong)_Dst + param_2;
    memset(_Dst,(int)*param_3,param_2);
    param_1[1] = (longlong)_Dst + param_2;
  }
  return;
}

